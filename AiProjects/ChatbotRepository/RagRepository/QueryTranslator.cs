using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace AiProjects
{
    /// <summary>
    /// Translates the user's question Persian &lt;-&gt; English with the local Ollama chat model,
    /// so that documents written in the other language can be found as well.
    /// Any failure returns null: search then simply continues with the original question.
    /// </summary>
    public static class QueryTranslator
    {
        private static readonly HttpClient Client = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(5)
        };

        /// <summary>True when most letters of the text are Arabic-script (Persian / Arabic).</summary>
        public static bool IsArabicScript(string text)
        {
            int arabic = 0;
            int latin = 0;

            foreach (char c in text ?? string.Empty)
            {
                if (c >= '؀' && c <= 'ۿ') arabic++;
                else if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z')) latin++;
            }

            return arabic >= latin;
        }

        public static async Task<string> TranslateAsync(
            string question,
            RetrievalOptions options,
            Action<string> log)
        {
            if (string.IsNullOrWhiteSpace(question)) return null;

            bool toEnglish = IsArabicScript(question);
            string target = toEnglish ? "English" : "Persian (Farsi)";

            string prompt =
                "Translate the user's question into " + target + ". " +
                "Keep proper names. Output ONLY the translation, " +
                "with no quotes and no explanation.\n\n" +
                "Question: " + question.Trim() + "\nTranslation:";

            var body = new Dictionary<string, object>
            {
                { "model", options.TranslationModel },
                { "prompt", prompt },
                { "stream", false },
                { "keep_alive", "30m" },
                {
                    "options",
                    new Dictionary<string, object>
                    {
                        { "temperature", 0 },
                        { "num_predict", 96 }
                    }
                }
            };

            var serializer = new JavaScriptSerializer();

            try
            {
                using (var cts = new CancellationTokenSource(
                    TimeSpan.FromSeconds(options.TranslationTimeoutSeconds)))
                using (var content = new StringContent(
                    serializer.Serialize(body), Encoding.UTF8, "application/json"))
                {
                    HttpResponseMessage response = await Client.PostAsync(
                        options.OllamaBaseUrl.TrimEnd('/') + "/api/generate",
                        content,
                        cts.Token);

                    string responseJson = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        Log(log, "[XLING] translation request failed: " + response.StatusCode);
                        return null;
                    }

                    var root = serializer.DeserializeObject(responseJson)
                        as Dictionary<string, object>;

                    object raw;

                    if (root == null || !root.TryGetValue("response", out raw) || raw == null)
                        return null;

                    string translation = Clean(raw.ToString());

                    if (string.IsNullOrWhiteSpace(translation) ||
                        string.Equals(translation, question.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        Log(log, "[XLING] no usable translation");
                        return null;
                    }

                    Log(log, "[XLING] \"" + question.Trim() + "\" -> \"" + translation + "\"");

                    return translation;
                }
            }
            catch (Exception ex)
            {
                Log(log, "[XLING] translation skipped: " + ex.Message);
                return null;
            }
        }

        private static string Clean(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;

            foreach (string line in text.Split('\n'))
            {
                string t = line.Trim().Trim('"', '\'', '“', '”', '«', '»', ' ');

                if (t.Length == 0) continue;

                return t.Length > 300 ? t.Substring(0, 300) : t;
            }

            return null;
        }

        private static void Log(Action<string> log, string message)
        {
            if (log != null) log(message);
        }
    }
}
