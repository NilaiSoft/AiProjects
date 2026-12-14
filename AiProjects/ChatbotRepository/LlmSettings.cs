using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Data.SQLite;
using System.Windows.Forms;

namespace AiProjects
{
    public enum LlmApiType
    {
        /// <summary>Ollama: "/api/chat" is appended to the address.</summary>
        Ollama = 0,

        /// <summary>OpenAI-compatible chat API (OpenRouter, ...): the address is used exactly as typed.</summary>
        OpenAiCompatible = 1
    }

    /// <summary>
    /// One language model the program can talk to: a display name, an address, the model
    /// name and an optional API key. Nothing about a specific model is hardcoded:
    /// the user adds as many entries as needed.
    ///  - ApiType OpenAiCompatible -> the full address is used as typed (any path).
    ///  - ApiType Ollama           -> the /api/chat endpoint is added to the address.
    ///  - API key empty                        -> the model needs no key (e.g. local Ollama).
    ///  - API key given                        -> it is sent as "Authorization: Bearer ...".
    /// </summary>
    public sealed class LlmModelEntry
    {
        public string Id { get; set; }

        /// <summary>Title shown in lists. Empty means the model name is shown.</summary>
        public string Name { get; set; }

        public string Url { get; set; }

        public LlmApiType ApiType { get; set; }

        public string Model { get; set; }

        /// <summary>Plain-text key, kept in memory only. Empty = no key needed.</summary>
        public string ApiKey { get; set; }

        public LlmModelEntry()
        {
            Id = Guid.NewGuid().ToString("N");
            Name = string.Empty;
            Url = string.Empty;
            ApiType = LlmApiType.Ollama;
            Model = string.Empty;
            ApiKey = string.Empty;
        }

        public bool HasApiKey
        {
            get { return !string.IsNullOrWhiteSpace(ApiKey); }
        }

        public bool IsOpenAiCompatible
        {
            get { return ApiType == LlmApiType.OpenAiCompatible; }
        }

        public string DisplayName
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(Name)) return Name.Trim();

                return string.IsNullOrWhiteSpace(Model) ? "(بدون نام)" : Model.Trim();
            }
        }

        public override string ToString()
        {
            return DisplayName;
        }

        /// <summary>Returns a (Persian) error message, or null when the entry is usable.</summary>
        public string Validate()
        {
            Uri uri;

            if (!Uri.TryCreate((Url ?? string.Empty).Trim(), UriKind.Absolute, out uri) ||
                (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp))
                return "آدرس معتبر نیست (باید با http:// یا https:// شروع شود).";

            if (string.IsNullOrWhiteSpace(Model))
                return "نام مدل را وارد کنید.";

            // An API key must not travel over plain http (loopback excepted, e.g. a local proxy).
            if (HasApiKey && uri.Scheme != Uri.UriSchemeHttps && !uri.IsLoopback)
                return "وقتی کلید API دارید، آدرس باید https باشد.";

            return null;
        }

        public LlmModelEntry Clone()
        {
            return new LlmModelEntry
            {
                Id = Id,
                Name = Name,
                Url = Url,
                ApiType = ApiType,
                Model = Model,
                ApiKey = ApiKey
            };
        }
    }

    /// <summary>
    /// The list of models plus the one that answers questions.
    /// Stored in the project's SQLite file (Data\knowledge.db), table LlmModelSettings.
    /// API keys are never written in plain text: each one is encrypted with Windows DPAPI
    /// (current user), so a copied database is useless on another account or machine.
    /// No active model = the program keeps its old built-in behaviour.
    /// </summary>
    public sealed class LlmSettings
    {
        private static readonly byte[] Entropy =
            Encoding.UTF8.GetBytes("AiProjects.LlmSettings.v2");

        public List<LlmModelEntry> Models { get; private set; }

        public string ActiveId { get; set; }

        public LlmSettings()
        {
            Models = new List<LlmModelEntry>();
            ActiveId = string.Empty;
        }

        /// <summary>The model chosen to answer, or null when none is chosen.</summary>
        public LlmModelEntry GetActive()
        {
            if (string.IsNullOrEmpty(ActiveId)) return null;

            return Models.FirstOrDefault(m => m.Id == ActiveId);
        }

        /// <summary>The project's SQLite file (the same one used by the system prompts and chunks).</summary>
        public static string DatabaseFile
        {
            get
            {
                return Path.Combine(Application.StartupPath, "Data", "knowledge.db");
            }
        }

        private static SQLiteConnection OpenConnection()
        {
            string folder = Path.GetDirectoryName(DatabaseFile);

            if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

            var connection = new SQLiteConnection("Data Source=" + DatabaseFile + ";Version=3;");

            connection.Open();

            using (var command = new SQLiteCommand(@"
                CREATE TABLE IF NOT EXISTS LlmModelSettings
                (
                    Id TEXT PRIMARY KEY,
                    Title TEXT NOT NULL DEFAULT '',
                    ApiUrl TEXT NOT NULL,
                    ApiType TEXT NOT NULL DEFAULT 'Ollama',
                    ModelName TEXT NOT NULL,
                    ApiKeyProtected TEXT NOT NULL DEFAULT '',
                    IsActive INTEGER NOT NULL DEFAULT 0,
                    SortOrder INTEGER NOT NULL DEFAULT 0,
                    UpdatedAt TEXT NOT NULL DEFAULT ''
                );", connection))
            {
                command.ExecuteNonQuery();
            }

            // Older tables (without ApiType) get the new column.
            bool hasApiType = false;

            using (var command = new SQLiteCommand("PRAGMA table_info(LlmModelSettings);", connection))
            using (SQLiteDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    if (Convert.ToString(reader["name"]) == "ApiType")
                    {
                        hasApiType = true;
                        break;
                    }
                }
            }

            if (!hasApiType)
            {
                using (var command = new SQLiteCommand(
                    "ALTER TABLE LlmModelSettings ADD COLUMN ApiType TEXT NOT NULL DEFAULT 'Ollama';",
                    connection))
                {
                    command.ExecuteNonQuery();
                }
            }

            return connection;
        }

        /// <summary>Loads the saved models; a missing table or unreadable database gives an empty list.</summary>
        public static LlmSettings Load()
        {
            var settings = new LlmSettings();

            try
            {
                using (SQLiteConnection connection = OpenConnection())
                using (var command = new SQLiteCommand(@"
                    SELECT Id, Title, ApiUrl, ApiType, ModelName, ApiKeyProtected, IsActive
                    FROM LlmModelSettings
                    ORDER BY SortOrder, rowid;", connection))
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var entry = new LlmModelEntry
                        {
                            Id = Convert.ToString(reader["Id"]),
                            Name = Convert.ToString(reader["Title"]),
                            Url = Convert.ToString(reader["ApiUrl"]),
                            ApiType = Convert.ToString(reader["ApiType"]) == LlmApiType.OpenAiCompatible.ToString()
                                ? LlmApiType.OpenAiCompatible
                                : LlmApiType.Ollama,
                            Model = Convert.ToString(reader["ModelName"]),
                            ApiKey = Unprotect(Convert.ToString(reader["ApiKeyProtected"]))
                        };

                        settings.Models.Add(entry);

                        if (Convert.ToInt32(reader["IsActive"]) == 1 &&
                            string.IsNullOrEmpty(settings.ActiveId))
                            settings.ActiveId = entry.Id;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("LlmSettings.Load failed: " + ex.Message);
            }

            return settings;
        }

        /// <summary>Replaces the table content with this list (in one transaction).</summary>
        public void Save()
        {
            using (SQLiteConnection connection = OpenConnection())
            using (SQLiteTransaction transaction = connection.BeginTransaction())
            {
                using (var delete = new SQLiteCommand("DELETE FROM LlmModelSettings;", connection, transaction))
                {
                    delete.ExecuteNonQuery();
                }

                string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);

                for (int i = 0; i < Models.Count; i++)
                {
                    LlmModelEntry entry = Models[i];

                    using (var insert = new SQLiteCommand(@"
                        INSERT INTO LlmModelSettings
                            (Id, Title, ApiUrl, ApiType, ModelName, ApiKeyProtected, IsActive, SortOrder, UpdatedAt)
                        VALUES
                            (@id, @title, @url, @type, @model, @key, @active, @sort, @now);", connection, transaction))
                    {
                        insert.Parameters.AddWithValue("@id", entry.Id);
                        insert.Parameters.AddWithValue("@title", entry.Name ?? string.Empty);
                        insert.Parameters.AddWithValue("@url", entry.Url ?? string.Empty);
                        insert.Parameters.AddWithValue("@type", entry.ApiType.ToString());
                        insert.Parameters.AddWithValue("@model", entry.Model ?? string.Empty);
                        insert.Parameters.AddWithValue("@key", Protect(entry.ApiKey));
                        insert.Parameters.AddWithValue("@active", entry.Id == ActiveId ? 1 : 0);
                        insert.Parameters.AddWithValue("@sort", i);
                        insert.Parameters.AddWithValue("@now", now);
                        insert.ExecuteNonQuery();
                    }
                }

                transaction.Commit();
            }
        }

        /// <summary>
        /// Ollama base address without a trailing slash or an /api/... suffix, so both
        /// "http://127.0.0.1:11434" and "http://127.0.0.1:11434/api/chat" work.
        /// </summary>
        public static string OllamaBaseUrl(string url)
        {
            string value = (url ?? string.Empty).Trim().TrimEnd('/');

            foreach (string suffix in new[] { "/api/chat", "/api/generate", "/api" })
            {
                if (value.EndsWith(suffix, StringComparison.OrdinalIgnoreCase))
                {
                    value = value.Substring(0, value.Length - suffix.Length);
                    break;
                }
            }

            return value;
        }

        private static string Protect(string plain)
        {
            if (string.IsNullOrEmpty(plain)) return string.Empty;

            byte[] data = ProtectedData.Protect(
                Encoding.UTF8.GetBytes(plain), Entropy, DataProtectionScope.CurrentUser);

            return Convert.ToBase64String(data);
        }

        private static string Unprotect(string protectedText)
        {
            if (string.IsNullOrEmpty(protectedText)) return string.Empty;

            try
            {
                byte[] data = ProtectedData.Unprotect(
                    Convert.FromBase64String(protectedText), Entropy, DataProtectionScope.CurrentUser);

                return Encoding.UTF8.GetString(data);
            }
            catch (Exception ex)
            {
                // Different Windows user or machine: the key cannot be decrypted.
                System.Diagnostics.Debug.WriteLine("LlmSettings: key could not be decrypted: " + ex.Message);

                return string.Empty;
            }
        }
    }
}
