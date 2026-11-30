
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace AiProjects
{
    public class KnowledgeIndexer
    {
        private readonly TextChunker _chunker;
        private readonly OllamaEmbedding _embedding;
        private readonly QdrantService _qdrant;

        public KnowledgeIndexer(
            TextChunker chunker,
            OllamaEmbedding embedding,
            QdrantService qdrant)
        {
            _chunker = chunker;
            _embedding = embedding;
            _qdrant = qdrant;
        }

        public async Task<int> IndexFileAsync(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "فایل پیدا نشد.", filePath);
            }

            string text = DocumentTextReader.ReadText(filePath);

            return await IndexTextAsync(text, filePath);
        }

        public async Task<int> IndexTextAsync(
            string text,
            string sourceFilePath)
        {
            if (string.IsNullOrWhiteSpace(sourceFilePath))
                throw new ArgumentException(
                    "مسیر فایل معتبر نیست.");

            string batchId = Path.GetFullPath(sourceFilePath)
                .Trim()
                .ToUpperInvariant();

            List<string> chunks = _chunker.Split(text);

            List<KnowledgeChunk> result =
                new List<KnowledgeChunk>();

            // حتی اگر فایل خالی باشد، نسخه قبلی آن حذف می‌شود.
            if (chunks.Count == 0)
            {
                await _qdrant.ReplaceBatchAsync(
                    batchId,
                    result);

                return 0;
            }

            for (int i = 0; i < chunks.Count; i++)
            {
                string content = chunks[i];

                if (string.IsNullOrWhiteSpace(content))
                    continue;

                float[] embedding =
                    await _embedding.CreateEmbeddingAsync(content);

                if (embedding == null || embedding.Length == 0)
                {
                    throw new Exception(
                        "Embedding برای Chunk شماره " + i +
                        " ساخته نشد.");
                }

                result.Add(new KnowledgeChunk
                {
                    Id = Guid.NewGuid().ToString(),

                    BatchId = batchId,

                    FileName = Path.GetFileName(sourceFilePath),

                    ChunkIndex = i,

                    Content = content,

                    Embedding = embedding,

                    Date = DateTime.Now
                });
            }

            if (result.Count > 0)
            {
                await _qdrant.EnsureCollectionAsync(
                    result[0].Embedding.Length);
            }

            await _qdrant.ReplaceBatchAsync(
                batchId,
                result);

            return result.Count;
        }
    }
}
