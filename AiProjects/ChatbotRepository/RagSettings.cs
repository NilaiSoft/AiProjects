using System;
using System.Configuration;
using System.Globalization;

namespace AiProjects
{
    /// <summary>
    /// Central place for Ollama / Qdrant / retrieval settings.
    /// Values come from the appSettings section of App.config.
    /// If a key is missing or invalid, the previous hardcoded default is used,
    /// so behaviour does not change unless the config is edited.
    /// </summary>
    public static class RagSettings
    {
        // ---------- Ollama ----------

        public static string OllamaBaseUrl
        {
            get { return GetString("Rag.OllamaBaseUrl", "http://127.0.0.1:11434").TrimEnd('/'); }
        }

        public static string OllamaGenerateUrl { get { return OllamaBaseUrl + "/api/generate"; } }

        public static string OllamaChatUrl { get { return OllamaBaseUrl + "/api/chat"; } }

        public static string OllamaEmbeddingUrl { get { return OllamaBaseUrl + "/api/embeddings"; } }

        public static string ChatModel
        {
            get { return GetString("Rag.ChatModel", "llama3.1:8b"); }
        }

        public static string EmbeddingModel
        {
            get { return GetString("Rag.EmbeddingModel", "nomic-embed:latest"); }
        }

        // ---------- Qdrant ----------

        public static string QdrantBaseUrl
        {
            get { return GetString("Rag.QdrantBaseUrl", "http://localhost:6333").TrimEnd('/'); }
        }

        // ---------- Retrieval ----------

        /// <summary>true: BM25 + vector fusion (RRF). false: vector only.</summary>
        public static bool UseHybridSearch
        {
            get { return GetBool("Rag.UseHybridSearch", true); }
        }

        /// <summary>Number of candidates taken from each ranker before fusion.</summary>
        public static int CandidateCount
        {
            get { return GetInt("Rag.CandidateCount", 100, 1, 10000); }
        }

        /// <summary>A chunk is accepted when its cosine similarity is at least this value.</summary>
        public static double MinSemanticScore
        {
            get { return GetDouble("Rag.MinSemanticScore", 0.65); }
        }

        /// <summary>
        /// Lower cosine threshold for chunks that also matched the question by keywords (BM25).
        /// Set equal to MinSemanticScore to disable the keyword "rescue".
        /// </summary>
        public static double MinSemanticScoreWithKeywordMatch
        {
            get { return GetDouble("Rag.MinSemanticScoreWithKeywordMatch", 0.55); }
        }

        /// <summary>Minimum Qdrant score for the Qdrant path. 0 (default) = no filtering.</summary>
        public static double QdrantMinScore
        {
            get { return GetDouble("Rag.QdrantMinScore", 0.0); }
        }

        // ---------- helpers ----------

        private static string GetString(string key, string defaultValue)
        {
            string value = ConfigurationManager.AppSettings[key];

            return string.IsNullOrWhiteSpace(value)
                ? defaultValue
                : value.Trim();
        }

        private static bool GetBool(string key, bool defaultValue)
        {
            bool parsed;

            return bool.TryParse(ConfigurationManager.AppSettings[key], out parsed)
                ? parsed
                : defaultValue;
        }

        private static int GetInt(string key, int defaultValue, int min, int max)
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

        private static double GetDouble(string key, double defaultValue)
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
