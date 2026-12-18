using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace AiProjects
{
    /// <summary>One keyword (BM25) hit with the evidence behind it.</summary>
    public sealed class Bm25Hit
    {
        public KnowledgeChunk Chunk { get; set; }

        /// <summary>BM25 score.</summary>
        public double Score { get; set; }

        /// <summary>IDF-weighted share of the question terms found in the chunk (0..1).</summary>
        public double Coverage { get; set; }

        public List<string> MatchedTerms { get; set; }
    }

    public static class Bm25Ranker
    {
        private const double K1 = 1.5;
        private const double B = 0.75;

        private static readonly Regex Diacritics =
            new Regex("[ً-ٰٟـ]", RegexOptions.Compiled);

        private static readonly HashSet<string> StopWords = new HashSet<string>
        {
            // حروف و ضمایر و افعال کمکی
            "و","در","به","از","که","را","این","آن","اون","اين","با","برای","بر","تا","هم","یا","اما","ولی","پس",
            "اگر","اگه","چون","زیرا","نیز","همچنین","بین","روی","زیر","پیش","بعد","قبل","سپس","فقط","حتی",
            "است","هست","هستند","هستش","بود","بوده","بودن","شد","شده","شدن","شود","شوند","کرد","کرده","کند","کنند",
            "دارد","دارند","داره","دارم","داری","دارید","باشد","باشند","باید","نباید","می","نمی","های","ها","ای","ی",
            "تر","ترین","خود","خودش","همین","همه","هر","یک","من","ما","شما","او","آنها","اینها",
            // پرسشی‌ها
            "چه","چی","چیه","چیست","چیستند","چند","چنده","چقدر","کدام","کدوم","کی","کیه","کیست","کجا","کجاست","کجاس","چرا","چگونه","چطور","چطوره","آیا","چیزی","چیز",
            // فعل‌های دستوری و محاوره‌ای درخواست
            "بگو","بگویید","بده","بدهید","بدان","بنویس","بنویسید","بفرما","بفرمایید","بازگو","بیان","ارائه",
            "کن","کنید","بکن","بکنید","میکند","میکنه","کنی",
            "میدونی","میدانی","دانی","دونی","میدونید","میدانید","میتونی","میتوانی","توانی","تونی","میشه",
            // کلمات پرکننده
            "توضیح","درباره","مورد","هرچی","هرچه","اطلاعات","بیشتر","لطفا","لطفاً","جزئیات","کامل","کلی","وجود",
            // «رو» محاوره‌ای برای «را» (مثلاً «توانایی‌هاش رو بگو»)
            "رو"
        };

        private static string NormalizeDigits(string s)
        {
            var sb = new StringBuilder(s.Length);
            foreach (char c in s)
            {
                if (c >= '۰' && c <= '۹') sb.Append((char)('0' + (c - '۰')));
                else if (c >= '٠' && c <= '٩') sb.Append((char)('0' + (c - '٠')));
                else sb.Append(c);
            }
            return sb.ToString();
        }

        public static List<string> Tokenize(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return new List<string>();

            text = text.Normalize().NormalizeQuestionText();
            text = Diacritics.Replace(text, "");
            text = NormalizeDigits(text).ToLowerInvariant();

            return Regex.Matches(text, @"[\p{L}\p{N}]+")
                .Cast<Match>()
                .Select(m => StripPluralSuffix(m.Value))
                .Where(t => (t.Length > 1 || char.IsDigit(t[0])) && !StopWords.Contains(t))
                .ToList();
        }

        // «کتابها» و «کتاب‌ها» باید با «کتاب» یکی حساب شوند. فقط پسوند چسبیدهٔ «ها/های»
        // و فقط برای کلمه‌های بلند حذف می‌شود تا کلمه‌هایی مثل «نهایی» دست نخورند.
        private static string StripPluralSuffix(string token)
        {
            if (token.Length >= 6 && token.EndsWith("های", StringComparison.Ordinal))
                return token.Substring(0, token.Length - 3);

            if (token.Length >= 5 && token.EndsWith("ها", StringComparison.Ordinal))
                return token.Substring(0, token.Length - 2);

            return token;
        }

        /// <summary>Compatibility wrapper: keyword ranking with settings from App.config.</summary>
        public static List<KnowledgeChunk> Rank(string query, List<KnowledgeChunk> chunks, int topK)
        {
            RetrievalOptions options = RetrievalOptions.FromConfig();
            options.CandidateCount = topK;

            return RankDetailed(query, chunks, options, null)
                .Select(h => h.Chunk)
                .ToList();
        }

        /// <summary>
        /// BM25 with strict relevance rules, so that a chunk is returned only when the
        /// question's meaningful words are really in it:
        ///  1. stop words are removed, and so are terms present in more than
        ///     MaxTermDocRatio of the chunks (corpus-specific stop words);
        ///  2. a chunk must contain at least MinKeywordCoverage of the remaining
        ///     terms, weighted by IDF (a rare word counts more than a common one);
        ///  3. a chunk must reach MinKeywordRelativeScore of the best BM25 score.
        /// </summary>
        public static List<Bm25Hit> RankDetailed(
            string query,
            List<KnowledgeChunk> chunks,
            RetrievalOptions options,
            Action<string> log)
        {
            var result = new List<Bm25Hit>();

            if (options == null) options = RetrievalOptions.FromConfig();

            if (string.IsNullOrWhiteSpace(query) || chunks == null || chunks.Count == 0)
                return result;

            List<string> queryTokens = Tokenize(query).Distinct().ToList();

            if (queryTokens.Count == 0)
            {
                Log(log, "[BM25] no informative term in the question -> no keyword hits");
                return result;
            }

            List<KnowledgeChunk> docs = chunks
                .Where(c => c != null && !string.IsNullOrWhiteSpace(c.Content))
                .ToList();

            if (docs.Count == 0) return result;

            List<List<string>> docTokens = docs.Select(d => Tokenize(d.Content)).ToList();
            double avgLength = docTokens.Average(t => (double)t.Count);

            if (avgLength <= 0) return result;

            var df = new Dictionary<string, int>();

            foreach (List<string> tokens in docTokens)
            {
                foreach (string term in tokens.Distinct())
                {
                    int n;
                    df.TryGetValue(term, out n);
                    df[term] = n + 1;
                }
            }

            int totalDocs = docs.Count;

            // Corpus-specific stop words: a term found in most chunks says nothing.
            if (totalDocs >= 4)
            {
                var kept = new List<string>();

                foreach (string term in queryTokens)
                {
                    int n;
                    df.TryGetValue(term, out n);

                    if ((double)n / totalDocs > options.MaxTermDocRatio)
                        Log(log, "[BM25] ignored common term: " + term + " (in " + n + "/" + totalDocs + " chunks)");
                    else
                        kept.Add(term);
                }

                queryTokens = kept;

                if (queryTokens.Count == 0)
                {
                    Log(log, "[BM25] all question terms are too common -> no keyword hits");
                    return result;
                }
            }

            // A term absent from the whole collection keeps the maximum IDF: it is part
            // of the question, nobody covers it, so it lowers every chunk's coverage.
            var idf = new Dictionary<string, double>();
            double totalIdf = 0;

            foreach (string term in queryTokens)
            {
                int n;
                df.TryGetValue(term, out n);

                double w = Math.Log(1.0 + (totalDocs - n + 0.5) / (n + 0.5));
                idf[term] = w;
                totalIdf += w;
            }

            if (totalIdf <= 0) return result;

            var scored = new List<Bm25Hit>();

            for (int i = 0; i < docs.Count; i++)
            {
                List<string> tokens = docTokens[i];

                if (tokens.Count == 0) continue;

                Dictionary<string, int> tf = tokens
                    .GroupBy(t => t)
                    .ToDictionary(g => g.Key, g => g.Count());

                double score = 0;
                double matchedIdf = 0;
                var matched = new List<string>();

                foreach (string term in queryTokens)
                {
                    int f;
                    if (!tf.TryGetValue(term, out f)) continue;

                    double denom = f + K1 * (1 - B + B * tokens.Count / avgLength);

                    score += idf[term] * (f * (K1 + 1)) / denom;
                    matchedIdf += idf[term];
                    matched.Add(term);
                }

                if (score <= 0) continue;

                double coverage = matchedIdf / totalIdf;

                if (coverage < options.MinKeywordCoverage)
                {
                    Log(log, "[BM25] drop " + Name(docs[i]) + ": coverage " + coverage.ToString("0.00", CultureInfo.InvariantCulture) +
                        " < " + options.MinKeywordCoverage.ToString("0.00", CultureInfo.InvariantCulture) +
                        " (matched: " + string.Join(",", matched) + ")");
                    continue;
                }

                scored.Add(new Bm25Hit
                {
                    Chunk = docs[i],
                    Score = score,
                    Coverage = coverage,
                    MatchedTerms = matched
                });
            }

            if (scored.Count == 0)
            {
                Log(log, "[BM25] no chunk covers the question terms: " + string.Join(",", queryTokens));
                return result;
            }

            double best = scored.Max(x => x.Score);

            foreach (Bm25Hit hit in scored.OrderByDescending(x => x.Score))
            {
                if (hit.Score < best * options.MinKeywordRelativeScore)
                {
                    Log(log, "[BM25] drop " + Name(hit.Chunk) + ": score " + hit.Score.ToString("0.00", CultureInfo.InvariantCulture) +
                        " is far below best " + best.ToString("0.00", CultureInfo.InvariantCulture));
                    continue;
                }

                result.Add(hit);

                if (result.Count >= options.CandidateCount) break;
            }

            foreach (Bm25Hit hit in result)
            {
                Log(log, "[BM25] keep " + Name(hit.Chunk) + ": score " + hit.Score.ToString("0.00", CultureInfo.InvariantCulture) +
                    ", coverage " + hit.Coverage.ToString("0.00", CultureInfo.InvariantCulture) +
                    ", terms " + string.Join(",", hit.MatchedTerms));
            }

            return result;
        }

        private static string Name(KnowledgeChunk c)
        {
            return c.FileName + "#" + c.ChunkIndex;
        }

        private static void Log(Action<string> log, string message)
        {
            if (log != null) log(message);
        }
    }
}
