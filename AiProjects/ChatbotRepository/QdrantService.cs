
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace AiProjects
{
    public class QdrantService : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly JavaScriptSerializer _serializer;

        private const string CollectionName = "knowledge_base";
        private const string BaseUrl = "http://localhost:6333";

        public QdrantService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(BaseUrl),
                Timeout = TimeSpan.FromSeconds(60)
            };

            _serializer = new JavaScriptSerializer
            {
                MaxJsonLength = int.MaxValue
            };
        }

        // =========================================
        // 1. ENSURE COLLECTION
        // =========================================

        public async Task EnsureCollectionAsync(int vectorSize)
        {
            if (vectorSize <= 0)
                throw new ArgumentException("Vector size is invalid.");

            HttpResponseMessage response = await _httpClient.GetAsync(
                "/collections/" + CollectionName);

            if (response.IsSuccessStatusCode)
            {
                string json = await response.Content.ReadAsStringAsync();

                var data = _serializer.DeserializeObject(json)
                    as Dictionary<string, object>;

                var result = GetDictionary(data, "result");
                var config = GetDictionary(result, "config");
                var parameters = GetDictionary(config, "params");
                var vectors = GetDictionary(parameters, "vectors");

                if (vectors == null || !vectors.ContainsKey("size"))
                {
                    throw new Exception(
                        "ساختار Vector Collection قابل شناسایی نیست.");
                }

                int existingSize = Convert.ToInt32(vectors["size"]);

                if (existingSize != vectorSize)
                {
                    throw new Exception(
                        "Vector dimension mismatch. " +
                        "Collection: " + existingSize +
                        ", Embedding: " + vectorSize);
                }

                return;
            }

            if (response.StatusCode != HttpStatusCode.NotFound)
            {
                string error = await response.Content.ReadAsStringAsync();

                throw new Exception(
                    "خطا در بررسی Collection: " + error);
            }

            var body = new
            {
                vectors = new
                {
                    size = vectorSize,
                    distance = "Cosine"
                }
            };

            await SendJsonAsync(
                HttpMethod.Put,
                "/collections/" + CollectionName,
                body);
        }

        // =========================================
        // 2. UPSERT CHUNKS
        // =========================================

        public async Task UpsertChunksAsync(
            List<KnowledgeChunk> chunks)
        {
            if (chunks == null || chunks.Count == 0)
                return;

            var points = new List<object>();

            foreach (var chunk in chunks)
            {
                if (chunk == null ||
                    string.IsNullOrWhiteSpace(chunk.Id) ||
                    chunk.Embedding == null ||
                    chunk.Embedding.Length == 0)
                {
                    throw new Exception("اطلاعات Chunk نامعتبر است.");
                }

                if (chunk.Embedding.Length != chunks[0].Embedding.Length)
                {
                    throw new Exception(
                        "ابعاد Embedding در Chunkها یکسان نیست.");
                }

                points.Add(new
                {
                    id = chunk.Id,
                    vector = chunk.Embedding,

                    payload = new
                    {
                        file_name = chunk.FileName,
                        batch_id = chunk.BatchId,
                        chunk_index = chunk.ChunkIndex,
                        content = chunk.Content,
                        date = chunk.Date.ToString("o", CultureInfo.InvariantCulture)
                    }
                });
            }

            await SendJsonAsync(
                HttpMethod.Put,
                "/collections/" + CollectionName +
                "/points?wait=true",
                new { points = points });
        }

        // =========================================
        // 3. SEMANTIC SEARCH
        // =========================================

        public async Task<List<KnowledgeChunk>> SearchAsync(
            float[] vector,
            int limit = 8)
        {
            if (vector == null || vector.Length == 0)
                throw new ArgumentException("Search vector is empty.");

            if (limit <= 0)
                throw new ArgumentException("Limit must be positive.");

            var body = new
            {
                vector = vector,
                limit = limit,
                with_payload = true,
                with_vector = false
            };

            string json = await SendJsonAsync(
                HttpMethod.Post,
                "/collections/" + CollectionName + "/points/search",
                body);

            var root = _serializer.DeserializeObject(json)
                as Dictionary<string, object>;

            var result = GetArray(root, "result");

            var chunks = new List<KnowledgeChunk>();

            foreach (var item in result)
            {
                var point = item as Dictionary<string, object>;

                if (point == null)
                    continue;

                var payload = GetDictionary(point, "payload");

                if (payload == null)
                    continue;

                chunks.Add(new KnowledgeChunk
                {
                    Id = GetString(point, "id"),
                    FileName = GetString(payload, "file_name"),
                    BatchId = GetString(payload, "batch_id"),
                    ChunkIndex = GetInt(payload, "chunk_index"),
                    Content = GetString(payload, "content"),
                    Date = GetDate(payload, "date"),
                    SimilarityScore = GetFloat(point, "score")
                });
            }

            return chunks;
        }

        // =========================================
        // 3.1 HYBRID SEARCH (Semantic + BM25 via RRF)
        // =========================================

        public async Task<List<KnowledgeChunk>> ScrollAllAsync(int pageSize = 256)
        {
            var all = new List<KnowledgeChunk>();
            object offset = null;
            while (true)
            {
                var body = new Dictionary<string, object>
                {
                    { "limit", pageSize },
                    { "with_payload", true },
                    { "with_vector", false }
                };
                if (offset != null) body["offset"] = offset;

                string json = await SendJsonAsync(HttpMethod.Post,
                    "/collections/" + CollectionName + "/points/scroll", body);
                var root = _serializer.DeserializeObject(json) as Dictionary<string, object>;
                var result = GetDictionary(root, "result");
                var points = GetArray(result, "points");
                foreach (var item in points)
                {
                    var point = item as Dictionary<string, object>;
                    var payload = GetDictionary(point, "payload");
                    if (payload == null) continue;
                    all.Add(new KnowledgeChunk
                    {
                        Id = GetString(point, "id"),
                        FileName = GetString(payload, "file_name"),
                        BatchId = GetString(payload, "batch_id"),
                        ChunkIndex = GetInt(payload, "chunk_index"),
                        Content = GetString(payload, "content"),
                        Date = GetDate(payload, "date")
                    });
                }
                offset = result != null && result.ContainsKey("next_page_offset")
                    ? result["next_page_offset"] : null;
                if (offset == null) break;
            }
            return all;
        }

        /// <summary>
        /// Hybrid retrieval that returns only chunks which are really relevant.
        ///  - Dense: cosine must be >= MinSemanticScore AND within SemanticMargin of the best hit.
        ///  - Keyword: BM25 with stop words, IDF-weighted coverage and a relative-score cut.
        ///  - Fusion: weighted RRF is used only to ORDER the chunks that already passed.
        /// An empty list means "nothing relevant in the documents".
        /// </summary>
        public async Task<List<KnowledgeChunk>> HybridSearchAsync(
            string query,
            float[] vector,
            int limit = 8,
            RetrievalOptions options = null,
            Action<string> log = null,
            IList<float[]> extraVectors = null)
        {
            if (options == null) options = RetrievalOptions.FromConfig();

            // 1) Dense candidates from the question vector and, optionally, extra vectors
            //    (e.g. the translated question). A chunk keeps its BEST cosine score, so a
            //    document in the other language is judged against the matching-language query.
            var queryVectors = new List<float[]>();
            queryVectors.Add(vector);

            if (extraVectors != null)
            {
                foreach (float[] extra in extraVectors)
                {
                    if (extra != null && extra.Length > 0) queryVectors.Add(extra);
                }
            }

            var denseById = new Dictionary<string, KnowledgeChunk>();

            for (int q = 0; q < queryVectors.Count; q++)
            {
                List<KnowledgeChunk> hits = await SearchAsync(queryVectors[q], options.CandidateCount);

                if (log != null)
                {
                    log("[DENSE] query #" + q + (q == 0 ? " (original)" : " (translated)") +
                        ": " + hits.Count + " candidate(s) from Qdrant");
                }

                foreach (KnowledgeChunk hit in hits)
                {
                    if (hit == null) continue;

                    KnowledgeChunk existing;

                    if (!denseById.TryGetValue(hit.Id, out existing) ||
                        hit.SimilarityScore > existing.SimilarityScore)
                    {
                        denseById[hit.Id] = hit;
                    }
                }
            }

            List<KnowledgeChunk> dense = denseById.Values.ToList();
            List<KnowledgeChunk> semantic = SelectRelevantSemantic(dense, options, log);

            // 2) Keyword candidates with their own gate
            List<KnowledgeChunk> allChunks = await ScrollAllAsync();
            List<Bm25Hit> keywordHits = Bm25Ranker.RankDetailed(query, allChunks, options, log);
            List<KnowledgeChunk> keyword = keywordHits.Select(h => h.Chunk).ToList();

            // 3) Weighted RRF (ordering only)
            const int rrfK = 60;
            var scores = new Dictionary<string, double>();
            var lookup = new Dictionary<string, KnowledgeChunk>();

            for (int i = 0; i < semantic.Count; i++)
            {
                KnowledgeChunk c = semantic[i];
                lookup[c.Id] = c;
                double s; scores.TryGetValue(c.Id, out s);
                scores[c.Id] = s + options.SemanticWeight / (rrfK + i + 1);
            }

            for (int i = 0; i < keyword.Count; i++)
            {
                KnowledgeChunk c = keyword[i];
                if (!lookup.ContainsKey(c.Id)) lookup[c.Id] = c;
                double s; scores.TryGetValue(c.Id, out s);
                scores[c.Id] = s + options.KeywordWeight / (rrfK + i + 1);
            }

            List<KnowledgeChunk> rankedChunks = scores
                .OrderByDescending(x => x.Value)
                .Select(x => lookup[x.Key])
                .ToList();

            int candidateChars = rankedChunks.Sum(c => (c.Content ?? string.Empty).Length);
            int candidateCount = rankedChunks.Count;

            // 3b) Rerank by evidence, drop near-duplicates, and choose by relevance up to a ceiling
            //     (the number of chunks is not a fixed top-K; "limit" is only the lower bound of the ceiling).
            RetrievalRefiner.TermStats termStats = RetrievalRefiner.BuildTermStats(query, allChunks, options);

            var cosineById = new Dictionary<string, double>();

            foreach (KnowledgeChunk c in dense)
                if (c != null && c.Id != null) cosineById[c.Id] = c.SimilarityScore;

            var keywordById = new Dictionary<string, Bm25Hit>();

            foreach (Bm25Hit h in keywordHits)
                if (h.Chunk != null && h.Chunk.Id != null) keywordById[h.Chunk.Id] = h;

            int ceiling = Math.Max(limit, options.MaxChunks);
            Dictionary<string, double> rerankScores;

            rankedChunks = RetrievalRefiner.Rerank(
                rankedChunks, cosineById, keywordById, termStats, options, ceiling, log, out rerankScores);

            limit = ceiling;

            // The best chunk of every file comes first, so one long file cannot crowd the
            // others out of the limit; the rest of the places go by rank.
            var picked = new List<KnowledgeChunk>();

            foreach (KnowledgeChunk c in rankedChunks)
            {
                if (picked.Count >= limit) break;

                if (!picked.Any(p => (p.FileName ?? string.Empty) == (c.FileName ?? string.Empty)))
                    picked.Add(c);
            }

            foreach (KnowledgeChunk c in rankedChunks)
            {
                if (picked.Count >= limit) break;

                if (!picked.Contains(c)) picked.Add(c);
            }

            List<KnowledgeChunk> final = rankedChunks.Where(c => picked.Contains(c)).ToList();

            // 4) Neighbour chunks (same file, index +-N): an explanation is often cut between
            //    two chunks. allChunks is already loaded for BM25, so this costs no extra call.
            if (options.NeighborChunks > 0 && final.Count > 0)
            {
                int hardCap = Math.Max(options.MaxContextChunks, final.Count);

                var withNeighbors = new List<KnowledgeChunk>();
                var seen = new HashSet<string>();

                foreach (KnowledgeChunk c in final)
                {
                    if (seen.Add(c.Id)) withNeighbors.Add(c);
                }

                int added = 0;

                // Neighbours only for the strongest hits (NeighborMaxHits, 0 = all): the weaker ones are
                // less likely to need their surroundings, and each neighbour costs tokens.
                IEnumerable<KnowledgeChunk> neighborSources = final;

                if (options.NeighborMaxHits > 0)
                {
                    neighborSources = final
                        .OrderByDescending(c => rerankScores.ContainsKey(c.Id) ? rerankScores[c.Id] : 0)
                        .Take(options.NeighborMaxHits)
                        .ToList();
                }

                foreach (KnowledgeChunk c in neighborSources)
                {
                    for (int delta = -options.NeighborChunks; delta <= options.NeighborChunks; delta++)
                    {
                        if (delta == 0 || withNeighbors.Count >= hardCap) continue;

                        KnowledgeChunk neighbor = allChunks.FirstOrDefault(x =>
                            x != null &&
                            x.FileName == c.FileName &&
                            x.BatchId == c.BatchId &&
                            x.ChunkIndex == c.ChunkIndex + delta &&
                            !string.IsNullOrWhiteSpace(x.Content));

                        if (neighbor != null && seen.Add(neighbor.Id))
                        {
                            withNeighbors.Add(neighbor);
                            added++;
                        }
                    }
                }

                if (log != null && added > 0)
                    log("[HYBRID] +" + added + " neighbour chunk(s)");

                // Chunks of one file stay together and in reading order.
                final = withNeighbors
                    .GroupBy(x => x.FileName ?? string.Empty)
                    .OrderBy(g => withNeighbors.IndexOf(g.First()))
                    .SelectMany(g => g.OrderBy(x => x.ChunkIndex))
                    .ToList();
            }

            if (final.Count > 0)
            {
                var mainIds = new HashSet<string>(picked.Select(c => c.Id));

                // 5) Completeness: a meaningful question word that no chosen chunk contains.
                List<KnowledgeChunk> expanded =
                    RetrievalRefiner.ExpandMissingTerms(final, allChunks, termStats, options, log);

                foreach (KnowledgeChunk c in expanded)
                {
                    mainIds.Add(c.Id);
                    final.Add(c);
                }

                if (expanded.Count > 0)
                {
                    final = final
                        .GroupBy(x => x.FileName ?? string.Empty)
                        .OrderBy(g => final.IndexOf(g.First()))
                        .SelectMany(g => g.OrderBy(x => x.ChunkIndex))
                        .ToList();
                }

                int charsBeforeTrim = final.Sum(c => (c.Content ?? string.Empty).Length);

                // 6) Trim the chosen (not neighbour) chunks: long runs of sentences with no question word go.
                //    Only chunks that the KEYWORD ranking also accepted are trimmed: for them the question's own
                //    words are really in the text, so "no question word" does mean "not about the question". A chunk
                //    found only by meaning (different words, same idea) is never cut.
                //    Chunks are copied, so the stored chunk is never changed.
                for (int i = 0; i < final.Count; i++)
                {
                    if (!mainIds.Contains(final[i].Id) || !keywordById.ContainsKey(final[i].Id)) continue;

                    string trimmed = RetrievalRefiner.TrimToRelevant(final[i].Content, termStats, options);

                    if (!ReferenceEquals(trimmed, final[i].Content) && trimmed != final[i].Content)
                    {
                        if (log != null)
                            log("[REFINE] trim " + final[i].FileName + "#" + final[i].ChunkIndex + ": " +
                                final[i].Content.Length + " -> " + trimmed.Length + " chars");

                        final[i] = RetrievalRefiner.CopyWithContent(final[i], trimmed);
                    }
                }

                // 7) Text repeated between two adjacent chunks is cut once.
                final = RetrievalRefiner.MergeOverlap(final, options, log);

                int finalChars = final.Sum(c => (c.Content ?? string.Empty).Length);

                if (log != null)
                {
                    log("[CONTEXT] candidates " + candidateCount + " chunk(s) / " + candidateChars + " chars" +
                        " -> final " + final.Count + " chunk(s) / " + finalChars + " chars" +
                        " (~" + RetrievalRefiner.EstimateTokens(finalChars) + " tokens; before trim/overlap " +
                        charsBeforeTrim + " chars)");

                    foreach (KnowledgeChunk c in final)
                    {
                        double rr;
                        rerankScores.TryGetValue(c.Id, out rr);

                        log("[CONTEXT]   " + c.FileName + "#" + c.ChunkIndex + " rerank=" +
                            rr.ToString("0.00", CultureInfo.InvariantCulture) + " chars=" + (c.Content ?? string.Empty).Length);
                    }
                }
            }

            if (log != null)
            {
                log("[HYBRID] final " + final.Count + " chunk(s)" +
                    (final.Count == 0 ? " -> nothing relevant" : ""));
            }

            return final;
        }

        private static List<KnowledgeChunk> SelectRelevantSemantic(
            List<KnowledgeChunk> dense,
            RetrievalOptions options,
            Action<string> log)
        {
            var selected = new List<KnowledgeChunk>();

            if (dense == null || dense.Count == 0) return selected;

            List<KnowledgeChunk> ordered = dense
                .Where(c => c != null)
                .OrderByDescending(c => c.SimilarityScore)
                .ToList();

            if (ordered.Count == 0) return selected;

            double best = ordered[0].SimilarityScore;
            double cut = Math.Max(options.MinSemanticScore, best - options.SemanticMargin);

            if (log != null)
            {
                log("[DENSE] best=" + best.ToString("0.000", CultureInfo.InvariantCulture) +
                    " min=" + options.MinSemanticScore.ToString("0.00", CultureInfo.InvariantCulture) +
                    " margin=" + options.SemanticMargin.ToString("0.00", CultureInfo.InvariantCulture) +
                    " -> cut=" + cut.ToString("0.000", CultureInfo.InvariantCulture));
            }

            int shown = 0;

            // Best chunk of each file, used by the per-file rule below.
            var bestOfFile = new HashSet<string>();
            double fileCut = Math.Max(options.MinSemanticScore, best - options.PerFileMargin);

            foreach (KnowledgeChunk c in ordered)
            {
                bool keep = c.SimilarityScore >= cut;
                string fileKey = c.FileName ?? string.Empty;

                // The first chunk seen for a file is its best one (list is sorted).
                bool isFileBest = bestOfFile.Add(fileKey);

                if (!keep && isFileBest && options.PerFileMargin > 0 && c.SimilarityScore >= fileCut)
                {
                    keep = true;

                    if (log != null)
                        log("[DENSE] per-file rule keeps " + c.FileName + "#" + c.ChunkIndex);
                }

                if (keep) selected.Add(c);

                if (log != null && shown < 10)
                {
                    log("[DENSE] " + (keep ? "keep " : "drop ") + c.FileName + "#" + c.ChunkIndex +
                        " cos=" + c.SimilarityScore.ToString("0.000", CultureInfo.InvariantCulture));
                    shown++;
                }
            }

            return selected;
        }

        // =========================================
        // 4. DELETE BY BATCH ID
        // =========================================

        public async Task DeleteByBatchIdAsync(string batchId)
        {
            if (string.IsNullOrWhiteSpace(batchId))
                throw new ArgumentException("BatchId is required.");

            var body = new
            {
                filter = new
                {
                    must = new[]
                    {
                        new
                        {
                            key = "batch_id",
                            match = new
                            {
                                value = batchId
                            }
                        }
                    }
                }
            };

            await SendJsonAsync(
                HttpMethod.Post,
                "/collections/" + CollectionName +
                "/points/delete?wait=true",
                body);
        }

        // =========================================
        // 5. Update BY BATCH ID
        // =========================================

        public async Task ReplaceBatchAsync(string batchId, List<KnowledgeChunk> chunks)
        {
            if (string.IsNullOrWhiteSpace(batchId))
                throw new ArgumentException("BatchId is required.");

            if (chunks == null)
                throw new ArgumentNullException(nameof(chunks));

            if (chunks.Count == 0)
            {
                await DeleteByBatchIdAsync(batchId);
                return;
            }

            int vectorSize = chunks[0].Embedding?.Length ?? 0;

            if (vectorSize == 0)
                throw new Exception("Embedding is invalid.");

            foreach (KnowledgeChunk chunk in chunks)
            {
                if (chunk == null)
                    throw new Exception("Chunk is null.");

                if (string.IsNullOrWhiteSpace(chunk.Id))
                    throw new Exception("Chunk ID is invalid.");

                if (chunk.Embedding == null ||
                    chunk.Embedding.Length != vectorSize)
                {
                    throw new Exception(
                        "Embedding dimension mismatch.");
                }

                if (chunk.BatchId != batchId)
                    throw new Exception("BatchId mismatch.");
            }

            // ابتدا اطلاعات جدید ثبت می‌شوند.
            // در صورت شکست، اطلاعات قبلی هنوز باقی هستند.
            await UpsertChunksAsync(chunks);

            // سپس Chunkهای قدیمی همان سند حذف می‌شوند.
            await DeleteStaleBatchChunksAsync(
                batchId,
                chunks);
        }

        /// <summary>Number of points stored for one file (batch).</summary>
        public async Task<int> CountByBatchAsync(string batchId)
        {
            var body = new
            {
                exact = true,
                filter = new
                {
                    must = new[]
                    {
                        new { key = "batch_id", match = new { value = batchId } }
                    }
                }
            };

            string text = await SendJsonAsync(
                HttpMethod.Post,
                "/collections/" + CollectionName + "/points/count",
                body);

            var root = _serializer.DeserializeObject(text) as Dictionary<string, object>;
            var result = root != null && root.ContainsKey("result") ? root["result"] as Dictionary<string, object> : null;

            if (result == null || !result.ContainsKey("count")) return -1;

            return Convert.ToInt32(result["count"], CultureInfo.InvariantCulture);
        }

        /// <summary>Changes the chunk_index payload of existing points (their text and vector stay).</summary>
        public async Task SetChunkIndexAsync(List<string> pointIds, int chunkIndex)
        {
            if (pointIds == null || pointIds.Count == 0) return;

            await SendJsonAsync(
                HttpMethod.Post,
                "/collections/" + CollectionName + "/points/payload?wait=true",
                new { payload = new { chunk_index = chunkIndex }, points = pointIds });
        }

        /// <summary>Deletes every point of the file except the ones in keepIds (leftovers and orphans).</summary>
        public async Task DeleteBatchExceptAsync(string batchId, List<string> keepIds)
        {
            var keep = new List<KnowledgeChunk>();

            foreach (string id in keepIds)
                keep.Add(new KnowledgeChunk { Id = id });

            await DeleteStaleBatchChunksAsync(batchId, keep);
        }

        private async Task DeleteStaleBatchChunksAsync(string batchId, List<KnowledgeChunk> newChunks)
        {
            var ids = new List<string>();

            foreach (KnowledgeChunk chunk in newChunks)
            {
                ids.Add(chunk.Id);
            }

            var body = new
            {
                filter = new
                {
                    must = new[]
                    {
                new
                {
                    key = "batch_id",
                    match = new
                    {
                        value = batchId
                    }
                }
            },
                    must_not = new[]
                    {
                new
                {
                    has_id = ids
                }
            }
                }
            };

            await SendJsonAsync(
                HttpMethod.Post,
                "/collections/" + CollectionName +
                "/points/delete?wait=true",
                body);
        }

        // =========================================
        // 6. COMMON HTTP METHOD
        // =========================================

        private async Task<string> SendJsonAsync(
            HttpMethod method,
            string url,
            object body)
        {
            string json = _serializer.Serialize(body);

            using (var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json"))
            using (var request = new HttpRequestMessage(method, url))
            {
                request.Content = content;

                HttpResponseMessage response =
                    await _httpClient.SendAsync(request);

                string responseText =
                    await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        "Qdrant Error: " +
                        response.StatusCode + " - " +
                        responseText);
                }

                return responseText;
            }
        }

        // =========================================
        // 7. JSON HELPERS
        // =========================================

        private Dictionary<string, object> GetDictionary(
            Dictionary<string, object> data,
            string key)
        {
            if (data == null || !data.ContainsKey(key))
                return null;

            return data[key] as Dictionary<string, object>;
        }

        private object[] GetArray(
            Dictionary<string, object> data,
            string key)
        {
            if (data == null || !data.ContainsKey(key))
                return new object[0];

            return data[key] as object[] ?? new object[0];
        }

        private string GetString(
            Dictionary<string, object> data,
            string key)
        {
            if (data == null || !data.ContainsKey(key) ||
                data[key] == null)
                return string.Empty;

            return Convert.ToString(
                data[key], CultureInfo.InvariantCulture);
        }

        private int GetInt(
            Dictionary<string, object> data,
            string key)
        {
            if (data == null || !data.ContainsKey(key) ||
                data[key] == null)
                return 0;

            return Convert.ToInt32(
                data[key], CultureInfo.InvariantCulture);
        }

        private DateTime GetDate(
            Dictionary<string, object> data,
            string key)
        {
            DateTime date;

            if (data != null &&
                data.ContainsKey(key) &&
                DateTime.TryParse(
                    GetString(data, key),
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.RoundtripKind,
                    out date))
            {
                return date;
            }

            return DateTime.MinValue;
        }

        private float GetFloat(Dictionary<string, object> data, string key)
        {
            if (data == null ||
                !data.ContainsKey(key) ||
                data[key] == null)
            {
                return 0f;
            }

            return Convert.ToSingle(
                data[key],
                CultureInfo.InvariantCulture);
        }

        // =========================================
        // 8. DISPOSE
        // =========================================

        public void Dispose()
        {
            _httpClient.Dispose();
        }
    }
}
