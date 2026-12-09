using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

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
            var results = await HybridSearchAsync(
                query,
                topK: topK,
                candidateCount: 100);

            var res = results
                .Select(x => x.Chunk)
                .ToList();

            return res;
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
                    Score = similarity,
                    SemanticScore = similarity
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


        public async Task<List<SearchResult>> HybridSearchAsync(
            string query,
            int topK = 8,
            int candidateCount = 100,
            double minSemanticScore = 0.0)
        {
            if (string.IsNullOrWhiteSpace(query))
                return new List<SearchResult>();

            if (topK <= 0 || candidateCount <= 0)
                return new List<SearchResult>();

            query = query.Normalize().NormalizeQuestionText();

            // 1. Query embedding
            float[] queryEmbedding =
                await _embedding.CreateEmbeddingAsync(query);

            if (queryEmbedding == null ||
                queryEmbedding.Length == 0)
                return new List<SearchResult>();

            // 2. Load chunks
            var chunks = _store.Load();

            if (chunks == null || chunks.Count == 0)
                return new List<SearchResult>();

            // 3. Prepare valid documents
            var documents = chunks
                .Select((chunk, index) => (Chunk: chunk, Index: index))
                .Where(x =>
                    x.Chunk != null &&
                    !string.IsNullOrWhiteSpace(x.Chunk.Content))
                .ToList();

            // 4. Semantic Search
            var semanticResults = new List<(int Index, double Score)>();

            // Cosine score of every valid chunk (before the candidate cut),
            // so that keyword-only hits still carry their real similarity.
            var semanticScoreByIndex = new Dictionary<int, double>();

            foreach (var item in documents)
            {
                var embedding = item.Chunk.Embedding;

                if (embedding == null ||
                    embedding.Length != queryEmbedding.Length)
                    continue;

                double score;

                try
                {
                    score = CosineSimilarity(
                        queryEmbedding,
                        embedding);
                }
                catch
                {
                    continue;
                }

                if (double.IsNaN(score) ||
                    double.IsInfinity(score) ||
                    score < minSemanticScore)
                    continue;

                semanticResults.Add((item.Index, score));
                semanticScoreByIndex[item.Index] = score;
            }

            semanticResults = semanticResults
                .OrderByDescending(x => x.Score)
                .Take(candidateCount)
                .ToList();

            // 5. Keyword Search using BM25
            var keywordResults = SearchBM25(
                query,
                documents,
                candidateCount);

            // 6. Reciprocal Rank Fusion
            const int rrfK = 60;

            var fusedScores = new Dictionary<int, double>();

            for (int i = 0; i < semanticResults.Count; i++)
            {
                int index = semanticResults[i].Index;

                double currentScore = 0;

                fusedScores.TryGetValue(index, out currentScore);

                fusedScores[index] =
                    currentScore + 1.0 / (rrfK + i + 1);
            }

            for (int i = 0; i < keywordResults.Count; i++)
            {
                int index = keywordResults[i].Index;

                double currentScore = 0;

                fusedScores.TryGetValue(index, out currentScore);

                fusedScores[index] =
                    currentScore + 1.0 / (rrfK + i + 1);
            }

            var keywordScoreByIndex = keywordResults.ToDictionary(
                x => x.Index,
                x => x.Score);

            // 7. Final ranking
            var chunkLookup = documents.ToDictionary(
                x => x.Index,
                x => x.Chunk);

            return fusedScores
                .OrderByDescending(x => x.Value)
                .Take(topK)
                .Select(x =>
                {
                    double semanticScore;
                    double keywordScore;

                    semanticScoreByIndex.TryGetValue(x.Key, out semanticScore);
                    keywordScoreByIndex.TryGetValue(x.Key, out keywordScore);

                    return new SearchResult
                    {
                        Chunk = chunkLookup[x.Key],
                        Score = x.Value,
                        SemanticScore = semanticScore,
                        KeywordScore = keywordScore
                    };
                })
                .ToList();
        }


        private List<string> Tokenize(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new List<string>();

            text = text.Normalize().NormalizeQuestionText();

            return Regex.Matches(
                    text.ToLowerInvariant(),
                    @"[\p{L}\p{N}]+")
                .Cast<Match>()
                .Select(x => x.Value)
                .Where(x => x.Length > 1)
                .ToList();
        }

        private List<(int Index, double Score)> SearchBM25(
            string query,
            List<(KnowledgeChunk Chunk, int Index)> documents,
            int topK)
        {
            const double k1 = 1.5;
            const double b = 0.75;

            var queryTokens = Tokenize(query)
                .Distinct()
                .ToList();

            if (queryTokens.Count == 0 || documents.Count == 0)
                return new List<(int, double)>();

            var documentTokens = documents.Select(x =>
                Tokenize(
                    x.Chunk.Content.Normalize()
                        .NormalizeQuestionText()
                )
            ).ToList();

            int totalDocuments = documents.Count;

            double avgLength = documentTokens.Average(
                x => (double)x.Count);

            if (avgLength <= 0)
                return new List<(int, double)>();

            // Document frequency
            var documentFrequency = new Dictionary<string, int>();

            foreach (var tokens in documentTokens)
            {
                foreach (var term in tokens.Distinct())
                {
                    int currentFrequency = 0;

                    documentFrequency.TryGetValue(
                        term,
                        out currentFrequency);

                    documentFrequency[term] = currentFrequency + 1;
                }
            }

            var results = new List<(int Index, double Score)>();

            for (int i = 0; i < documents.Count; i++)
            {
                var tokens = documentTokens[i];

                if (tokens.Count == 0)
                    continue;

                var frequencies = tokens
                    .GroupBy(x => x)
                    .ToDictionary(g => g.Key, g => g.Count());

                double score = 0;
                int docLength = tokens.Count;

                foreach (string term in queryTokens)
                {
                    if (!frequencies.TryGetValue(term, out int tf))
                        continue;

                    int df = documentFrequency[term];

                    double idf = Math.Log(
                        1.0 +
                        (totalDocuments - df + 0.5) /
                        (df + 0.5));

                    double denominator =
                        tf + k1 * (
                            1 - b + b * docLength / avgLength);

                    double termScore =
                        idf *
                        (tf * (k1 + 1)) /
                        denominator;

                    score += termScore;
                }

                if (score > 0)
                {
                    results.Add((
                        documents[i].Index,
                        score
                    ));
                }
            }

            var res = results
                .OrderByDescending(x => x.Score)
                .Take(topK)
                .ToList();

            return res;
        }
    }
}
