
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
        private readonly LocalVectorStore _store;

        public KnowledgeIndexer(
            TextChunker chunker,
            OllamaEmbedding embedding,
            LocalVectorStore store)
        {
            _chunker = chunker;
            _embedding = embedding;
            _store = store;
        }

        // =========================================
        // INDEX FILE (TXT / DOCX)
        // =========================================

        public async Task<int> IndexFileAsync(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "فایل پیدا نشد.",
                    filePath);
            }

            // استخراج متن از فایل اصلی
            string text = DocumentTextReader.ReadText(filePath);

            return await IndexTextAsync(text, filePath);
        }

        // =========================================
        // INDEX TEXT
        // =========================================

        public async Task<int> IndexTextAsync(
            string text,
            string sourceFilePath)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return 0;
            }

            // تقسیم متن به Chunk
            List<string> chunks = _chunker.Split(text);

            List<KnowledgeChunk> result =
                new List<KnowledgeChunk>();

            for (int i = 0; i < chunks.Count; i++)
            {
                string content = chunks[i];

                if (string.IsNullOrWhiteSpace(content))
                {
                    continue;
                }

                // ساخت Embedding توسط Ollama
                float[] embedding = await _embedding
                    .CreateEmbeddingAsync(content);

                if (embedding == null || embedding.Length == 0)
                {
                    throw new Exception(
                        "Embedding برای Chunk شماره " +
                        i + " ساخته نشد.");
                }

                // ساخت KnowledgeChunk
                KnowledgeChunk chunk = new KnowledgeChunk
                {
                    Id = Guid.NewGuid().ToString(),

                    // نام واقعی فایل Word یا TXT
                    FileName = Path.GetFileName(sourceFilePath),

                    ChunkIndex = i,

                    Content = content,

                    Embedding = embedding,

                    Date = DateTime.Now
                };

                result.Add(chunk);
            }

            // ذخیره بردارها
            if (result.Count > 0)
            {
                _store.AddRange(result);
            }

            return result.Count;
        }
    }
}
