using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace AiProjects
{
    /// <summary>
    /// One entry point to ask any model of <see cref="LlmSettings"/>. The address is the
    /// complete endpoint typed by the user (OpenRouter, OpenAI, Ollama, ...); the reply is
    /// understood whatever its shape. The API key, when present, is sent as a Bearer token.
    /// </summary>
    public static class LlmChatClient
    {
        // The per-call timeout is handled with a CancellationToken.
        private static readonly HttpClient Client = new HttpClient
        {
            Timeout = System.Threading.Timeout.InfiniteTimeSpan
        };

        /// <param name="messages">(role, content) pairs; role = system | user | assistant.</param>
        /// <returns>The text of the model's answer.</returns>
        public static async Task<string> ChatAsync(
            LlmModelEntry model,
            IList<KeyValuePair<string, string>> messages,
            int timeoutSeconds = 120,
            bool jsonOutput = false)
        {
            if (model == null) throw new ArgumentNullException("model");
            if (messages == null || messages.Count == 0) throw new ArgumentException("messages is empty.");

            string error = model.Validate();

            if (error != null) throw new InvalidOperationException(error);

            using (var cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSeconds)))
            {
                return await SendAsync(model, messages, cts.Token, jsonOutput);
            }
        }

        /// <summary>Sends a tiny prompt to check the address, the key and the model name.</summary>
        public static async Task<string> TestAsync(LlmModelEntry model)
        {
            var messages = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("user", "Reply with the single word: OK")
            };

            string reply = await ChatAsync(model, messages, 60);

            return (reply ?? string.Empty).Trim();
        }

        /// <summary>Names of the models installed in the given Ollama server.</summary>
        public static async Task<List<string>> ListOllamaModelsAsync(string ollamaUrl)
        {
            string url = LlmSettings.OllamaBaseUrl(ollamaUrl) + "/api/tags";

            using (var cts = new CancellationTokenSource(TimeSpan.FromSeconds(15)))
            using (HttpResponseMessage response = await Client.GetAsync(url, cts.Token))
            {
                string json = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception("Ollama " + (int)response.StatusCode + ": " + Shorten(json));

                var root = new JavaScriptSerializer().DeserializeObject(json) as Dictionary<string, object>;
                var models = new List<string>();

                object raw;

                if (root != null && root.TryGetValue("models", out raw))
                {
                    var list = raw as IList;

                    if (list != null)
                    {
                        foreach (object item in list)
                        {
                            var entry = item as Dictionary<string, object>;
                            object name;

                            if (entry != null && entry.TryGetValue("name", out name) && name != null)
                                models.Add(name.ToString());
                        }
                    }
                }

                models.Sort(StringComparer.OrdinalIgnoreCase);

                return models;
            }
        }

        /// <summary>
        /// Like <see cref="ChatAsync"/> but the answer is read as a stream: onDelta receives each
        /// new piece of text as it arrives (OpenAI-style "data:" lines or Ollama JSON lines).
        /// timeoutSeconds is the limit for the WHOLE answer.
        /// </summary>
        public static async Task<LlmStreamResult> ChatStreamAsync(
            LlmModelEntry model,
            IList<KeyValuePair<string, string>> messages,
            int timeoutSeconds,
            bool jsonOutput,
            Action<string> onDelta)
        {
            if (model == null) throw new ArgumentNullException("model");
            if (messages == null || messages.Count == 0) throw new ArgumentException("messages is empty.");

            string error = model.Validate();

            if (error != null) throw new InvalidOperationException(error);

            using (var cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSeconds)))
            using (HttpRequestMessage request = BuildRequest(model, messages, jsonOutput, true))
            using (HttpResponseMessage response = await Client.SendAsync(
                request, HttpCompletionOption.ResponseHeadersRead, cts.Token))
            {
                if (!response.IsSuccessStatusCode)
                {
                    string errorBody = await response.Content.ReadAsStringAsync();

                    throw new Exception(model.DisplayName + " " + (int)response.StatusCode + ": " + ExtractError(errorBody));
                }

                return await ReadStreamAsync(response, onDelta, cts.Token);
            }
        }

        /// <summary>
        /// Reads a streaming chat response line by line. Understands OpenAI-style server-sent
        /// events ("data: {...}", "data: [DONE]") and Ollama's one-JSON-object-per-line format.
        /// </summary>
        public static async Task<LlmStreamResult> ReadStreamAsync(
            HttpResponseMessage response,
            Action<string> onDelta,
            CancellationToken token)
        {
            var text = new StringBuilder();
            string reason = null;
            var serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };

            // The body read has no cancellation token in .NET 4.6: closing the response aborts it.
            using (token.Register(() =>
            {
                try { response.Dispose(); }
                catch (Exception ex) { Debug.WriteLine("LlmChatClient: dispose on cancel: " + ex.Message); }
            }))
            using (Stream stream = await response.Content.ReadAsStreamAsync())
            using (var reader = new StreamReader(stream, Encoding.UTF8))
            {
                while (true)
                {
                    string line;

                    try
                    {
                        line = await reader.ReadLineAsync();
                    }
                    catch (Exception) when (token.IsCancellationRequested)
                    {
                        throw new OperationCanceledException(token);
                    }

                    if (line == null) break;

                    line = line.Trim();

                    if (line.Length == 0 || line[0] == ':') continue; // blank / SSE comment

                    if (line.StartsWith("data:", StringComparison.Ordinal))
                    {
                        line = line.Substring(5).Trim();

                        if (line == "[DONE]") break;
                        if (line.Length == 0) continue;
                    }

                    Dictionary<string, object> root;

                    try
                    {
                        root = serializer.DeserializeObject(line) as Dictionary<string, object>;
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine("LlmChatClient: skipped a non-JSON stream line: " + ex.Message);
                        continue;
                    }

                    if (root == null) continue;

                    object error = Get(root, "error");

                    if (error != null)
                        throw new Exception(ExtractError(line));

                    string delta = null;
                    var choices = Get(root, "choices") as IList;

                    if (choices != null && choices.Count > 0)
                    {
                        var first = choices[0] as Dictionary<string, object>;
                        object content = Get(Get(first, "delta") as Dictionary<string, object>, "content");
                        object finish = Get(first, "finish_reason");

                        if (content != null) delta = content.ToString();
                        if (finish != null) reason = finish.ToString();
                    }
                    else
                    {
                        object content = Get(Get(root, "message") as Dictionary<string, object>, "content")
                                         ?? Get(root, "response");
                        object done = Get(root, "done_reason");

                        if (content != null) delta = content.ToString();
                        if (done != null) reason = done.ToString();
                    }

                    if (!string.IsNullOrEmpty(delta))
                    {
                        text.Append(delta);

                        if (onDelta != null) onDelta(delta);
                    }
                }
            }

            return new LlmStreamResult { Text = text.ToString(), DoneReason = reason };
        }

        /// <summary>
        /// Context size sent to Ollama. EVERY Ollama call must use the same value: when it changes
        /// between two calls (rewrite vs. answer) Ollama reloads the model, which is very slow.
        /// App.config "Llm.OllamaNumCtx" (default 16384).
        /// </summary>
        public static int OllamaNumCtx
        {
            get
            {
                int value;
                string raw = System.Configuration.ConfigurationManager.AppSettings["Llm.OllamaNumCtx"];
                return int.TryParse(raw, out value) && value >= 1024 ? value : 16384;
            }
        }

        /// <summary>Keeps the Ollama model loaded between questions. App.config "Llm.OllamaKeepAlive" (default 30m).</summary>
        public static string OllamaKeepAlive
        {
            get
            {
                string raw = System.Configuration.ConfigurationManager.AppSettings["Llm.OllamaKeepAlive"];
                return string.IsNullOrWhiteSpace(raw) ? "30m" : raw.Trim();
            }
        }

        private static int ReadMaxOutputTokens()
        {
            int value;
            string raw = System.Configuration.ConfigurationManager.AppSettings["Llm.MaxOutputTokens"];
            return int.TryParse(raw, out value) ? value : 4096;
        }

        private static HttpRequestMessage BuildRequest(
            LlmModelEntry model,
            IList<KeyValuePair<string, string>> messages,
            bool jsonOutput,
            bool stream)
        {
            var body = new Dictionary<string, object>
            {
                { "model", model.Model.Trim() },
                { "messages", ToMessageList(messages) },
                { "stream", stream }
            };

            // JSON mode: the prompt itself defines the JSON shape; this only makes the server
            // guarantee valid JSON (Ollama: format=json, OpenAI-style APIs: response_format).
            // Nothing is added to the prompt text.
            if (jsonOutput)
            {
                if (model.IsOllamaChatEndpoint)
                    body["format"] = "json";
                else
                    body["response_format"] = new Dictionary<string, object> { { "type", "json_object" } };
            }

            // Ollama: same context size and keep-alive as the answer call, so the model is not reloaded.
            if (model.IsOllamaChatEndpoint)
            {
                body["keep_alive"] = OllamaKeepAlive;
                body["options"] = new Dictionary<string, object>
                {
                    { "temperature", 0 },
                    { "num_ctx", OllamaNumCtx }
                };
            }

            // Cap the answer length for OpenAI-style APIs. Without it OpenRouter reserves the model's
            // full maximum output against the credits and can reject the call with 402.
            // App.config "Llm.MaxOutputTokens" (default 4096, 0 = do not send).
            if (!model.IsOllamaChatEndpoint)
            {
                int maxOut = ReadMaxOutputTokens();
                if (maxOut > 0) body["max_tokens"] = maxOut;
            }

            // The address is the complete endpoint, used exactly as the user typed it.
            var request = new HttpRequestMessage(HttpMethod.Post, model.Url.Trim());

            if (model.HasApiKey)
                request.Headers.Authorization =
                    new AuthenticationHeaderValue("Bearer", model.ApiKey.Trim());

            request.Content = new StringContent(Serialize(body), Encoding.UTF8, "application/json");

            return request;
        }

        private static async Task<string> SendAsync(
            LlmModelEntry model,
            IList<KeyValuePair<string, string>> messages,
            CancellationToken token,
            bool jsonOutput)
        {
            string label = model.DisplayName;

            using (HttpRequestMessage request = BuildRequest(model, messages, jsonOutput, false))
            using (HttpResponseMessage response = await Client.SendAsync(request, token))
            {
                string json = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception(label + " " + (int)response.StatusCode + ": " + ExtractError(json));

                var root = new JavaScriptSerializer { MaxJsonLength = int.MaxValue }
                    .DeserializeObject(json) as Dictionary<string, object>;

                object content = ExtractContent(root);

                if (content == null)
                    throw new Exception("پاسخ " + label + " متن نداشت: " + Shorten(json));

                return content.ToString();
            }
        }

        /// <summary>
        /// The answer text, whichever provider replied:
        ///   OpenAI-style: choices[0].message.content
        ///   Ollama chat : message.content
        ///   Ollama generate: response
        /// </summary>
        private static object ExtractContent(Dictionary<string, object> root)
        {
            var choices = Get(root, "choices") as IList;

            if (choices != null && choices.Count > 0)
            {
                var first = choices[0] as Dictionary<string, object>;
                object text = Get(Get(first, "message") as Dictionary<string, object>, "content");

                if (text != null) return text;
            }

            object content = Get(Get(root, "message") as Dictionary<string, object>, "content");

            return content ?? Get(root, "response");
        }

        private static List<Dictionary<string, object>> ToMessageList(
            IList<KeyValuePair<string, string>> messages)
        {
            return messages
                .Select(m => new Dictionary<string, object>
                {
                    { "role", m.Key },
                    { "content", m.Value ?? string.Empty }
                })
                .ToList();
        }

        private static string Serialize(object value)
        {
            return new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Serialize(value);
        }

        private static object Get(Dictionary<string, object> dictionary, string key)
        {
            object value;

            return dictionary != null && dictionary.TryGetValue(key, out value) ? value : null;
        }

        /// <summary>Readable error text from a JSON error body (never contains the API key).</summary>
        private static string ExtractError(string json)
        {
            try
            {
                var root = new JavaScriptSerializer().DeserializeObject(json) as Dictionary<string, object>;

                object error = Get(root, "error");
                var errorDictionary = error as Dictionary<string, object>;

                if (errorDictionary != null)
                {
                    object message = Get(errorDictionary, "message");

                    if (message != null) return Shorten(message.ToString());
                }

                if (error != null) return Shorten(error.ToString());
            }
            catch (Exception ex)
            {
                Debug.WriteLine("LlmChatClient: error body is not JSON: " + ex.Message);
            }

            return Shorten(json);
        }

        private static string Shorten(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return string.Empty;

            text = text.Trim();

            return text.Length > 300 ? text.Substring(0, 300) + "…" : text;
        }
    }
    public sealed class LlmStreamResult
    {
        public string Text { get; set; }

        /// <summary>"stop", "length", ... or null when the server did not say.</summary>
        public string DoneReason { get; set; }
    }

    /// <summary>
    /// The model answers with ONE JSON object ({"answer": "...", "message": {...}, ...}).
    /// This reads that JSON while it is still arriving and returns the text of the "answer"
    /// field decoded so far, so the screen can show it piece by piece. If the model does not
    /// answer with JSON, the raw text is returned instead. Half-received escapes are held back.
    /// </summary>
    public sealed class StreamingAnswerExtractor
    {
        private static readonly System.Text.RegularExpressions.Regex AnswerKey =
            new System.Text.RegularExpressions.Regex("\"answer\"\\s*:\\s*\"");

        private static readonly System.Text.RegularExpressions.Regex ContentKey =
            new System.Text.RegularExpressions.Regex("\"content\"\\s*:\\s*\"");

        private readonly StringBuilder _raw = new StringBuilder();

        private static readonly System.Text.RegularExpressions.Regex TitleKey =
            new System.Text.RegularExpressions.Regex("\"ChatTitle\"\\s*:\\s*\"");

        public string Current { get; private set; }

        // The "ChatTitle" value, available as soon as the model has finished writing it
        // (it comes before the answer in the JSON); null until then.
        public string ChatTitle { get; private set; }

        public StreamingAnswerExtractor()
        {
            Current = string.Empty;
        }

        public string Append(string delta)
        {
            if (!string.IsNullOrEmpty(delta)) _raw.Append(delta);

            Current = Extract(_raw.ToString());

            if (ChatTitle == null)
            {
                bool complete;
                string title = DecodeValueAfter(TitleKey, _raw.ToString(), out complete);

                if (complete && !string.IsNullOrWhiteSpace(title))
                    ChatTitle = title.Trim();
            }

            return Current;
        }

        private static string Extract(string raw)
        {
            string trimmed = raw.TrimStart();

            if (trimmed.Length == 0) return string.Empty;

            // Not JSON: show the text as it is.
            if (trimmed[0] != '{')
                return trimmed.Replace("**OUTPUT**", string.Empty);

            string answer = DecodeValueAfter(AnswerKey, raw);

            // A clarification question has an empty "answer"; its text is in message.content.
            if (string.IsNullOrEmpty(answer))
                answer = DecodeValueAfter(ContentKey, raw);

            return answer ?? string.Empty;
        }

        private static string DecodeValueAfter(System.Text.RegularExpressions.Regex key, string raw)
        {
            bool complete;

            return DecodeValueAfter(key, raw, out complete);
        }

        private static string DecodeValueAfter(
            System.Text.RegularExpressions.Regex key, string raw, out bool complete)
        {
            complete = false;

            System.Text.RegularExpressions.Match match = key.Match(raw);

            if (!match.Success) return string.Empty;

            var sb = new StringBuilder();
            int i = match.Index + match.Length;

            while (i < raw.Length)
            {
                char c = raw[i];

                if (c == '"') { complete = true; break; } // the value is complete

                if (c != '\\')
                {
                    sb.Append(c);
                    i++;
                    continue;
                }

                if (i + 1 >= raw.Length) break; // escape not complete yet

                char e = raw[i + 1];

                switch (e)
                {
                    case 'n': sb.Append('\n'); i += 2; break;
                    case 'r': sb.Append('\r'); i += 2; break;
                    case 't': sb.Append('\t'); i += 2; break;
                    case 'b': sb.Append('\b'); i += 2; break;
                    case 'f': sb.Append('\f'); i += 2; break;
                    case 'u':
                        if (i + 6 > raw.Length) return sb.ToString(); // \uXXXX not complete yet

                        int code;

                        if (int.TryParse(raw.Substring(i + 2, 4),
                                System.Globalization.NumberStyles.HexNumber,
                                System.Globalization.CultureInfo.InvariantCulture, out code))
                            sb.Append((char)code);

                        i += 6;
                        break;
                    default: sb.Append(e); i += 2; break; // \" \\ \/
                }
            }

            return sb.ToString();
        }
    }
}
