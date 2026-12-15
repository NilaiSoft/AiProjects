using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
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

        private static async Task<string> SendAsync(
            LlmModelEntry model,
            IList<KeyValuePair<string, string>> messages,
            CancellationToken token,
            bool jsonOutput)
        {
            var body = new Dictionary<string, object>
            {
                { "model", model.Model.Trim() },
                { "messages", ToMessageList(messages) },
                { "stream", false }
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

            // The address is the complete endpoint, used exactly as the user typed it.
            string url = model.Url.Trim();

            string label = model.DisplayName;

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                if (model.HasApiKey)
                    request.Headers.Authorization =
                        new AuthenticationHeaderValue("Bearer", model.ApiKey.Trim());

                request.Content = new StringContent(Serialize(body), Encoding.UTF8, "application/json");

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
}
