using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace AiProjects
{
    public static class Bm25Ranker
    {
        private const double K1 = 1.5;
        private const double B = 0.75;
        private const double MinCoverage = 0.5;
        private const double MinRelativeScore = 0.30;

        private static readonly HashSet<string> StopWords = new HashSet<string>
        {
            "و","در","به","از","که","را","این","آن","با","برای","بر","تا","هم","یا",
            "است","هست","هستند","بود","بوده","شد","شود","شوند","کرد","کرده","کند","کنند",
            "دارد","دارند","باشد","باشند","می","نمی","های","ها","ای","ی","تر","ترین",
            "چه","چی","چند","چقدر","کدام","کدوم","کی","کجا","چرا","چگونه","چطور","آیا",
            "هر","یک","من","ما","شما","او","آنها","اینها","بگو","بده","بگویید",
            "توضیح","درباره","مورد","همه","هرچی","هرچه","اطلاعات","بیشتر"
        };

        private static string NormalizeDigits(string s)
        {
            var sb = new StringBuilder(s.Length);
            foreach (char c in s)
            {
                if (c >= '۰' && c <= '۹') sb.Append((char)('0' + (c - '۰')));
                else if (c >= '٠' && c <= '٩') sb.Append((char)('0' + (c - '٠')));
                else sb.Append(c);
            }
            return sb.ToString();
        }

        public static List<string> Tokenize(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return new List<string>();
            text = text.Normalize().NormalizeQuestionText();
            text = NormalizeDigits(text).ToLowerInvariant();
            return Regex.Matches(text, @"[\p{L}\p{N}]+")
                .Cast<Match>().Select(m => m.Value)
                .Where(t => (t.Length > 1 || char.IsDigit(t[0])) && !StopWords.Contains(t))
                .ToList();
        }

        public static List<KnowledgeChunk> Rank(string query, List<KnowledgeChunk> chunks, int topK)
        {
            var result = new List<KnowledgeChunk>();
            if (string.IsNullOrWhiteSpace(query) || chunks == null || chunks.Count == 0 || topK <= 0) return result;
            var queryTokens = Tokenize(query).Distinct().ToList();
            if (queryTokens.Count == 0) return result;
            var docs = chunks.Where(c => c != null && !string.IsNullOrWhiteSpace(c.Content)).ToList();
            if (docs.Count == 0) return result;
            var docTokens = docs.Select(d => Tokenize(d.Content)).ToList();
            double avgLength = docTokens.Average(t => (double)t.Count);
            if (avgLength <= 0) return result;

            var df = new Dictionary<string, int>();
            foreach (var tokens in docTokens)
                foreach (var term in tokens.Distinct())
                { int n; df.TryGetValue(term, out n); df[term] = n + 1; }

            int totalDocs = docs.Count;
            var scored = new List<Tuple<KnowledgeChunk, double>>();
            for (int i = 0; i < docs.Count; i++)
            {
                var tokens = docTokens[i];
                if (tokens.Count == 0) continue;
                var tf = tokens.GroupBy(t => t).ToDictionary(g => g.Key, g => g.Count());
                double score = 0; int matched = 0;
                foreach (string term in queryTokens)
                {
                    int f;
                    if (!tf.TryGetValue(term, out f)) continue;
                    matched++;
                    int n = df[term];
                    double idf = Math.Log(1.0 + (totalDocs - n + 0.5) / (n + 0.5));
                    double denom = f + K1 * (1 - B + B * tokens.Count / avgLength);
                    score += idf * (f * (K1 + 1)) / denom;
                }
                if (score <= 0) continue;
                double coverage = (double)matched / queryTokens.Count;
                if (coverage < MinCoverage) continue;
                scored.Add(Tuple.Create(docs[i], score));
            }
            if (scored.Count == 0) return result;
            double best = scored.Max(x => x.Item2);
            return scored.Where(x => x.Item2 >= best * MinRelativeScore)
                .OrderByDescending(x => x.Item2).Take(topK).Select(x => x.Item1).ToList();
        }
    }
}
