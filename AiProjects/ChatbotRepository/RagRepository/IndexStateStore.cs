using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace AiProjects
{
    /// <summary>What was indexed for one file (so unchanged files are not indexed again).</summary>
    public class IndexedFileState
    {
        public string BatchId { get; set; }
        public string FilePath { get; set; }
        public string FileHash { get; set; }
        public string ChunkerVersion { get; set; }
        public string EmbedModel { get; set; }
        public int ChunkCount { get; set; }
    }

    /// <summary>One stored chunk of a file: its text hash and the Qdrant point that holds it.</summary>
    public class IndexedChunkState
    {
        public int ChunkIndex { get; set; }
        public string ContentHash { get; set; }
        public string PointId { get; set; }
    }

    /// <summary>
    /// Keeps, in the project's SQLite file, which files were indexed (content hash, chunker settings,
    /// embedding model) and which Qdrant point holds each chunk.
    /// </summary>
    public static class IndexStateStore
    {
        private static SQLiteConnection Open()
        {
            string file = LlmSettings.DatabaseFile;
            string folder = Path.GetDirectoryName(file);

            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            var connection = new SQLiteConnection("Data Source=" + file + ";Version=3;");
            connection.Open();

            using (var command = new SQLiteCommand(@"
                CREATE TABLE IF NOT EXISTS IndexedFiles
                (
                    BatchId TEXT PRIMARY KEY,
                    FilePath TEXT NOT NULL DEFAULT '',
                    FileHash TEXT NOT NULL DEFAULT '',
                    ChunkerVersion TEXT NOT NULL DEFAULT '',
                    EmbedModel TEXT NOT NULL DEFAULT '',
                    ChunkCount INTEGER NOT NULL DEFAULT 0,
                    IndexedAt TEXT NOT NULL DEFAULT ''
                );
                CREATE TABLE IF NOT EXISTS IndexedChunks
                (
                    BatchId TEXT NOT NULL,
                    ChunkIndex INTEGER NOT NULL,
                    ContentHash TEXT NOT NULL,
                    PointId TEXT NOT NULL,
                    PRIMARY KEY (BatchId, ChunkIndex)
                );", connection))
            {
                command.ExecuteNonQuery();
            }

            return connection;
        }

        public static string HashFile(string path)
        {
            using (var sha = SHA256.Create())
            using (var stream = File.OpenRead(path))
            {
                return ToHex(sha.ComputeHash(stream));
            }
        }

        public static string HashText(string text)
        {
            using (var sha = SHA256.Create())
            {
                return ToHex(sha.ComputeHash(Encoding.UTF8.GetBytes(text ?? string.Empty)));
            }
        }

        private static string ToHex(byte[] bytes)
        {
            var sb = new StringBuilder(bytes.Length * 2);
            foreach (byte b in bytes) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }

        public static IndexedFileState GetFile(string batchId)
        {
            using (SQLiteConnection connection = Open())
            using (var command = new SQLiteCommand(@"
                SELECT BatchId, FilePath, FileHash, ChunkerVersion, EmbedModel, ChunkCount
                FROM IndexedFiles WHERE BatchId = @id;", connection))
            {
                command.Parameters.AddWithValue("@id", batchId);

                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read()) return null;

                    return new IndexedFileState
                    {
                        BatchId = Convert.ToString(reader["BatchId"]),
                        FilePath = Convert.ToString(reader["FilePath"]),
                        FileHash = Convert.ToString(reader["FileHash"]),
                        ChunkerVersion = Convert.ToString(reader["ChunkerVersion"]),
                        EmbedModel = Convert.ToString(reader["EmbedModel"]),
                        ChunkCount = Convert.ToInt32(reader["ChunkCount"])
                    };
                }
            }
        }

        public static List<IndexedChunkState> GetChunks(string batchId)
        {
            var list = new List<IndexedChunkState>();

            using (SQLiteConnection connection = Open())
            using (var command = new SQLiteCommand(@"
                SELECT ChunkIndex, ContentHash, PointId FROM IndexedChunks
                WHERE BatchId = @id ORDER BY ChunkIndex;", connection))
            {
                command.Parameters.AddWithValue("@id", batchId);

                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new IndexedChunkState
                        {
                            ChunkIndex = Convert.ToInt32(reader["ChunkIndex"]),
                            ContentHash = Convert.ToString(reader["ContentHash"]),
                            PointId = Convert.ToString(reader["PointId"])
                        });
                    }
                }
            }

            return list;
        }

        /// <summary>Replaces the saved state of one file in a single transaction.</summary>
        public static void Save(IndexedFileState file, List<IndexedChunkState> chunks)
        {
            using (SQLiteConnection connection = Open())
            using (SQLiteTransaction transaction = connection.BeginTransaction())
            {
                using (var del = new SQLiteCommand(
                    "DELETE FROM IndexedChunks WHERE BatchId = @id;", connection, transaction))
                {
                    del.Parameters.AddWithValue("@id", file.BatchId);
                    del.ExecuteNonQuery();
                }

                using (var up = new SQLiteCommand(@"
                    INSERT OR REPLACE INTO IndexedFiles
                    (BatchId, FilePath, FileHash, ChunkerVersion, EmbedModel, ChunkCount, IndexedAt)
                    VALUES (@id, @path, @hash, @chunker, @model, @count, @at);", connection, transaction))
                {
                    up.Parameters.AddWithValue("@id", file.BatchId);
                    up.Parameters.AddWithValue("@path", file.FilePath ?? string.Empty);
                    up.Parameters.AddWithValue("@hash", file.FileHash ?? string.Empty);
                    up.Parameters.AddWithValue("@chunker", file.ChunkerVersion ?? string.Empty);
                    up.Parameters.AddWithValue("@model", file.EmbedModel ?? string.Empty);
                    up.Parameters.AddWithValue("@count", file.ChunkCount);
                    up.Parameters.AddWithValue("@at", DateTime.Now.ToString("o"));
                    up.ExecuteNonQuery();
                }

                foreach (IndexedChunkState chunk in chunks)
                {
                    using (var ins = new SQLiteCommand(@"
                        INSERT OR REPLACE INTO IndexedChunks (BatchId, ChunkIndex, ContentHash, PointId)
                        VALUES (@id, @idx, @hash, @point);", connection, transaction))
                    {
                        ins.Parameters.AddWithValue("@id", file.BatchId);
                        ins.Parameters.AddWithValue("@idx", chunk.ChunkIndex);
                        ins.Parameters.AddWithValue("@hash", chunk.ContentHash);
                        ins.Parameters.AddWithValue("@point", chunk.PointId);
                        ins.ExecuteNonQuery();
                    }
                }

                transaction.Commit();
            }
        }
    }
}
