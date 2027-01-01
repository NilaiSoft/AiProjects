using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace AiProjects
{
    /// <summary>
    /// The steps after the first hybrid ranking (dense + BM25 + RRF). They make the context that goes to the
    /// language model complete AND small, in this order of priority: nothing important is lost; repeated text
    /// and text that does not help the question is removed. Every step can be switched off or tuned in
    /// <see cref="RetrievalOptions"/> (App.config keys "Retrieval.*"). All of it is plain C# (no model, no
    /// extra service): token sets, IDF, Jaccard similarity.
    ///
    ///   Rerank       order by evidence: semantic score and keyword coverage together
    ///   Dedupe / MMR near-identical chunks are removed; when there are more candidates than the ceiling,
    ///                the next one is the most relevant AND most different from what is already chosen
    ///   Expand       a meaningful question word that no chosen chunk contains is looked up in the other
    ///                chunks (the answer may be spread over several places)
    ///   Trim         inside a long chunk, long runs of sentences that share nothing with the question are
    ///                cut (the opening sentence and the sentences around every match stay). Only for chunks
    ///                that the keyword ranking accepted; a chunk found only by meaning is never cut
    ///   MergeOverlap adjacent chunks overlap by some characters; the repeated part is cut
    /// </summary>
    public static class RetrievalRefiner
    {
        // ------------------------------------------------------------------
        // Terms of the question, with weights
        // ------------------------------------------------------------------

        public sealed class TermStats
        {
            /// <summary>Informative question terms (stop words and corpus-wide common words removed).</summary>
            public List<string> Terms = new List<string>();

            /// <summary>IDF weight of each term in the collection.</summary>
            public Dictionary<string, double> Idf = new Dictionary<string, double>();

            public double TotalIdf;

            /// <summary>Tokens of each chunk (by chunk id), filled when first needed.</summary>
            public Dictionary<string, HashSet<string>> ChunkTokens = new Dictionary<string, HashSet<string>>();
        }

        public static TermStats BuildTermStats(string query, List<KnowledgeChunk> allChunks, RetrievalOptions options)
        {
            var stats = new TermStats();

            List<string> terms = Bm25Ranker.Tokenize(query).Distinct().ToList();

            if (terms.Count == 0 || allChunks == null || allChunks.Count == 0) return stats;

            var df = new Dictionary<string, int>();
            int total = 0;

            foreach (KnowledgeChunk chunk in allChunks)
            {
                if (chunk == null || string.IsNullOrWhiteSpace(chunk.Content)) continue;

                HashSet<string> tokens = TokensOf(stats, chunk);
                total++;

                foreach (string term in terms)
                {
                    if (tokens.Contains(term))
                    {
                        int n;
                        df.TryGetValue(term, out n);
                        df[term] = n + 1;
                    }
                }
            }

            if (total == 0) return stats;

            foreach (string term in terms)
            {
                int n;
                df.TryGetValue(term, out n);

                // A word found in most chunks says nothing (same rule as the BM25 stage).
                if (total >= 4 && (double)n / total > options.MaxTermDocRatio) continue;

                double w = Math.Log(1.0 + (total - n + 0.5) / (n + 0.5));

                stats.Terms.Add(term);
                stats.Idf[term] = w;
                stats.TotalIdf += w;
            }

            return stats;
        }

        public static HashSet<string> TokensOf(TermStats stats, KnowledgeChunk chunk)
        {
            HashSet<string> tokens;

            string key = chunk.Id ?? (chunk.FileName + "#" + chunk.ChunkIndex);

            if (!stats.ChunkTokens.TryGetValue(key, out tokens))
            {
                tokens = new HashSet<string>(Bm25Ranker.Tokenize(chunk.Content));
                stats.ChunkTokens[key] = tokens;
            }

            return tokens;
        }

        // ------------------------------------------------------------------
        // 1) Rerank + near-duplicate removal + MMR
        // ------------------------------------------------------------------

        /// <summary>
        /// Orders the candidates by evidence and removes near-duplicates. When there are more candidates than
        /// <paramref name="ceiling"/>, MMR picks them (relevant and different from the ones already picked).
        /// The best chunk of every file is never dropped by the ceiling.
        /// </summary>
        public static List<KnowledgeChunk> Rerank(
            List<KnowledgeChunk> candidates,
            IDictionary<string, double> cosine,
            IDictionary<string, Bm25Hit> keyword,
            TermStats stats,
            RetrievalOptions options,
            int ceiling,
            Action<string> log,
            out Dictionary<string, double> rerankScores)
        {
            rerankScores = new Dictionary<string, double>();

            if (candidates == null || candidates.Count == 0) return new List<KnowledgeChunk>();

            if (!options.RerankEnabled)
            {
                foreach (KnowledgeChunk c in candidates) rerankScores[c.Id] = 1.0;
                return candidates;
            }

            double bestCos = cosine.Count == 0 ? 0 : cosine.Values.Max();
            double bestBm25 = keyword.Count == 0 ? 0 : keyword.Values.Max(h => h.Score);

            // Width of the semantic scale: the same margin the dense gate used.
            double width = Math.Max(0.05, options.SemanticMargin);

            foreach (KnowledgeChunk c in candidates)
            {
                double sem = 0;
                double cos;

                if (cosine.TryGetValue(c.Id, out cos))
                    sem = Clamp01(1.0 - (bestCos - cos) / width);

                double lex = 0;
                Bm25Hit hit;

                if (keyword.TryGetValue(c.Id, out hit))
                    lex = 0.5 * hit.Coverage + 0.5 * (bestBm25 > 0 ? hit.Score / bestBm25 : 0);

                // Either strong signal is enough; two signals together reinforce each other.
                rerankScores[c.Id] = 1.0 - (1.0 - sem) * (1.0 - lex);
            }

            Dictionary<string, double> scoreMap = rerankScores;

            List<KnowledgeChunk> ordered = candidates
                .OrderByDescending(c => scoreMap[c.Id])
                .ThenBy(c => candidates.IndexOf(c))
                .ToList();

            // Near-duplicates: keep the better one.
            var kept = new List<KnowledgeChunk>();

            foreach (KnowledgeChunk c in ordered)
            {
                bool duplicate = false;

                if (options.DuplicateSimilarity > 0)
                {
                    HashSet<string> tokens = TokensOf(stats, c);

                    foreach (KnowledgeChunk k in kept)
                    {
                        double sim = Jaccard(tokens, TokensOf(stats, k));

                        if (sim >= options.DuplicateSimilarity)
                        {
                            duplicate = true;
                            Log(log, "[REFINE] duplicate " + Name(c) + " ~ " + Name(k) + " (" + Fmt(sim) + ") -> dropped");
                            break;
                        }
                    }
                }

                if (!duplicate) kept.Add(c);
            }

            if (kept.Count <= ceiling) return kept;

            // More candidates than places: MMR. The first pick of every file is protected.
            var picked = new List<KnowledgeChunk>();
            var rest = new List<KnowledgeChunk>(kept);

            foreach (KnowledgeChunk c in kept)
            {
                if (picked.Count >= ceiling) break;

                if (!picked.Any(p => (p.FileName ?? string.Empty) == (c.FileName ?? string.Empty)))
                {
                    picked.Add(c);
                    rest.Remove(c);
                }
            }

            while (picked.Count < ceiling && rest.Count > 0)
            {
                KnowledgeChunk best = null;
                double bestValue = double.MinValue;

                foreach (KnowledgeChunk c in rest)
                {
                    HashSet<string> tokens = TokensOf(stats, c);
                    double maxSim = picked.Count == 0 ? 0 : picked.Max(p => Jaccard(tokens, TokensOf(stats, p)));
                    double value = options.MmrLambda * rerankScores[c.Id] - (1.0 - options.MmrLambda) * maxSim;

                    if (value > bestValue)
                    {
                        bestValue = value;
                        best = c;
                    }
                }

                picked.Add(best);
                rest.Remove(best);
            }

            foreach (KnowledgeChunk c in rest)
                Log(log, "[REFINE] over the ceiling (" + ceiling + "): " + Name(c) + " rerank " + Fmt(rerankScores[c.Id]) + " -> dropped");

            return kept.Where(c => picked.Contains(c)).ToList();
        }

        // ------------------------------------------------------------------
        // 2) Expand: a meaningful question word that nobody covers
        // ------------------------------------------------------------------

        /// <summary>
        /// Chunks for question words that none of the chosen chunks contains. Never used when nothing was
        /// chosen (an empty result stays empty), and at most <see cref="RetrievalOptions.ExpandMaxChunks"/> chunks.
        /// </summary>
        public static List<KnowledgeChunk> ExpandMissingTerms(
            List<KnowledgeChunk> chosen,
            List<KnowledgeChunk> allChunks,
            TermStats stats,
            RetrievalOptions options,
            Action<string> log)
        {
            var added = new List<KnowledgeChunk>();

            if (!options.ExpandMissingTerms || options.ExpandMaxChunks <= 0 ||
                chosen == null || chosen.Count == 0 || allChunks == null ||
                stats.Terms.Count < 2 || stats.TotalIdf <= 0)
                return added;

            var covered = new HashSet<string>();

            foreach (KnowledgeChunk c in chosen)
                foreach (string t in TokensOf(stats, c)) covered.Add(t);

            // The question must be about something we already found, or this is just noise.
            if (!stats.Terms.Any(covered.Contains)) return added;

            List<string> missing = stats.Terms
                .Where(t => !covered.Contains(t) && stats.Idf[t] / stats.TotalIdf >= options.ExpandMinTermShare)
                .OrderByDescending(t => stats.Idf[t])
                .ToList();

            var chosenIds = new HashSet<string>(chosen.Select(c => c.Id));

            foreach (string term in missing)
            {
                if (added.Count >= options.ExpandMaxChunks) break;

                KnowledgeChunk best = null;
                double bestScore = 0;

                foreach (KnowledgeChunk c in allChunks)
                {
                    if (c == null || string.IsNullOrWhiteSpace(c.Content) || chosenIds.Contains(c.Id)) continue;

                    HashSet<string> tokens = TokensOf(stats, c);

                    if (!tokens.Contains(term)) continue;

                    // Prefer the chunk that also holds the most of the other question words.
                    double score = stats.Terms.Where(tokens.Contains).Sum(t => stats.Idf[t]);

                    if (score > bestScore)
                    {
                        bestScore = score;
                        best = c;
                    }
                }

                if (best != null && chosenIds.Add(best.Id))
                {
                    added.Add(best);
                    Log(log, "[REFINE] expand: \"" + term + "\" was in no chosen chunk -> +" + Name(best));
                }
            }

            return added;
        }

        // ------------------------------------------------------------------
        // 3) Trim: cut long runs of sentences that share nothing with the question
        // ------------------------------------------------------------------

        private static readonly Regex SentenceRegex =
            new Regex(@"[^\.\!\?؟۔…\n]+[\.\!\?؟۔…]*\s*|\n+", RegexOptions.Compiled);

        public static string TrimToRelevant(string content, TermStats stats, RetrievalOptions options)
        {
            if (!options.ChunkTrimEnabled || string.IsNullOrEmpty(content) ||
                content.Length < options.ChunkTrimMinChars || stats.Terms.Count == 0)
                return content;

            List<string> sentences = SentenceRegex.Matches(content).Cast<Match>().Select(m => m.Value).ToList();

            if (sentences.Count < 5) return content;

            var terms = new HashSet<string>(stats.Terms);
            bool[] match = sentences.Select(s => Bm25Ranker.Tokenize(s).Any(terms.Contains)).ToArray();

            // The chunk matched by meaning, not by words: nothing tells us what to cut, so keep it all.
            if (!match.Any(m => m)) return content;

            int n = sentences.Count;
            bool[] keep = new bool[n];

            keep[0] = true; // the opening sentence is usually the subject / heading

            for (int i = 0; i < n; i++)
            {
                if (!match[i]) continue;

                for (int j = Math.Max(0, i - options.ChunkTrimContextSentences);
                     j <= Math.Min(n - 1, i + options.ChunkTrimContextSentences); j++)
                    keep[j] = true;
            }

            // Short gaps are kept (continuity); only runs of 3 or more sentences are cut.
            int run = 0;

            for (int i = 0; i <= n; i++)
            {
                if (i < n && !keep[i]) { run++; continue; }

                if (run > 0 && run < 3)
                    for (int j = i - run; j < i; j++) keep[j] = true;

                run = 0;
            }

            if (keep.All(k => k)) return content;

            var sb = new StringBuilder();
            bool cut = false;

            for (int i = 0; i < n; i++)
            {
                if (keep[i])
                {
                    sb.Append(sentences[i]);
                    cut = false;
                }
                else if (!cut)
                {
                    if (sb.Length > 0 && !char.IsWhiteSpace(sb[sb.Length - 1])) sb.Append(' ');
                    sb.Append("… ");
                    cut = true;
                }
            }

            return sb.ToString().Trim();
        }

        // ------------------------------------------------------------------
        // 4) Overlap between adjacent chunks
        // ------------------------------------------------------------------

        /// <summary>
        /// The chunker repeats the end of a chunk at the start of the next one. When both chunks are in the
        /// context, the repeated start is cut from the second. Works on copies; the input is not changed.
        /// </summary>
        public static List<KnowledgeChunk> MergeOverlap(List<KnowledgeChunk> ordered, RetrievalOptions options, Action<string> log)
        {
            if (!options.MergeOverlap || ordered == null || ordered.Count < 2) return ordered;

            var result = new List<KnowledgeChunk>(ordered.Count);

            result.Add(ordered[0]);

            for (int i = 1; i < ordered.Count; i++)
            {
                KnowledgeChunk previous = result[result.Count - 1];
                KnowledgeChunk current = ordered[i];

                bool adjacent =
                    (previous.FileName ?? string.Empty) == (current.FileName ?? string.Empty) &&
                    (previous.BatchId ?? string.Empty) == (current.BatchId ?? string.Empty) &&
                    current.ChunkIndex == previous.ChunkIndex + 1 &&
                    !string.IsNullOrEmpty(previous.Content) && !string.IsNullOrEmpty(current.Content);

                if (adjacent)
                {
                    int k = OverlapLength(previous.Content, current.Content);

                    if (k >= 20 && k < current.Content.Length)
                    {
                        current = CopyWithContent(current, current.Content.Substring(k).TrimStart());
                        Log(log, "[REFINE] overlap " + k + " chars cut from " + Name(current));
                    }
                }

                result.Add(current);
            }

            return result;
        }

        private static int OverlapLength(string previous, string next)
        {
            int max = Math.Min(Math.Min(previous.Length, next.Length), 400);

            for (int k = max; k >= 20; k--)
            {
                if (previous.EndsWith(next.Substring(0, k), StringComparison.Ordinal)) return k;
            }

            return 0;
        }

        // ------------------------------------------------------------------
        // Helpers
        // ------------------------------------------------------------------

        public static KnowledgeChunk CopyWithContent(KnowledgeChunk source, string content)
        {
            return new KnowledgeChunk
            {
                Id = source.Id,
                FileName = source.FileName,
                DocumentId = source.DocumentId,
                BatchId = source.BatchId,
                ChunkIndex = source.ChunkIndex,
                Content = content,
                Embedding = source.Embedding,
                Date = source.Date,
                SimilarityScore = source.SimilarityScore
            };
        }

        public static double Jaccard(HashSet<string> a, HashSet<string> b)
        {
            if (a.Count == 0 || b.Count == 0) return 0;

            int common = a.Count(b.Contains);

            return (double)common / (a.Count + b.Count - common);
        }

        /// <summary>Rough token count: about 3 characters per token for Persian text with Llama-like tokenizers.</summary>
        public static int EstimateTokens(int characters)
        {
            return (int)Math.Ceiling(characters / 3.0);
        }

        private static double Clamp01(double value)
        {
            return value < 0 ? 0 : (value > 1 ? 1 : value);
        }

        private static string Name(KnowledgeChunk c)
        {
            return c.FileName + "#" + c.ChunkIndex;
        }

        private static string Fmt(double value)
        {
            return value.ToString("0.00", CultureInfo.InvariantCulture);
        }

        private static void Log(Action<string> log, string message)
        {
            if (log != null) log(message);
        }
    }
}
