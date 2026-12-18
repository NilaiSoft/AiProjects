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

        public RetrievalOptions()
        {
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

        public static RetrievalOptions FromConfig()
        {
            var o = new RetrievalOptions();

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
