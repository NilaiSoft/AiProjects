using System;
using System.Configuration;
using System.Globalization;

namespace AiProjects
{
    /// <summary>
    /// Tunable knobs of the retrieval (search) stage.
    /// Values come from appSettings (keys "Retrieval.*"); a missing or invalid
    /// key falls back to the default below.
    /// </summary>
    public sealed class RetrievalOptions
    {
        /// <summary>How many candidates each ranker (dense / BM25) may contribute.</summary>
        public int CandidateCount { get; set; }

        /// <summary>
        /// Absolute floor for the cosine similarity of a dense hit.
        /// Below this a chunk is never "relevant", however it ranks.
        /// </summary>
        public double MinSemanticScore { get; set; }

        /// <summary>
        /// Relative gate: a dense hit must also be within this distance of the
        /// best dense hit. Removes the long tail of "least bad" chunks.
        /// </summary>
        public double SemanticMargin { get; set; }

        /// <summary>
        /// One topic can be written in several files. The relative gate above is meant for
        /// chunks of the same document, so it would drop the second file whenever its wording
        /// scores a bit lower. With this value above 0, the best chunk of EVERY file is also
        /// kept when it passes MinSemanticScore and is within this distance of the best hit.
        /// 0 = off (old behaviour).
        /// </summary>
        public double PerFileMargin { get; set; }

        /// <summary>
        /// Text is cut into chunks, so an explanation is often split between two chunks.
        /// For every chunk that is returned, this many chunks before and after it (same file)
        /// are added too. 0 = off. The total number of chunks stays under a hard cap.
        /// </summary>
        public int NeighborChunks { get; set; }

        /// <summary>
        /// Share of the question's informative terms (weighted by IDF) that a
        /// chunk must contain to count as a keyword (BM25) hit.
        /// </summary>
        public double MinKeywordCoverage { get; set; }

        /// <summary>A BM25 hit must reach this fraction of the best BM25 score.</summary>
        public double MinKeywordRelativeScore { get; set; }

        /// <summary>
        /// A question term that appears in more than this fraction of all chunks
        /// is ignored by BM25 (a corpus-specific stop word). Only used when the
        /// collection has at least 4 chunks.
        /// </summary>
        public double MaxTermDocRatio { get; set; }

        /// <summary>
        /// Also search with the question translated Persian &lt;-&gt; English, so documents in
        /// the other language are found too (costs one short LLM call per question).
        /// </summary>
        public bool CrossLingual { get; set; }

        /// <summary>Ollama chat model used for the translation.</summary>
        public string TranslationModel { get; set; }

        /// <summary>Seconds to wait for the translation before searching without it.</summary>
        public int TranslationTimeoutSeconds { get; set; }

        public string OllamaBaseUrl { get; set; }

        /// <summary>Weight of the dense ranker in the RRF fusion.</summary>
        public double SemanticWeight { get; set; }

        /// <summary>Weight of the BM25 ranker in the RRF fusion.</summary>
        public double KeywordWeight { get; set; }

        // ---- The steps after the first ranking (see RetrievalRefiner) ----

        /// <summary>
        /// Most chunks chosen by the search (before neighbours). It replaces the fixed "limit" argument when it
        /// is larger: the number of chunks follows the relevance, and this is only the ceiling.
        /// </summary>
        public int MaxChunks { get; set; }

        /// <summary>Most chunks in the final context, neighbours and expansions included.</summary>
        public int MaxContextChunks { get; set; }

        /// <summary>Order by semantic score + keyword coverage together (not by RRF alone).</summary>
        public bool RerankEnabled { get; set; }

        /// <summary>Two chunks whose word sets are this similar (Jaccard, 0..1) are duplicates. 0 = off.</summary>
        public double DuplicateSimilarity { get; set; }

        /// <summary>MMR: 1 = only relevance, lower = more variety, when there are more candidates than MaxChunks.</summary>
        public double MmrLambda { get; set; }

        /// <summary>Look up a meaningful question word that no chosen chunk contains.</summary>
        public bool ExpandMissingTerms { get; set; }

        /// <summary>At most this many chunks are added that way.</summary>
        public int ExpandMaxChunks { get; set; }

        /// <summary>A missing word counts only when it holds at least this share of the question's total IDF weight.</summary>
        public double ExpandMinTermShare { get; set; }

        /// <summary>Neighbour chunks are added only for the best N chunks. 0 = for all (old behaviour).</summary>
        public int NeighborMaxHits { get; set; }

        /// <summary>
        /// Cut long runs of sentences with no question word from long chunks. Only chunks that the keyword
        /// ranking accepted are trimmed (a chunk found only by meaning is never cut).
        /// </summary>
        public bool ChunkTrimEnabled { get; set; }

        /// <summary>Only chunks at least this long (characters) are trimmed.</summary>
        public int ChunkTrimMinChars { get; set; }

        /// <summary>Sentences kept before and after every sentence that has a question word.</summary>
        public int ChunkTrimContextSentences { get; set; }

        /// <summary>Cut the text that the chunker repeated between two adjacent chunks.</summary>
        public bool MergeOverlap { get; set; }

        /// <summary>
        /// Add the "answer only from the documents, as completely as possible" rules to the end of the system
        /// prompt (the prompt stored in the database is not changed).
        /// </summary>
        public bool GroundingRules { get; set; }

        public RetrievalOptions()
        {
            MaxChunks = 10;
            MaxContextChunks = 14;
            RerankEnabled = true;
            DuplicateSimilarity = 0.80;
            MmrLambda = 0.70;
            ExpandMissingTerms = true;
            ExpandMaxChunks = 2;
            ExpandMinTermShare = 0.15;
            NeighborMaxHits = 4;
            ChunkTrimEnabled = true;
            ChunkTrimMinChars = 700;
            ChunkTrimContextSentences = 1;
            MergeOverlap = true;
            GroundingRules = true;

            CandidateCount = 30;
            MinSemanticScore = 0.55;
            SemanticMargin = 0.12;
            PerFileMargin = 0.30;
            NeighborChunks = 1;
            MinKeywordCoverage = 0.5;
            MinKeywordRelativeScore = 0.30;
            MaxTermDocRatio = 0.5;
            SemanticWeight = 1.0;
            KeywordWeight = 0.5;
            CrossLingual = true;
            TranslationModel = "llama3.1:8b";
            TranslationTimeoutSeconds = 120;
            OllamaBaseUrl = "http://127.0.0.1:11434";
        }

        /// <summary>
        /// "List" questions ("برنامه‌های شبکه یک", "همهٔ شرایط ...") have their answer spread over many
        /// chunks. When true, such questions get a bigger budget (more chunks, neighbours).
        /// The chunks themselves are never changed.
        /// </summary>
        public bool ListBoost { get; set; } = true;

        /// <summary>
        /// Returns the options to use for this question: a copy with a bigger budget when the
        /// question asks for a list / several items, otherwise this same instance.
        /// </summary>
        public RetrievalOptions ForQuestion(string question)
        {
            if (!ListBoost || !IsListQuestion(question))
                return this;

            var o = (RetrievalOptions)MemberwiseClone();

            o.MaxChunks = Math.Max(MaxChunks, 16);
            o.MaxContextChunks = Math.Max(MaxContextChunks, 24);
            o.NeighborChunks = Math.Max(NeighborChunks, 1);
            o.NeighborMaxHits = Math.Max(NeighborMaxHits, 6);
            o.ExpandMaxChunks = Math.Max(ExpandMaxChunks, 3);

            return o;
        }

        private static readonly string[] ListWords =
        {
            "لیست", "فهرست", "همه", "تمام", "تمامی", "موارد", "مراحل", "انواع", "اسامی",
            "برنامه", "شرایط", "ویژگی", "مزایا", "معایب", "کدام", "چه چیزهایی", "چند",
            "list", "all", "which", "what are"
        };

        /// <summary>True when the question probably needs several items (plural words or list words).</summary>
        public static bool IsListQuestion(string question)
        {
            if (string.IsNullOrWhiteSpace(question)) return false;

            string q = question.ToLowerInvariant().Replace('\u200c', ' ');

            foreach (string word in ListWords)
                if (q.Contains(word)) return true;

            foreach (string token in q.Split(new[] { ' ', '\t', '\r', '\n', '،', '؟', '?', '.', ',' },
                         StringSplitOptions.RemoveEmptyEntries))
            {
                if (token == "ها" || token == "های") return true;
                if (token.Length >= 5 && (token.EndsWith("ها") || token.EndsWith("های"))) return true;
            }

            return false;
        }

        public static RetrievalOptions FromConfig()
        {
            var o = new RetrievalOptions();

            o.ListBoost = ReadBool("Retrieval.ListBoost", o.ListBoost);
            o.MaxChunks = ReadInt("Retrieval.MaxChunks", o.MaxChunks, 1, 50);
            o.MaxContextChunks = ReadInt("Retrieval.MaxContextChunks", o.MaxContextChunks, 1, 60);
            o.RerankEnabled = ReadBool("Retrieval.RerankEnabled", o.RerankEnabled);
            o.DuplicateSimilarity = ReadDouble("Retrieval.DuplicateSimilarity", o.DuplicateSimilarity);
            o.MmrLambda = ReadDouble("Retrieval.MmrLambda", o.MmrLambda);
            o.ExpandMissingTerms = ReadBool("Retrieval.ExpandMissingTerms", o.ExpandMissingTerms);
            o.ExpandMaxChunks = ReadInt("Retrieval.ExpandMaxChunks", o.ExpandMaxChunks, 0, 10);
            o.ExpandMinTermShare = ReadDouble("Retrieval.ExpandMinTermShare", o.ExpandMinTermShare);
            o.NeighborMaxHits = ReadInt("Retrieval.NeighborMaxHits", o.NeighborMaxHits, 0, 50);
            o.ChunkTrimEnabled = ReadBool("Retrieval.ChunkTrimEnabled", o.ChunkTrimEnabled);
            o.ChunkTrimMinChars = ReadInt("Retrieval.ChunkTrimMinChars", o.ChunkTrimMinChars, 100, 100000);
            o.ChunkTrimContextSentences = ReadInt("Retrieval.ChunkTrimContextSentences", o.ChunkTrimContextSentences, 0, 10);
            o.MergeOverlap = ReadBool("Retrieval.MergeOverlap", o.MergeOverlap);
            o.GroundingRules = ReadBool("Retrieval.GroundingRules", o.GroundingRules);
            o.CandidateCount = ReadInt("Retrieval.CandidateCount", o.CandidateCount, 1, 1000);
            o.MinSemanticScore = ReadDouble("Retrieval.MinSemanticScore", o.MinSemanticScore);
            o.SemanticMargin = ReadDouble("Retrieval.SemanticMargin", o.SemanticMargin);
            o.PerFileMargin = ReadDouble("Retrieval.PerFileMargin", o.PerFileMargin);
            o.NeighborChunks = ReadInt("Retrieval.NeighborChunks", o.NeighborChunks, 0, 3);
            o.MinKeywordCoverage = ReadDouble("Retrieval.MinKeywordCoverage", o.MinKeywordCoverage);
            o.MinKeywordRelativeScore = ReadDouble("Retrieval.MinKeywordRelativeScore", o.MinKeywordRelativeScore);
            o.MaxTermDocRatio = ReadDouble("Retrieval.MaxTermDocRatio", o.MaxTermDocRatio);
            o.SemanticWeight = ReadDouble("Retrieval.SemanticWeight", o.SemanticWeight);
            o.KeywordWeight = ReadDouble("Retrieval.KeywordWeight", o.KeywordWeight);
            o.CrossLingual = ReadBool("Retrieval.CrossLingual", o.CrossLingual);
            o.TranslationModel = ReadString("Retrieval.TranslationModel", o.TranslationModel);
            o.TranslationTimeoutSeconds = ReadInt("Retrieval.TranslationTimeoutSeconds", o.TranslationTimeoutSeconds, 1, 300);
            o.OllamaBaseUrl = ReadString("Retrieval.OllamaBaseUrl", o.OllamaBaseUrl);

            return o;
        }

        private static string ReadString(string key, string defaultValue)
        {
            string value = ConfigurationManager.AppSettings[key];

            return string.IsNullOrWhiteSpace(value) ? defaultValue : value.Trim();
        }

        private static bool ReadBool(string key, bool defaultValue)
        {
            bool parsed;

            return bool.TryParse(ConfigurationManager.AppSettings[key], out parsed)
                ? parsed
                : defaultValue;
        }

        private static int ReadInt(string key, int defaultValue, int min, int max)
        {
            int parsed;

            if (!int.TryParse(
                    ConfigurationManager.AppSettings[key],
                    NumberStyles.Integer,
                    CultureInfo.InvariantCulture,
                    out parsed))
                return defaultValue;

            return Math.Max(min, Math.Min(max, parsed));
        }

        private static double ReadDouble(string key, double defaultValue)
        {
            double parsed;

            if (!double.TryParse(
                    ConfigurationManager.AppSettings[key],
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out parsed) ||
                double.IsNaN(parsed) ||
                double.IsInfinity(parsed))
                return defaultValue;

            return parsed;
        }
    }
}
