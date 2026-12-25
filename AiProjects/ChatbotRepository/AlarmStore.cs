using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.IO;

namespace AiProjects
{
    public sealed class AlarmEntry
    {
        public long Id { get; set; }

        public DateTime DueAt { get; set; }

        public string Message { get; set; }

        /// <summary>0 = waiting, 1 = rang, 2 = cancelled.</summary>
        public int Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public AlarmEntry()
        {
            Message = string.Empty;
        }
    }

    /// <summary>
    /// Alarms set from the chat ("آلارم تنظیم کن ..."). Stored in the project's SQLite file
    /// (Data\knowledge.db, table Alarms), so they survive closing the program.
    /// </summary>
    public static class AlarmStore
    {
        public const int Pending = 0;
        public const int Fired = 1;
        public const int Cancelled = 2;

        private const string DateFormat = "yyyy-MM-dd HH:mm:ss";

        private static SQLiteConnection Open()
        {
            string folder = Path.GetDirectoryName(LlmSettings.DatabaseFile);

            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            var connection = new SQLiteConnection("Data Source=" + LlmSettings.DatabaseFile + ";Version=3;");

            connection.Open();

            using (var command = new SQLiteCommand(@"
                CREATE TABLE IF NOT EXISTS Alarms
                (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    DueAt TEXT NOT NULL,
                    Message TEXT NOT NULL DEFAULT '',
                    Status INTEGER NOT NULL DEFAULT 0,
                    CreatedAt TEXT NOT NULL DEFAULT ''
                );", connection))
            {
                command.ExecuteNonQuery();
            }

            return connection;
        }

        public static long Add(DateTime dueAt, string message)
        {
            using (SQLiteConnection connection = Open())
            using (var command = new SQLiteCommand(@"
                INSERT INTO Alarms (DueAt, Message, Status, CreatedAt)
                VALUES (@due, @message, 0, @created);
                SELECT last_insert_rowid();", connection))
            {
                command.Parameters.AddWithValue("@due", dueAt.ToString(DateFormat, CultureInfo.InvariantCulture));
                command.Parameters.AddWithValue("@message", message ?? string.Empty);
                command.Parameters.AddWithValue("@created", DateTime.Now.ToString(DateFormat, CultureInfo.InvariantCulture));

                return Convert.ToInt64(command.ExecuteScalar(), CultureInfo.InvariantCulture);
            }
        }

        /// <summary>The alarms that are still waiting, earliest first.</summary>
        public static List<AlarmEntry> GetPending()
        {
            return Query("SELECT Id, DueAt, Message, Status, CreatedAt FROM Alarms WHERE Status = 0 ORDER BY DueAt, Id;", null);
        }

        /// <summary>Waiting alarms whose time has come.</summary>
        public static List<AlarmEntry> GetDue(DateTime now)
        {
            return Query(
                "SELECT Id, DueAt, Message, Status, CreatedAt FROM Alarms WHERE Status = 0 AND DueAt <= @now ORDER BY DueAt, Id;",
                now.ToString(DateFormat, CultureInfo.InvariantCulture));
        }

        /// <summary>Alarms that already rang since the given time, latest first (to move them again).</summary>
        public static List<AlarmEntry> GetRecentFired(DateTime since)
        {
            return Query(
                "SELECT Id, DueAt, Message, Status, CreatedAt FROM Alarms WHERE Status = 1 AND DueAt >= @now ORDER BY DueAt DESC, Id DESC;",
                since.ToString(DateFormat, CultureInfo.InvariantCulture));
        }

        /// <summary>Moves an alarm to a new time and makes it wait again.</summary>
        public static void Reschedule(long id, DateTime dueAt)
        {
            using (SQLiteConnection connection = Open())
            using (var command = new SQLiteCommand("UPDATE Alarms SET DueAt = @due, Status = 0 WHERE Id = @id;", connection))
            {
                command.Parameters.AddWithValue("@due", dueAt.ToString(DateFormat, CultureInfo.InvariantCulture));
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }
        }

        public static void SetStatus(long id, int status)
        {
            using (SQLiteConnection connection = Open())
            using (var command = new SQLiteCommand("UPDATE Alarms SET Status = @status WHERE Id = @id;", connection))
            {
                command.Parameters.AddWithValue("@status", status);
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }
        }

        public static int CancelAll()
        {
            using (SQLiteConnection connection = Open())
            using (var command = new SQLiteCommand("UPDATE Alarms SET Status = 2 WHERE Status = 0;", connection))
            {
                return command.ExecuteNonQuery();
            }
        }

        private static List<AlarmEntry> Query(string sql, string nowText)
        {
            var list = new List<AlarmEntry>();

            using (SQLiteConnection connection = Open())
            using (var command = new SQLiteCommand(sql, connection))
            {
                if (nowText != null) command.Parameters.AddWithValue("@now", nowText);

                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateTime due;
                        DateTime created;

                        DateTime.TryParseExact(Convert.ToString(reader["DueAt"]), DateFormat,
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out due);
                        DateTime.TryParseExact(Convert.ToString(reader["CreatedAt"]), DateFormat,
                            CultureInfo.InvariantCulture, DateTimeStyles.None, out created);

                        list.Add(new AlarmEntry
                        {
                            Id = Convert.ToInt64(reader["Id"], CultureInfo.InvariantCulture),
                            DueAt = due,
                            Message = Convert.ToString(reader["Message"]),
                            Status = Convert.ToInt32(reader["Status"], CultureInfo.InvariantCulture),
                            CreatedAt = created
                        });
                    }
                }
            }

            return list;
        }
    }
}
