using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace AiProjects
{
    public class LocalVectorStore
    {
        private readonly string _dbPath;
        private readonly string _connectionString;

        public LocalVectorStore(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException(
                    "Database path cannot be empty.",
                    nameof(filePath));

            _dbPath = filePath;

            string directory =
                Path.GetDirectoryName(_dbPath);

            if (!string.IsNullOrEmpty(directory) &&
                !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            _connectionString =
                "Data Source=" + _dbPath +
                ";Version=3;";

            InitializeDatabase();
        }

        private SQLiteConnection OpenConnection()
        {
            SQLiteConnection connection =
                new SQLiteConnection(_connectionString);

            connection.Open();

            using (SQLiteCommand command =
                connection.CreateCommand())
            {
                command.CommandText =
                    "PRAGMA busy_timeout = 5000;";

                command.ExecuteNonQuery();
            }

            return connection;
        }

        private void InitializeDatabase()
        {
            using (SQLiteConnection connection =
                OpenConnection())
            using (SQLiteCommand command =
                connection.CreateCommand())
            {
                command.CommandText = @"
                    CREATE TABLE IF NOT EXISTS KnowledgeChunks
                    (
                        RowId       INTEGER PRIMARY KEY AUTOINCREMENT,
                        Id          TEXT,
                        FileName    TEXT,
                        ChunkIndex  INTEGER NOT NULL,
                        Content     TEXT,
                        Embedding   BLOB,
                        Date        TEXT
                    );

                    CREATE INDEX IF NOT EXISTS
                    IX_KnowledgeChunks_FileName
                    ON KnowledgeChunks(FileName);
                ";

                command.ExecuteNonQuery();
            }
        }

        public List<KnowledgeChunk> Load()
        {
            List<KnowledgeChunk> chunks =
                new List<KnowledgeChunk>();

            using (SQLiteConnection connection =
                OpenConnection())
            using (SQLiteCommand command =
                connection.CreateCommand())
            {
                command.CommandText = @"
                    SELECT
                        Id,
                        FileName,
                        ChunkIndex,
                        Content,
                        Embedding,
                        Date
                    FROM KnowledgeChunks
                    ORDER BY RowId;
                ";

                using (SQLiteDataReader reader =
                    command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        KnowledgeChunk chunk =
                            new KnowledgeChunk();

                        chunk.Id =
                            reader.IsDBNull(0)
                                ? null
                                : reader.GetString(0);

                        chunk.FileName =
                            reader.IsDBNull(1)
                                ? null
                                : reader.GetString(1);

                        chunk.ChunkIndex =
                            reader.IsDBNull(2)
                                ? 0
                                : reader.GetInt32(2);

                        chunk.Content =
                            reader.IsDBNull(3)
                                ? null
                                : reader.GetString(3);

                        chunk.Embedding =
                            reader.IsDBNull(4)
                                ? null
                                : BytesToFloatArray(
                                    (byte[])reader.GetValue(4));

                        chunk.Date =
                            reader.IsDBNull(5)
                                ? DateTime.MinValue
                                : DateTime.Parse(
                                    reader.GetString(5),
                                    null,
                                    System.Globalization.DateTimeStyles
                                        .RoundtripKind);

                        chunks.Add(chunk);
                    }
                }
            }

            return chunks;
        }

        public void Save(List<KnowledgeChunk> chunks)
        {
            if (chunks == null)
                throw new ArgumentNullException(nameof(chunks));

            using (SQLiteConnection connection =
                OpenConnection())
            using (SQLiteTransaction transaction =
                connection.BeginTransaction())
            {
                try
                {
                    using (SQLiteCommand deleteCommand =
                        connection.CreateCommand())
                    {
                        deleteCommand.Transaction = transaction;
                        deleteCommand.CommandText =
                            "DELETE FROM KnowledgeChunks;";

                        deleteCommand.ExecuteNonQuery();
                    }

                    foreach (KnowledgeChunk chunk in chunks)
                    {
                        InsertChunk(
                            connection,
                            transaction,
                            chunk);
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public void Add(KnowledgeChunk chunk)
        {
            if (chunk == null)
                throw new ArgumentNullException(nameof(chunk));

            using (SQLiteConnection connection =
                OpenConnection())
            using (SQLiteTransaction transaction =
                connection.BeginTransaction())
            {
                try
                {
                    InsertChunk(
                        connection,
                        transaction,
                        chunk);

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public void AddRange(List<KnowledgeChunk> newChunks)
        {
            if (newChunks == null)
                throw new ArgumentNullException(nameof(newChunks));

            using (SQLiteConnection connection =
                OpenConnection())
            using (SQLiteTransaction transaction =
                connection.BeginTransaction())
            {
                try
                {
                    foreach (KnowledgeChunk chunk in newChunks)
                    {
                        InsertChunk(
                            connection,
                            transaction,
                            chunk);
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        private void InsertChunk(
            SQLiteConnection connection,
            SQLiteTransaction transaction,
            KnowledgeChunk chunk)
        {
            if (chunk == null)
                throw new ArgumentException(
                    "Chunk cannot be null.");

            using (SQLiteCommand command =
                connection.CreateCommand())
            {
                command.Transaction = transaction;

                command.CommandText = @"
                    INSERT INTO KnowledgeChunks
                    (
                        Id,
                        FileName,
                        ChunkIndex,
                        Content,
                        Embedding,
                        Date
                    )
                    VALUES
                    (
                        @Id,
                        @FileName,
                        @ChunkIndex,
                        @Content,
                        @Embedding,
                        @Date
                    );
                ";

                command.Parameters.AddWithValue(
                    "@Id",
                    (object)chunk.Id ?? DBNull.Value);

                command.Parameters.AddWithValue(
                    "@FileName",
                    (object)chunk.FileName ?? DBNull.Value);

                command.Parameters.AddWithValue(
                    "@ChunkIndex",
                    chunk.ChunkIndex);

                command.Parameters.AddWithValue(
                    "@Content",
                    (object)chunk.Content ?? DBNull.Value);

                command.Parameters.Add(
                    "@Embedding",
                    DbType.Binary).Value =
                    chunk.Embedding == null
                        ? (object)DBNull.Value
                        : FloatArrayToBytes(chunk.Embedding);

                command.Parameters.AddWithValue(
                    "@Date",
                    chunk.Date.ToString("o"));

                command.ExecuteNonQuery();
            }
        }

        public void Clear()
        {
            using (SQLiteConnection connection =
                OpenConnection())
            using (SQLiteCommand command =
                connection.CreateCommand())
            {
                command.CommandText =
                    "DELETE FROM KnowledgeChunks;";

                command.ExecuteNonQuery();
            }
        }

        private static byte[] FloatArrayToBytes(float[] values)
        {
            if (values == null)
                return null;

            byte[] bytes =
                new byte[values.Length * sizeof(float)];

            Buffer.BlockCopy(
                values,
                0,
                bytes,
                0,
                bytes.Length);

            return bytes;
        }

        private static float[] BytesToFloatArray(byte[] bytes)
        {
            if (bytes == null)
                return null;

            if (bytes.Length % sizeof(float) != 0)
            {
                throw new InvalidDataException(
                    "Invalid embedding data in SQLite.");
            }

            float[] values =
                new float[bytes.Length / sizeof(float)];

            Buffer.BlockCopy(
                bytes,
                0,
                values,
                0,
                bytes.Length);

            return values;
        }
    }
}