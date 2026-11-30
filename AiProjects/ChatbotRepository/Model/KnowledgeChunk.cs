using System;

namespace AiProjects
{
    public class KnowledgeChunk
    {
        public string Id { get; set; }

        public string FileName { get; set; }

        public string DocumentId { get; set; }

        public string BatchId { get; set; }

        public int ChunkIndex { get; set; }

        public string Content { get; set; }

        public float[] Embedding { get; set; }

        public DateTime Date { get; set; }
        public float SimilarityScore { get; internal set; }
    }
}