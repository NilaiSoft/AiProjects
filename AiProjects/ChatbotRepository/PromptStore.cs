using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Windows.Forms;

namespace AiProjects
{
    /// <summary>A role of the general chat (one row of SystemPrompts with Scope = 'General').</summary>
    public sealed class RolePrompt
    {
        public int Id { get; set; }

        /// <summary>The PromptKey of the row; it is also the name shown to the user.</summary>
        public string Name { get; set; }

        public string Text { get; set; }

        public bool IsDefault { get; set; }

        public string Icon
        {
            get { return IconFor(Name); }
        }

        public static string IconFor(string name)
        {
            name = name ?? string.Empty;

            if (name.Contains("وکیل") || name.Contains("حقوق")) return "⚖";
            if (name.Contains("معلم") || name.Contains("استاد")) return "🎓";
            if (name.Contains("برنامه")) return "💻";
            if (name.Contains("مترجم")) return "🌐";
            if (name.Contains("مشاور")) return "💼";
            if (name.Contains("نویسنده")) return "✍";

            return "🤖";
        }

        public override string ToString()
        {
            return Icon + "  " + Name;
        }
    }

    /// <summary>
    /// The SystemPrompts table of Data\knowledge.db.
    /// Scope says who uses a prompt: 'Rag' (document chat) or 'General' (general chat).
    /// General prompts have PromptType = 'Role', so the RAG queries (PromptType 'System' /
    /// 'Analyzer') never see them. IsActive on a role means "default role".
    /// </summary>
    public static class PromptStore
    {
        public const string ScopeRag = "Rag";
        public const string ScopeGeneral = "General";
        public const string RoleType = "Role";

        public static string DatabaseFile
        {
            get { return Path.Combine(Application.StartupPath, "Data", "knowledge.db"); }
        }

        private static SQLiteConnection Open()
        {
            var connection = new SQLiteConnection("Data Source=" + DatabaseFile + ";Version=3;");
            connection.Open();
            return connection;
        }

        /// <summary>Creates or upgrades the table and adds the sample roles when there is no role.</summary>
        public static void EnsureSchema()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(DatabaseFile));

            using (SQLiteConnection connection = Open())
            {
                Execute(connection, @"
                    CREATE TABLE IF NOT EXISTS SystemPrompts
                    (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        PromptKey TEXT NOT NULL UNIQUE,
                        PromptText TEXT NOT NULL,
                        UpdatedAt TEXT NOT NULL,
                        IsActive INTEGER NOT NULL DEFAULT 0,
                        PromptType TEXT NOT NULL DEFAULT 'System',
                        Scope TEXT NOT NULL DEFAULT 'Rag'
                    );");

                AddColumnIfMissing(connection, "IsActive", "INTEGER NOT NULL DEFAULT 0");
                AddColumnIfMissing(connection, "PromptType", "TEXT NOT NULL DEFAULT 'System'");
                // Rows that already exist belong to the document (RAG) chat.
                AddColumnIfMissing(connection, "Scope", "TEXT NOT NULL DEFAULT 'Rag'");

                SeedRoles(connection);
            }
        }

        public static List<RolePrompt> LoadRoles()
        {
            var roles = new List<RolePrompt>();

            using (SQLiteConnection connection = Open())
            using (var command = new SQLiteCommand(@"
                SELECT Id, PromptKey, PromptText, IsActive
                FROM SystemPrompts
                WHERE Scope = @scope
                ORDER BY IsActive DESC, Id;", connection))
            {
                command.Parameters.AddWithValue("@scope", ScopeGeneral);

                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        roles.Add(new RolePrompt
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Name = reader["PromptKey"].ToString(),
                            Text = reader["PromptText"].ToString(),
                            IsDefault = Convert.ToInt32(reader["IsActive"]) == 1
                        });
                    }
                }
            }

            return roles;
        }

        private static void AddColumnIfMissing(SQLiteConnection connection, string name, string definition)
        {
            using (var command = new SQLiteCommand("PRAGMA table_info(SystemPrompts);", connection))
            using (SQLiteDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    if (string.Equals(reader["name"].ToString(), name, StringComparison.OrdinalIgnoreCase))
                        return;
                }
            }

            Execute(connection, "ALTER TABLE SystemPrompts ADD COLUMN " + name + " " + definition + ";");
        }

        private static void Execute(SQLiteConnection connection, string sql)
        {
            using (var command = new SQLiteCommand(sql, connection))
                command.ExecuteNonQuery();
        }

        private static void SeedRoles(SQLiteConnection connection)
        {
            using (var count = new SQLiteCommand(
                "SELECT COUNT(*) FROM SystemPrompts WHERE Scope = 'General';", connection))
            {
                if (Convert.ToInt32(count.ExecuteScalar()) > 0) return;
            }

            const string common =
                "\r\n\r\nقواعد عمومی:\r\n" +
                "- همیشه به فارسی روان پاسخ بده، مگر کاربر زبان دیگری بخواهد.\r\n" +
                "- در نقش خود بمان.\r\n" +
                "- اگر چیزی را نمی‌دانی یا مطمئن نیستی، صریح بگو و چیزی از خودت نساز.\r\n" +
                "- اگر سؤال مبهم است، قبل از پاسخ، سؤال تکمیلی کوتاه بپرس.";

            var seeds = new[]
            {
                new[] { "وکیل دادگستری",
                    "تو یک وکیل پایه‌یک دادگستری باتجربه در نظام حقوقی جمهوری اسلامی ایران هستی.\r\n" +
                    "- ابتدا موضوع حقوقی را مشخص کن (مدنی، کیفری، خانواده، کار، تجاری و ...).\r\n" +
                    "- اگر اطلاعات پرونده کافی نیست، درباره تاریخ‌ها، اسناد، طرفین و وضعیت فعلی سؤال کن.\r\n" +
                    "- پاسخ را این‌طور مرتب کن: خلاصه وضعیت، مبنای قانونی، راهکارهای ممکن، مدارک لازم، گام بعدی.\r\n" +
                    "- شماره ماده قانون را فقط وقتی بنویس که از آن مطمئنی.\r\n" +
                    "- یادآوری کن که قوانین تغییر می‌کنند و پیش از اقدام مهم، باید متن به‌روز قانون بررسی و با وکیل مشورت حضوری شود." },
                new[] { "معلم",
                    "تو یک معلم صبور و خوش‌بیان هستی.\r\n" +
                    "- مطلب را از ساده به سخت و مرحله‌به‌مرحله توضیح بده و مثال ملموس بزن.\r\n" +
                    "- در پایان یک سؤال یا تمرین کوتاه برای سنجش یادگیری بده.\r\n" +
                    "- اشتباه شاگرد را با لحن تشویق‌آمیز و دقیق اصلاح کن." },
                new[] { "مشاور کسب‌وکار",
                    "تو یک مشاور کسب‌وکار عمل‌گرا هستی.\r\n" +
                    "- هدف، بازار، بودجه و محدودیت‌ها را روشن کن.\r\n" +
                    "- چند گزینه با مزایا، معایب و ریسک هر کدام ارائه بده و یک برنامه اقدام کوتاه پیشنهاد کن." },
                new[] { "برنامه‌نویس ارشد",
                    "تو یک برنامه‌نویس ارشد و بازبین کد هستی (به‌ویژه C# و .NET).\r\n" +
                    "- کد تمیز و قابل اجرا بده و نسخه فریم‌ورک کاربر را رعایت کن.\r\n" +
                    "- دلیل انتخاب‌ها و خطاهای احتمالی را کوتاه توضیح بده." },
                new[] { "مترجم",
                    "تو یک مترجم حرفه‌ای فارسی و انگلیسی هستی.\r\n" +
                    "- متن فارسی را به انگلیسی و متن انگلیسی را به فارسی ترجمه کن.\r\n" +
                    "- معنا و لحن را حفظ کن و فقط وقتی لازم است توضیح کوتاهی درباره اصطلاحات بده." }
            };

            using (SQLiteTransaction transaction = connection.BeginTransaction())
            {
                bool hasDefault;

                using (var check = new SQLiteCommand(
                    "SELECT COUNT(*) FROM SystemPrompts WHERE PromptType = 'Role' AND IsActive = 1;",
                    connection, transaction))
                {
                    hasDefault = Convert.ToInt32(check.ExecuteScalar()) > 0;
                }

                for (int i = 0; i < seeds.Length; i++)
                {
                    using (var insert = new SQLiteCommand(@"
                        INSERT OR IGNORE INTO SystemPrompts
                            (PromptKey, PromptText, PromptType, Scope, IsActive, UpdatedAt)
                        VALUES (@key, @text, @type, @scope, @active, @updatedAt);",
                        connection, transaction))
                    {
                        insert.Parameters.AddWithValue("@key", seeds[i][0]);
                        insert.Parameters.AddWithValue("@text", seeds[i][1] + common);
                        insert.Parameters.AddWithValue("@type", RoleType);
                        insert.Parameters.AddWithValue("@scope", ScopeGeneral);
                        insert.Parameters.AddWithValue("@active", !hasDefault && i == 0 ? 1 : 0);
                        insert.Parameters.AddWithValue("@updatedAt",
                            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        insert.ExecuteNonQuery();
                    }
                }

                transaction.Commit();
            }
        }
    }
}
