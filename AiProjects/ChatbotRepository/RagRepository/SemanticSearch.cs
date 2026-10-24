using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AiProjects
{
    public class SemanticSearch
    {
        private readonly OllamaEmbedding _embedding;

        private readonly LocalVectorStore _store;

        public SemanticSearch(
            OllamaEmbedding embedding,
            LocalVectorStore store)
        {
            _embedding = embedding;
            _store = store;
        }

        public async Task<List<KnowledgeChunk>> SearchAsync(
            string query,
            int topK = 8)
        {
            List<SearchResult> results =
                await SearchWithScoreAsync(
                    query,
                    topK);

            return results
                .Select(x => x.Chunk)
                .ToList();
        }


        public async Task<List<SearchResult>> SearchWithScoreAsync(
            string query,
            int topK = 8,
            int candidateCount = 100)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new List<SearchResult>();

            query = query.Normalize().NormalizeQuestionText();

            float[] queryEmbedding =
                await _embedding.CreateEmbeddingAsync(query);

            List<KnowledgeChunk> chunks = _store.Load();

            List<SearchResult> results = new List<SearchResult>();

            foreach (KnowledgeChunk chunk in chunks)
            {
                if (chunk == null ||
                    string.IsNullOrWhiteSpace(chunk.Content) ||
                    chunk.Embedding == null ||
                    chunk.Embedding.Length == 0)
                    continue;

                // بردارهای با ابعاد متفاوت قابل مقایسه نیستند.
                if (queryEmbedding == null ||
                    queryEmbedding.Length != chunk.Embedding.Length)
                    continue;

                double similarity;

                try
                {
                    similarity = CosineSimilarity(
                        queryEmbedding,
                        chunk.Embedding);
                }
                catch
                {
                    continue;
                }

                results.Add(new SearchResult
                {
                    Chunk = chunk,
                    Score = similarity
                });
            }

            // ابتدا بهترین کاندیداها را نگه دار.
            var candidates = results
                .OrderByDescending(x => x.Score)
                .Take(Math.Max(topK, candidateCount))
                .ToList();

            // در نسخه فعلی، همان بهترین topK نتیجه نهایی است.
            return candidates
                .Take(topK)
                .ToList();
        }

        private double CosineSimilarity(
            float[] vectorA,
            float[] vectorB)
        {
            if (
                vectorA == null ||
                vectorB == null)
            {
                return 0;
            }

            if (
                vectorA.Length !=
                vectorB.Length)
            {
                throw new Exception(
                    "Dimension mismatch. " +
                    "Query = " +
                    vectorA.Length +
                    ", Document = " +
                    vectorB.Length);
            }

            double dotProduct = 0;

            double magnitudeA = 0;

            double magnitudeB = 0;

            for (
                int i = 0;
                i < vectorA.Length;
                i++)
            {
                dotProduct +=
                    vectorA[i] *
                    vectorB[i];

                magnitudeA +=
                    vectorA[i] *
                    vectorA[i];

                magnitudeB +=
                    vectorB[i] *
                    vectorB[i];
            }

            if (
                magnitudeA == 0 ||
                magnitudeB == 0)
            {
                return 0;
            }

            return
                dotProduct /
                (
                    Math.Sqrt(magnitudeA) *
                    Math.Sqrt(magnitudeB)
                );
        }
    }
}
