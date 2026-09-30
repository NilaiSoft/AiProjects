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
            int topK = 3)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return new List<KnowledgeChunk>();
            }


            float[] queryEmbedding =
                await _embedding.CreateEmbeddingAsync(
                    query);


            List<KnowledgeChunk> chunks =
                _store.Load();


            List<SearchResult> results =
                new List<SearchResult>();


            foreach (KnowledgeChunk chunk in chunks)
            {
                if (chunk.Embedding == null ||
                    chunk.Embedding.Length == 0)
                {
                    continue;
                }


                double similarity =
                    CosineSimilarity(
                        queryEmbedding,
                        chunk.Embedding);


                results.Add(
                    new SearchResult
                    {
                        Chunk = chunk,
                        Score = similarity
                    });
            }


            return results
                .OrderByDescending(x => x.Score)
                .Take(topK)
                .Select(x => x.Chunk)
                .ToList();
        }


        public async Task<List<SearchResult>> SearchWithScoreAsync(
            string query,
            int topK = 3)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return new List<SearchResult>();
            }


            float[] queryEmbedding =
                await _embedding.CreateEmbeddingAsync(
                    query);


            List<KnowledgeChunk> chunks =
                _store.Load();


            List<SearchResult> results =
                new List<SearchResult>();


            foreach (KnowledgeChunk chunk in chunks)
            {
                if (chunk.Embedding == null)
                    continue;


                double similarity =
                    CosineSimilarity(
                        queryEmbedding,
                        chunk.Embedding);


                results.Add(
                    new SearchResult
                    {
                        Chunk = chunk,
                        Score = similarity
                    });
            }


            return results
                .OrderByDescending(x => x.Score)
                .Take(topK)
                .ToList();
        }


        private double CosineSimilarity(
            float[] vectorA,
            float[] vectorB)
        {
            if (vectorA == null ||
                vectorB == null)
            {
                return 0;
            }


            if (vectorA.Length != vectorB.Length)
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


            for (int i = 0;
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


            if (magnitudeA == 0 ||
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


    public class SearchResult
    {
        public KnowledgeChunk Chunk { get; set; }

        public double Score { get; set; }
    }
}