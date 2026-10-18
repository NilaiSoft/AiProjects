using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

namespace AiProjects
{
    public class LocalVectorStore
    {
        private readonly string _filePath;

        private readonly JavaScriptSerializer _serializer;

        public LocalVectorStore(string filePath)
        {
            _filePath = filePath;

            _serializer =
                new JavaScriptSerializer();

            _serializer.MaxJsonLength =
                int.MaxValue;
        }


        public List<KnowledgeChunk> Load()
        {
            if (!File.Exists(_filePath))
            {
                return new List<KnowledgeChunk>();
            }

            string json =
                File.ReadAllText(
                    _filePath,
                    Encoding.UTF8);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<KnowledgeChunk>();
            }

            return _serializer.Deserialize<
                List<KnowledgeChunk>>(json)
                   ?? new List<KnowledgeChunk>();
        }


        public void Save(
            List<KnowledgeChunk> chunks)
        {
            string directory =
                Path.GetDirectoryName(_filePath);

            if (!string.IsNullOrEmpty(directory) &&
                !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }


            string json =
                _serializer.Serialize(chunks);


            File.WriteAllText(
                _filePath,
                json,
                Encoding.UTF8);
        }


        public void Add(
            KnowledgeChunk chunk)
        {
            List<KnowledgeChunk> chunks =
                Load();

            chunks.Add(chunk);

            Save(chunks);
        }


        public void AddRange(
            List<KnowledgeChunk> newChunks)
        {
            List<KnowledgeChunk> chunks =
                Load();

            chunks.AddRange(newChunks);

            Save(chunks);
        }


        public void Clear()
        {
            if (File.Exists(_filePath))
            {
                File.Delete(_filePath);
            }
        }

        public void ReplaceFile(
    string sourcePath,
    List<KnowledgeChunk> newChunks)
        {
            if (string.IsNullOrWhiteSpace(sourcePath))
                throw new ArgumentException(
                    "مسیر فایل معتبر نیست.",
                    nameof(sourcePath));

            if (newChunks == null)
                throw new ArgumentNullException(
                    nameof(newChunks));

            string fullPath =
                Path.GetFullPath(sourcePath);

            List<KnowledgeChunk> chunks = Load();

            // حذف چانک‌های قبلی همین فایل
            chunks.RemoveAll(x =>
                x != null &&
                !string.IsNullOrWhiteSpace(x.SourcePath) &&
                string.Equals(
                    x.SourcePath,
                    fullPath,
                    StringComparison.OrdinalIgnoreCase));

            // افزودن چانک‌های جدید
            foreach (KnowledgeChunk chunk in newChunks)
            {
                if (chunk == null)
                    continue;

                chunk.SourcePath = fullPath;
                chunks.Add(chunk);
            }

            Save(chunks);
        }
    }
}