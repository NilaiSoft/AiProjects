using System;

namespace AiProjects
{
    public class KnowledgeDocument
    {
        public string Id { get; set; }

        public string FileName { get; set; }

        public string FilePath { get; set; }

        public DateTime Date { get; set; }
    }

    public class SearchResult
    {
        public KnowledgeChunk Chunk { get; set; }

        /// <summary>Ranking score. For hybrid search this is the RRF score (small values, only meaningful for ordering).</summary>
        public double Score { get; set; }

        /// <summary>Cosine similarity of the chunk with the question (0 when not computed). Use this for relevance thresholds.</summary>
        public double SemanticScore { get; set; }

        /// <summary>BM25 keyword score (0 when the chunk had no keyword match).</summary>
        public double KeywordScore { get; set; }
    }
}