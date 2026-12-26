using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace AiProjects
{
    /// <summary>
    /// One chat call with tools (function calling), for OpenAI-style APIs and Ollama /api/chat.
    /// It is separate from <see cref="LlmChatClient"/>, which is not changed. The API key, when present,
    /// is sent only as the Bearer token of the request and is never logged.
    /// </summary>
    public static class LlmToolClient
    {
        private static readonly HttpClient Client = new HttpClient
        {
            Timeout = System.Threading.Timeout.InfiniteTimeSpan
        };

        /// <param name="messages">Complete message objects (role, content, tool_calls, tool_call_id ...).</param>
        /// <param name="tools">Tools in the OpenAI format: {"type":"function","function":{name, description, parameters}}.</param>
        /// <returns>The assistant message (content and, when the model wants a tool, tool_calls).</returns>
        public static async Task<Dictionary<string, object>> ChatAsync(
            LlmModelEntry model,
            IList<Dictionary<string, object>> messages,
            IList<Dictionary<string, object>> tools,
            int timeoutSeconds)
        {
            if (model == null) throw new ArgumentNullException("model");

            string problem = model.Validate();

            if (problem != null) throw new InvalidOperationException(problem);

            var body = new Dictionary<string, object>
            {
                { "model", model.Model.Trim() },
                { "messages", messages },
                { "tools", tools },
                { "stream", false }
            };

            using (var cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSeconds)))
            using (var request = new HttpRequestMessage(HttpMethod.Post, model.Url.Trim()))
            {
                if (model.HasApiKey)
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", model.ApiKey.Trim());

                request.Content = new StringContent(
                    new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Serialize(body),
                    Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Client.SendAsync(request, cts.Token))
                {
                    string json = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                        throw new Exception(model.DisplayName + " " + (int)response.StatusCode + ": " + Shorten(json));

                    var root = new JavaScriptSerializer { MaxJsonLength = int.MaxValue }
                        .DeserializeObject(json) as Dictionary<string, object>;

                    object value;

                    // OpenAI-style: choices[0].message
                    if (root != null && root.TryGetValue("choices", out value))
                    {
                        var choices = value as IList;

                        if (choices != null && choices.Count > 0)
                        {
                            var first = choices[0] as Dictionary<string, object>;
                            object message;

                            if (first != null && first.TryGetValue("message", out message))
                            {
                                var dictionary = message as Dictionary<string, object>;
                                if (dictionary != null) return dictionary;
                            }
                        }
                    }

                    // Ollama chat: message
                    if (root != null && root.TryGetValue("message", out value))
                    {
                        var dictionary = value as Dictionary<string, object>;
                        if (dictionary != null) return dictionary;
                    }

                    throw new Exception("پاسخ " + model.DisplayName + " پیام نداشت: " + Shorten(json));
                }
            }
        }

        private static string Shorten(string text)
        {
            text = (text ?? string.Empty).Trim();

            return text.Length > 300 ? text.Substring(0, 300) + "…" : text;
        }
    }
}
