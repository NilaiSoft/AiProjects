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


        public async Task<int> IndexFileAsync(
            string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(
                    "فایل پیدا نشد.",
                    filePath);
            }


            string text =
                File.ReadAllText(filePath);


            List<string> chunks =
                _chunker.Split(text);


            List<KnowledgeChunk> result =
                new List<KnowledgeChunk>();


            for (int i = 0;
                 i < chunks.Count;
                 i++)
            {
                string content =
                    chunks[i];


                float[] embedding =
                    await _embedding
                        .CreateEmbeddingAsync(
                            content);


                KnowledgeChunk chunk =
                    new KnowledgeChunk
                    {
                        Id = Guid.NewGuid()
                            .ToString(),

                        FileName =
                            Path.GetFileName(filePath),

                        ChunkIndex = i,

                        Content = content,

                        Embedding = embedding,

                        Date = DateTime.Now
                    };


                result.Add(chunk);
            }


            _store.AddRange(result);


            return result.Count;
        }
    }
}