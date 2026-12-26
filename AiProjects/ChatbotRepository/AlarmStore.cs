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
                );
                CREATE TABLE IF NOT EXISTS AlarmWinTasks
                (
                    AlarmId INTEGER PRIMARY KEY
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

                long id = Convert.ToInt64(command.ExecuteScalar(), CultureInfo.InvariantCulture);

                SyncWindows(id, dueAt, message);

                return id;
            }
        }

        // ------------------------------------------------------------------
        // The same alarm as a Windows Task Scheduler task (see WindowsAlarmScheduler)
        // ------------------------------------------------------------------

        private static string _windowsNote;

        /// <summary>
        /// A line for the user about the Windows task of the alarm just added or moved (success or the reason
        /// it failed); null when the Windows task is switched off.
        /// </summary>
        public static string WindowsNote
        {
            get { return _windowsNote; }
        }

        private static void SyncWindows(long id, DateTime due, string message)
        {
            _windowsNote = null;

            try
            {
                if (!WindowsAlarmScheduler.Enabled)
                {
                    SetWindowsTask(id, false);
                    return;
                }

                string error;

                if (WindowsAlarmScheduler.Register(id, due, message, out error))
                {
                    SetWindowsTask(id, true);
                    _windowsNote = "🪟 در Task Scheduler ویندوز هم ثبت شد؛ حتی با بسته بودن برنامه زنگ می‌خورد.";
                }
                else
                {
                    SetWindowsTask(id, false);
                    _windowsNote = "⚠️ در ویندوز ثبت نشد (فقط وقتی برنامه باز است زنگ می‌خورد): " + error;
                }
            }
            catch (Exception ex)
            {
                _windowsNote = "⚠️ در ویندوز ثبت نشد: " + ex.Message;
            }
        }

        private static void UnsyncWindows(long id)
        {
            try
            {
                if (HasWindowsTask(id)) WindowsAlarmScheduler.Unregister(id);

                SetWindowsTask(id, false);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("AlarmStore.UnsyncWindows failed: " + ex.Message);
            }
        }

        /// <summary>True when Windows itself will ring this alarm (the program then does not ring it twice).</summary>
        public static bool HasWindowsTask(long id)
        {
            using (SQLiteConnection connection = Open())
            using (var command = new SQLiteCommand("SELECT COUNT(*) FROM AlarmWinTasks WHERE AlarmId = @id;", connection))
            {
                command.Parameters.AddWithValue("@id", id);

                return Convert.ToInt64(command.ExecuteScalar(), CultureInfo.InvariantCulture) > 0;
            }
        }

        private static void SetWindowsTask(long id, bool exists)
        {
            using (SQLiteConnection connection = Open())
            using (var command = new SQLiteCommand(
                exists ? "INSERT OR REPLACE INTO AlarmWinTasks (AlarmId) VALUES (@id);"
                       : "DELETE FROM AlarmWinTasks WHERE AlarmId = @id;", connection))
            {
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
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
            string message;

            using (SQLiteConnection connection = Open())
            {
                using (var command = new SQLiteCommand("UPDATE Alarms SET DueAt = @due, Status = 0 WHERE Id = @id;", connection))
                {
                    command.Parameters.AddWithValue("@due", dueAt.ToString(DateFormat, CultureInfo.InvariantCulture));
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }

                using (var read = new SQLiteCommand("SELECT Message FROM Alarms WHERE Id = @id;", connection))
                {
                    read.Parameters.AddWithValue("@id", id);
                    message = Convert.ToString(read.ExecuteScalar()) ?? string.Empty;
                }
            }

            SyncWindows(id, dueAt, message);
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

            // A cancelled alarm must not ring from Windows either. (A fired one keeps its task: it is the one ringing.)
            if (status == Cancelled) UnsyncWindows(id);
        }

        public static int CancelAll()
        {
            List<AlarmEntry> waiting = GetPending();

            int count;

            using (SQLiteConnection connection = Open())
            using (var command = new SQLiteCommand("UPDATE Alarms SET Status = 2 WHERE Status = 0;", connection))
            {
                count = command.ExecuteNonQuery();
            }

            foreach (AlarmEntry alarm in waiting) UnsyncWindows(alarm.Id);

            return count;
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
