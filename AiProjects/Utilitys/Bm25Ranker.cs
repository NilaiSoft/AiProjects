using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace AiProjects
{
    public static class Bm25Ranker
    {
        private const double K1 = 1.5;
        private const double B = 0.75;

        public static List<string> Tokenize(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return new List<string>();

            text = text.Normalize().NormalizeQuestionText();

            return Regex.Matches(
            text.ToLowerInvariant(),
            @"[\p{L}\p{N}]+")
            .Cast<Match>()
            .Select(m => m.Value)
            .Where(t => t.Length > 1)
            .ToList();
        }

        public static List<KnowledgeChunk> Rank(
        string query,
        List<KnowledgeChunk> chunks,
        int topK)
        {
            var result = new List<KnowledgeChunk>();

            if (string.IsNullOrWhiteSpace(query) ||
            chunks == null ||
            chunks.Count == 0 ||
            topK <= 0)
                return result;

            var queryTokens = Tokenize(query).Distinct().ToList();
            if (queryTokens.Count == 0)
                return result;

            // فقط چانک‌های دارای محتوا
            var docs = chunks
            .Where(c => c != null && !string.IsNullOrWhiteSpace(c.Content))
            .ToList();

            if (docs.Count == 0)
                return result;

            var docTokens = docs
            .Select(d => Tokenize(d.Content))
            .ToList();

            double avgLength = docTokens.Average(t => (double)t.Count);
            if (avgLength <= 0)
                return result;

            // Document Frequency
            var df = new Dictionary<string, int>();
            foreach (var tokens in docTokens)
            {
                foreach (var term in tokens.Distinct())
                {
                    int n;
                    df.TryGetValue(term, out n);
                    df[term] = n + 1;
                }
            }

            int totalDocs = docs.Count;
            var scored = new List<KeyValuePair<KnowledgeChunk, double>>();

            for (int i = 0; i < docs.Count; i++)
            {
                var tokens = docTokens[i];
                if (tokens.Count == 0)
                    continue;

                var tf = tokens
                .GroupBy(t => t)
                .ToDictionary(g => g.Key, g => g.Count());

                double score = 0;

                foreach (string term in queryTokens)
                {
                    int f;
                    if (!tf.TryGetValue(term, out f))
                        continue;

                    int n = df[term];

                    double idf = Math.Log(
                    1.0 + (totalDocs - n + 0.5) / (n + 0.5));

                    double denom = f + K1 *
                    (1 - B + B * tokens.Count / avgLength);

                    score += idf * (f * (K1 + 1)) / denom;
                }

                if (score > 0)
                    scored.Add(new KeyValuePair<KnowledgeChunk, double>(
                    docs[i], score));
            }

            return scored
            .OrderByDescending(x => x.Value)
            .Take(topK)
            .Select(x => x.Key)
            .ToList();
        }
    }
}