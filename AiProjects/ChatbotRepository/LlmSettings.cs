using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Web.Script.Serialization;

namespace AiProjects
{
    public enum LlmProvider
    {
        /// <summary>Local (or LAN) Ollama server.</summary>
        Ollama = 0,

        /// <summary>OpenRouter (OpenAI-compatible cloud API) with a personal API key.</summary>
        OpenRouter = 1
    }

    /// <summary>
    /// Which language model answers the RAG questions.
    /// Stored per Windows user in %AppData%\AiProjects\llm-settings.json.
    /// The API key is never written in plain text: it is encrypted with Windows DPAPI
    /// (current user), so the file is useless on another account or machine.
    /// </summary>
    public sealed class LlmSettings
    {
        public const string DefaultOllamaUrl = "http://127.0.0.1:11434";
        public const string DefaultOllamaModel = "llama3.1:8b";
        public const string DefaultOpenRouterUrl = "https://openrouter.ai/api/v1/chat/completions";
        public const string DefaultOpenRouterModel = "openai/gpt-4o-mini";

        private static readonly byte[] Entropy =
            Encoding.UTF8.GetBytes("AiProjects.LlmSettings.v1");

        public LlmProvider Provider { get; set; }

        public string OllamaUrl { get; set; }

        public string OllamaModel { get; set; }

        public string OpenRouterUrl { get; set; }

        public string OpenRouterModel { get; set; }

        /// <summary>Plain-text key, kept in memory only.</summary>
        public string ApiKey { get; set; }

        public LlmSettings()
        {
            Provider = LlmProvider.Ollama;
            OllamaUrl = DefaultOllamaUrl;
            OllamaModel = DefaultOllamaModel;
            OpenRouterUrl = DefaultOpenRouterUrl;
            OpenRouterModel = DefaultOpenRouterModel;
            ApiKey = string.Empty;
        }

        public static string FilePath
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "AiProjects",
                    "llm-settings.json");
            }
        }

        /// <summary>Loads the saved settings; a missing or unreadable file gives the defaults.</summary>
        public static LlmSettings Load()
        {
            var settings = new LlmSettings();

            try
            {
                if (!File.Exists(FilePath)) return settings;

                var root = new JavaScriptSerializer().DeserializeObject(
                    File.ReadAllText(FilePath, Encoding.UTF8)) as Dictionary<string, object>;

                if (root == null) return settings;

                settings.Provider =
                    GetString(root, "provider") == LlmProvider.OpenRouter.ToString()
                        ? LlmProvider.OpenRouter
                        : LlmProvider.Ollama;

                settings.OllamaUrl = GetString(root, "ollamaUrl", settings.OllamaUrl);
                settings.OllamaModel = GetString(root, "ollamaModel", settings.OllamaModel);
                settings.OpenRouterUrl = GetString(root, "openRouterUrl", settings.OpenRouterUrl);
                settings.OpenRouterModel = GetString(root, "openRouterModel", settings.OpenRouterModel);
                settings.ApiKey = Unprotect(GetString(root, "apiKeyProtected", string.Empty));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("LlmSettings.Load failed: " + ex.Message);
            }

            return settings;
        }

        public void Save()
        {
            string path = FilePath;

            Directory.CreateDirectory(Path.GetDirectoryName(path));

            var root = new Dictionary<string, object>
            {
                { "provider", Provider.ToString() },
                { "ollamaUrl", OllamaUrl },
                { "ollamaModel", OllamaModel },
                { "openRouterUrl", OpenRouterUrl },
                { "openRouterModel", OpenRouterModel },
                { "apiKeyProtected", Protect(ApiKey) }
            };

            string json = new JavaScriptSerializer().Serialize(root);

            // Write to a temporary file first, so a crash cannot leave a half-written file.
            string temp = path + ".tmp";

            File.WriteAllText(temp, json, new UTF8Encoding(false));

            if (File.Exists(path)) File.Delete(path);

            File.Move(temp, path);
        }

        /// <summary>Returns a (Persian) error message, or null when the settings are usable.</summary>
        public string Validate()
        {
            if (Provider == LlmProvider.OpenRouter)
            {
                Uri uri;

                if (!Uri.TryCreate((OpenRouterUrl ?? string.Empty).Trim(), UriKind.Absolute, out uri) ||
                    (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp))
                    return "آدرس OpenRouter معتبر نیست.";

                // The API key must not travel over plain http (loopback excepted, e.g. a local proxy).
                if (uri.Scheme != Uri.UriSchemeHttps && !uri.IsLoopback)
                    return "آدرس OpenRouter باید https باشد تا کلید API امن ارسال شود.";

                if (string.IsNullOrWhiteSpace(OpenRouterModel))
                    return "نام مدل OpenRouter را وارد کنید (مثلاً openai/gpt-4o-mini).";

                if (string.IsNullOrWhiteSpace(ApiKey))
                    return "کلید API را وارد کنید.";

                return null;
            }

            Uri ollama;

            if (!Uri.TryCreate((OllamaUrl ?? string.Empty).Trim(), UriKind.Absolute, out ollama) ||
                (ollama.Scheme != Uri.UriSchemeHttps && ollama.Scheme != Uri.UriSchemeHttp))
                return "آدرس Ollama معتبر نیست.";

            if (string.IsNullOrWhiteSpace(OllamaModel))
                return "نام مدل Ollama را وارد کنید.";

            return null;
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

        private static string GetString(Dictionary<string, object> root, string key, string defaultValue = null)
        {
            object value;

            if (!root.TryGetValue(key, out value) || value == null) return defaultValue;

            string text = value.ToString();

            return string.IsNullOrWhiteSpace(text) ? defaultValue : text;
        }

        private static string Protect(string plain)
        {
            if (string.IsNullOrEmpty(plain)) return string.Empty;

            byte[] encrypted = ProtectedData.Protect(
                Encoding.UTF8.GetBytes(plain),
                Entropy,
                DataProtectionScope.CurrentUser);

            return Convert.ToBase64String(encrypted);
        }

        private static string Unprotect(string base64)
        {
            if (string.IsNullOrEmpty(base64)) return string.Empty;

            try
            {
                byte[] plain = ProtectedData.Unprotect(
                    Convert.FromBase64String(base64),
                    Entropy,
                    DataProtectionScope.CurrentUser);

                return Encoding.UTF8.GetString(plain);
            }
            catch (Exception ex)
            {
                // Saved by another Windows user or on another machine: the key must be typed again.
                System.Diagnostics.Debug.WriteLine("LlmSettings: API key could not be decrypted: " + ex.Message);

                return string.Empty;
            }
        }
    }
}
