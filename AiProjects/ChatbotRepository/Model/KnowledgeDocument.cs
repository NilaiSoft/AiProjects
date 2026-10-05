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
        public double Score { get; set; }
    }
}