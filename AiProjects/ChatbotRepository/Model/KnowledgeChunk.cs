using System;

namespace AiProjects
{
    public class KnowledgeChunk
    {
        public string Id { get; set; }

        public string FileName { get; set; }

        public int ChunkIndex { get; set; }

        public string Content { get; set; }

        public float[] Embedding { get; set; }

        public DateTime Date { get; set; }
        public string SourcePath { get; set; }
    }
}