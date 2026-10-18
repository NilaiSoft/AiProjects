using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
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

        public async Task<List<SearchResult>> SearchHybridAsync(
    string query,
    int topK = 30,
    int candidateCount = 100)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new List<SearchResult>();

            query = query.Normalize().NormalizeQuestionText();

            float[] queryEmbedding =
                await _embedding.CreateEmbeddingAsync(query);

            List<KnowledgeChunk> chunks = _store.Load();

            if (chunks == null || chunks.Count == 0)
                return new List<SearchResult>();

            chunks = chunks
                .Where(c =>
                    c != null &&
                    !string.IsNullOrWhiteSpace(c.Content))
                .ToList();

            // -----------------------------------------
            // 1. Semantic Search
            // -----------------------------------------

            var semanticResults = new List<SearchResult>();

            foreach (KnowledgeChunk chunk in chunks)
            {
                if (chunk.Embedding == null ||
                    chunk.Embedding.Length == 0 ||
                    queryEmbedding == null ||
                    chunk.Embedding.Length != queryEmbedding.Length)
                    continue;

                try
                {
                    double score = CosineSimilarity(
                        queryEmbedding,
                        chunk.Embedding);

                    semanticResults.Add(new SearchResult
                    {
                        Chunk = chunk,
                        Score = score
                    });
                }
                catch
                {
                    // بردار نامعتبر را نادیده بگیر.
                }
            }

            semanticResults = semanticResults
                .OrderByDescending(x => x.Score)
                .Take(candidateCount)
                .ToList();

            // -----------------------------------------
            // 2. Lexical Search: BM25
            // -----------------------------------------

            var documents = chunks.Select(chunk => new
            {
                Chunk = chunk,
                Tokens = Tokenize(chunk.Content)
            }).ToList();

            List<string> queryTokens = Tokenize(query);

            if (queryTokens.Count == 0)
                return semanticResults.Take(topK).ToList();

            double avgLength = documents.Average(
                d => (double)d.Tokens.Count);

            if (avgLength <= 0)
                avgLength = 1;

            int documentCount = documents.Count;

            var documentFrequency = new Dictionary<string, int>();

            foreach (var document in documents)
            {
                foreach (string token in document.Tokens.Distinct())
                {
                    if (!documentFrequency.ContainsKey(token))
                        documentFrequency[token] = 0;

                    documentFrequency[token]++;
                }
            }

            const double k1 = 1.5;
            const double b = 0.75;

            var lexicalResults = new List<SearchResult>();

            foreach (var document in documents)
            {
                double score = 0;

                var termFrequency = document.Tokens
                    .GroupBy(t => t)
                    .ToDictionary(g => g.Key, g => g.Count());

                foreach (string token in queryTokens.Distinct())
                {
                    int tf;

                    if (!termFrequency.TryGetValue(token, out tf))
                        continue;

                    int df = documentFrequency[token];

                    double idf = Math.Log(
                        1.0 +
                        (documentCount - df + 0.5) /
                        (df + 0.5));

                    double denominator =
                        tf + k1 *
                        (1 - b + b *
                        document.Tokens.Count / avgLength);

                    score += idf *
                        (tf * (k1 + 1)) /
                        denominator;
                }

                if (score > 0)
                {
                    lexicalResults.Add(new SearchResult
                    {
                        Chunk = document.Chunk,
                        Score = score
                    });
                }
            }

            lexicalResults = lexicalResults
                .OrderByDescending(x => x.Score)
                .Take(candidateCount)
                .ToList();

            // -----------------------------------------
            // 3. Reciprocal Rank Fusion (RRF)
            // -----------------------------------------

            const int rrfK = 60;

            var fusedScores = new Dictionary<KnowledgeChunk, double>();

            Action<List<SearchResult>> addRanks = rankedResults =>
            {
                for (int i = 0; i < rankedResults.Count; i++)
                {
                    KnowledgeChunk chunk = rankedResults[i].Chunk;

                    double contribution =
                        1.0 / (rrfK + i + 1);

                    if (!fusedScores.ContainsKey(chunk))
                        fusedScores[chunk] = 0;

                    fusedScores[chunk] += contribution;
                }
            };

            addRanks(semanticResults);
            addRanks(lexicalResults);

            return fusedScores
                .Select(pair => new SearchResult
                {
                    Chunk = pair.Key,
                    Score = pair.Value
                })
                .OrderByDescending(x => x.Score)
                .Take(topK)
                .ToList();
        }

        private static List<string> Tokenize(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new List<string>();

            text = text.Normalize().NormalizeQuestionText();

            return Regex.Matches(text, @"[\p{L}\p{N}]+")
                .Cast<Match>()
                .Select(m => m.Value)
                .Where(t => t.Length > 1)
                .ToList();
        }
    }
}
