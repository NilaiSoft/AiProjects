using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AiProjects
{
    public class KnowledgeIndexer
    {
        private readonly TextChunker _chunker;
        private readonly OllamaEmbedding _embedding;
        private readonly QdrantService _qdrant;

        /// <summary>Files skipped (unchanged) since the last <see cref="ResetStats"/>.</summary>
        public int SkippedFiles { get; private set; }

        /// <summary>Files indexed since the last <see cref="ResetStats"/>.</summary>
        public int IndexedFiles { get; private set; }

        /// <summary>Chunks embedded again since the last <see cref="ResetStats"/>.</summary>
        public int EmbeddedChunks { get; private set; }

        /// <summary>Chunks reused without embedding since the last <see cref="ResetStats"/>.</summary>
        public int ReusedChunks { get; private set; }

        public KnowledgeIndexer(
            TextChunker chunker,
            OllamaEmbedding embedding,
            QdrantService qdrant)
        {
            _chunker = chunker;
            _embedding = embedding;
            _qdrant = qdrant;
        }

        public void ResetStats()
        {
            SkippedFiles = 0;
            IndexedFiles = 0;
            EmbeddedChunks = 0;
            ReusedChunks = 0;
        }

        private static string MakeBatchId(string sourceFilePath)
        {
            return Path.GetFullPath(sourceFilePath)
                .Trim()
                .ToUpperInvariant();
        }

        private static int ReadParallelism()
        {
            int value;
            string raw = ConfigurationManager.AppSettings["Retrieval.IndexParallelism"];

            if (!int.TryParse(raw, out value)) value = 4;

            return Math.Max(1, Math.Min(value, 16));
        }

        /// <summary>
        /// Indexes one file. An unchanged file (same content, chunker settings and embedding model, and
        /// its points still in Qdrant) is skipped. <paramref name="force"/> indexes it anyway.
        /// </summary>
        public async Task<int> IndexFileAsync(string filePath, bool force = false)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "فایل پیدا نشد.", filePath);
            }

            string batchId = MakeBatchId(filePath);
            string fileHash = IndexStateStore.HashFile(filePath);

            if (!force)
            {
                IndexedFileState state = IndexStateStore.GetFile(batchId);

                if (state != null &&
                    state.FileHash == fileHash &&
                    state.ChunkerVersion == _chunker.Signature &&
                    state.EmbedModel == OllamaEmbedding.ModelName)
                {
                    // The stored points may have been deleted by hand (Qdrant browser): verify.
                    int inQdrant = await _qdrant.CountByBatchAsync(batchId);

                    if (inQdrant == state.ChunkCount)
                    {
                        SkippedFiles++;
                        return state.ChunkCount;
                    }
                }
            }

            string text = DocumentTextReader.ReadText(filePath);

            int count = await IndexTextCoreAsync(text, filePath, fileHash, force);

            IndexedFiles++;

            return count;
        }

        public async Task<int> IndexTextAsync(
            string text,
            string sourceFilePath)
        {
            return await IndexTextCoreAsync(text, sourceFilePath, null, true);
        }

        private async Task<int> IndexTextCoreAsync(
            string text,
            string sourceFilePath,
            string fileHash,
            bool force)
        {
            if (string.IsNullOrWhiteSpace(sourceFilePath))
                throw new ArgumentException(
                    "مسیر فایل معتبر نیست.");

            string batchId = MakeBatchId(sourceFilePath);

            List<string> chunks = _chunker.Split(text);

            var fileState = new IndexedFileState
            {
                BatchId = batchId,
                FilePath = sourceFilePath,
                FileHash = fileHash ?? string.Empty,
                ChunkerVersion = _chunker.Signature,
                EmbedModel = OllamaEmbedding.ModelName
            };

            // حتی اگر فایل خالی باشد، نسخه قبلی آن حذف می‌شود.
            if (chunks.Count == 0)
            {
                await _qdrant.ReplaceBatchAsync(batchId, new List<KnowledgeChunk>());

                fileState.ChunkCount = 0;
                if (fileHash != null) IndexStateStore.Save(fileState, new List<IndexedChunkState>());

                return 0;
            }

            // Reuse of unchanged chunks only when the old vectors are still valid.
            bool changedOnly = !force && LlmSettings.ReadGeneralFlag("IndexChangedChunksOnly", false);
            var pool = new Dictionary<string, Queue<IndexedChunkState>>();

            if (changedOnly)
            {
                IndexedFileState old = IndexStateStore.GetFile(batchId);

                if (old != null &&
                    old.ChunkerVersion == _chunker.Signature &&
                    old.EmbedModel == OllamaEmbedding.ModelName)
                {
                    foreach (IndexedChunkState c in IndexStateStore.GetChunks(batchId))
                    {
                        Queue<IndexedChunkState> q;
                        if (!pool.TryGetValue(c.ContentHash, out q))
                            pool[c.ContentHash] = q = new Queue<IndexedChunkState>();
                        q.Enqueue(c);
                    }
                }
            }

            var newState = new List<IndexedChunkState>();
            var toEmbed = new List<int>();                       // positions in `chunks`
            var reusedByIndex = new Dictionary<int, List<string>>(); // new chunk index -> point ids to renumber
            var keepIds = new List<string>();
            var embedded = new Dictionary<int, KnowledgeChunk>();

            for (int i = 0; i < chunks.Count; i++)
            {
                string content = chunks[i];

                if (string.IsNullOrWhiteSpace(content))
                    continue;

                string hash = IndexStateStore.HashText(content);
                Queue<IndexedChunkState> q;

                if (pool.TryGetValue(hash, out q) && q.Count > 0)
                {
                    IndexedChunkState old = q.Dequeue();

                    keepIds.Add(old.PointId);
                    newState.Add(new IndexedChunkState { ChunkIndex = i, ContentHash = hash, PointId = old.PointId });

                    if (old.ChunkIndex != i)
                    {
                        List<string> ids;
                        if (!reusedByIndex.TryGetValue(i, out ids))
                            reusedByIndex[i] = ids = new List<string>();
                        ids.Add(old.PointId);
                    }

                    ReusedChunks++;
                }
                else
                {
                    toEmbed.Add(i);
                }
            }

            // Embeddings are made a few at a time (the order does not matter, the index is kept).
            using (var gate = new SemaphoreSlim(ReadParallelism()))
            {
                var tasks = toEmbed.Select(async i =>
                {
                    await gate.WaitAsync();

                    try
                    {
                        float[] embedding = await _embedding.CreateEmbeddingAsync(chunks[i]);

                        if (embedding == null || embedding.Length == 0)
                        {
                            throw new Exception(
                                "Embedding برای Chunk شماره " + i +
                                " ساخته نشد.");
                        }

                        return new KeyValuePair<int, KnowledgeChunk>(i, new KnowledgeChunk
                        {
                            Id = Guid.NewGuid().ToString(),
                            BatchId = batchId,
                            FileName = Path.GetFileName(sourceFilePath),
                            ChunkIndex = i,
                            Content = chunks[i],
                            Embedding = embedding,
                            Date = DateTime.Now
                        });
                    }
                    finally
                    {
                        gate.Release();
                    }
                }).ToList();

                foreach (KeyValuePair<int, KnowledgeChunk> pair in await Task.WhenAll(tasks))
                    embedded[pair.Key] = pair.Value;
            }

            var created = new List<KnowledgeChunk>();

            foreach (int i in toEmbed)
            {
                KnowledgeChunk chunk = embedded[i];
                created.Add(chunk);
                keepIds.Add(chunk.Id);
                newState.Add(new IndexedChunkState
                {
                    ChunkIndex = i,
                    ContentHash = IndexStateStore.HashText(chunks[i]),
                    PointId = chunk.Id
                });
            }

            EmbeddedChunks += created.Count;

            if (created.Count > 0)
            {
                await _qdrant.EnsureCollectionAsync(created[0].Embedding.Length);
            }

            if (keepIds.Count == 0)
            {
                // Only blank chunks.
                await _qdrant.ReplaceBatchAsync(batchId, new List<KnowledgeChunk>());
            }
            else if (pool.Count == 0)
            {
                // Whole file: new points replace every old point of the file.
                await _qdrant.ReplaceBatchAsync(batchId, created);
            }
            else
            {
                // Changed chunks only: add the new points, renumber moved ones, then remove the rest.
                await _qdrant.UpsertChunksAsync(created);

                foreach (KeyValuePair<int, List<string>> moved in reusedByIndex)
                    await _qdrant.SetChunkIndexAsync(moved.Value, moved.Key);

                await _qdrant.DeleteBatchExceptAsync(batchId, keepIds);
            }

            fileState.ChunkCount = newState.Count;

            if (fileHash != null)
                IndexStateStore.Save(fileState, newState);

            return newState.Count;
        }
    }
}
