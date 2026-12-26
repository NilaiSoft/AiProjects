using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace AiProjects
{
    /// <summary>Address of the MCP server used by the chat (the program's own server by default).</summary>
    public static class McpSettings
    {
        public const string DefaultUrl = "http://127.0.0.1:8765/mcp";

        public static string LoadUrl()
        {
            string url = (LlmSettings.GetGeneralSetting("McpUrl", DefaultUrl) ?? string.Empty).Trim();

            return url.Length == 0 ? DefaultUrl : url;
        }
    }

    public sealed class McpToolInfo
    {
        public string Name;
        public string Description;
        public object InputSchema;
    }

    public sealed class McpToolResult
    {
        /// <summary>Text for the model (and for any client).</summary>
        public string Text = string.Empty;

        /// <summary>Text meant for the person (content blocks with audience "user"); Text when there is none.</summary>
        public string UserText = string.Empty;

        public bool IsError;
    }

    /// <summary>
    /// A small MCP client (Model Context Protocol, JSON-RPC 2.0 over HTTP "streamable" transport):
    /// initialize, tools/list and tools/call. It talks to the program's own alarm server or to any
    /// other MCP server whose address is typed in the settings.
    /// </summary>
    public sealed class McpClient
    {
        // The local server must never go through a proxy.
        private static readonly HttpClient LocalHttp = new HttpClient(new HttpClientHandler { UseProxy = false })
        {
            Timeout = System.Threading.Timeout.InfiniteTimeSpan
        };

        private static readonly HttpClient RemoteHttp = new HttpClient
        {
            Timeout = System.Threading.Timeout.InfiniteTimeSpan
        };

        private readonly string _url;
        private readonly HttpClient _http;
        private string _sessionId;
        private string _protocol;
        private int _nextId = 1;

        public McpClient(string url)
        {
            _url = (url ?? string.Empty).Trim();
            _http = IsLoopback(_url) ? LocalHttp : RemoteHttp;
        }

        public static bool IsLoopback(string url)
        {
            Uri uri;

            return Uri.TryCreate(url, UriKind.Absolute, out uri) && uri.IsLoopback;
        }

        public async Task ConnectAsync(CancellationToken token)
        {
            var parameters = new Dictionary<string, object>
            {
                { "protocolVersion", "2025-03-26" },
                { "capabilities", new Dictionary<string, object>() },
                { "clientInfo", new Dictionary<string, object> { { "name", "AiProjects" }, { "version", "1.0" } } }
            };

            Dictionary<string, object> result = await RequestAsync("initialize", parameters, token);

            object version;

            if (result != null && result.TryGetValue("protocolVersion", out version))
                _protocol = Convert.ToString(version);

            await NotifyAsync("notifications/initialized", token);
        }

        public async Task<List<McpToolInfo>> ListToolsAsync(CancellationToken token)
        {
            var tools = new List<McpToolInfo>();

            Dictionary<string, object> result = await RequestAsync("tools/list", new Dictionary<string, object>(), token);

            object list;

            if (result == null || !result.TryGetValue("tools", out list)) return tools;

            var items = list as System.Collections.IEnumerable;

            if (items == null) return tools;

            foreach (object item in items)
            {
                var tool = item as Dictionary<string, object>;

                if (tool == null) continue;

                object name, description, schema;
                tool.TryGetValue("name", out name);
                tool.TryGetValue("description", out description);
                tool.TryGetValue("inputSchema", out schema);

                if (name == null) continue;

                tools.Add(new McpToolInfo
                {
                    Name = Convert.ToString(name),
                    Description = Convert.ToString(description) ?? string.Empty,
                    InputSchema = schema ?? new Dictionary<string, object> { { "type", "object" }, { "properties", new Dictionary<string, object>() } }
                });
            }

            return tools;
        }

        public async Task<McpToolResult> CallToolAsync(
            string name, Dictionary<string, object> arguments, CancellationToken token)
        {
            var parameters = new Dictionary<string, object>
            {
                { "name", name },
                { "arguments", arguments ?? new Dictionary<string, object>() }
            };

            Dictionary<string, object> result = await RequestAsync("tools/call", parameters, token);

            var output = new McpToolResult();

            if (result == null) return output;

            object isError;
            if (result.TryGetValue("isError", out isError))
                output.IsError = string.Equals(Convert.ToString(isError), "true", StringComparison.OrdinalIgnoreCase);

            var forModel = new StringBuilder();
            var forUser = new StringBuilder();

            object content;
            var blocks = result.TryGetValue("content", out content) ? content as System.Collections.IEnumerable : null;

            if (blocks != null)
            {
                foreach (object block in blocks)
                {
                    var dict = block as Dictionary<string, object>;
                    object type, text;

                    if (dict == null || !dict.TryGetValue("type", out type) || Convert.ToString(type) != "text") continue;
                    if (!dict.TryGetValue("text", out text)) continue;

                    bool user = false, assistant = false;
                    object annotations;

                    if (dict.TryGetValue("annotations", out annotations))
                    {
                        object audience;
                        var ann = annotations as Dictionary<string, object>;
                        var list = ann != null && ann.TryGetValue("audience", out audience)
                            ? audience as System.Collections.IEnumerable : null;

                        if (list != null)
                        {
                            foreach (object a in list)
                            {
                                if (Convert.ToString(a) == "user") user = true;
                                if (Convert.ToString(a) == "assistant") assistant = true;
                            }
                        }
                    }

                    string value = Convert.ToString(text) ?? string.Empty;

                    if (user && !assistant)
                    {
                        if (forUser.Length > 0) forUser.AppendLine();
                        forUser.Append(value);
                    }
                    else
                    {
                        if (forModel.Length > 0) forModel.AppendLine();
                        forModel.Append(value);
                    }
                }
            }

            output.Text = forModel.ToString();
            output.UserText = forUser.Length > 0 ? forUser.ToString() : output.Text;

            return output;
        }

        // ------------------------------------------------------------------

        private async Task<Dictionary<string, object>> RequestAsync(
            string method, Dictionary<string, object> parameters, CancellationToken token)
        {
            int id = _nextId++;

            var body = new Dictionary<string, object>
            {
                { "jsonrpc", "2.0" },
                { "id", id },
                { "method", method },
                { "params", parameters }
            };

            using (HttpRequestMessage request = BuildRequest(body))
            using (HttpResponseMessage response = await _http.SendAsync(request, token))
            {
                IEnumerable<string> session;

                if (response.Headers.TryGetValues("Mcp-Session-Id", out session))
                {
                    foreach (string s in session) { _sessionId = s; break; }
                }

                string text = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception("MCP " + (int)response.StatusCode + ": " + Shorten(text));

                string mediaType = response.Content.Headers.ContentType != null
                    ? response.Content.Headers.ContentType.MediaType : string.Empty;

                return ReadResult(text, mediaType, id);
            }
        }

        private async Task NotifyAsync(string method, CancellationToken token)
        {
            var body = new Dictionary<string, object>
            {
                { "jsonrpc", "2.0" },
                { "method", method }
            };

            using (HttpRequestMessage request = BuildRequest(body))
            using (HttpResponseMessage response = await _http.SendAsync(request, token))
            {
                // 202 Accepted is the normal answer; nothing to read.
                if (!response.IsSuccessStatusCode)
                    throw new Exception("MCP " + (int)response.StatusCode + ": " + Shorten(await response.Content.ReadAsStringAsync()));
            }
        }

        private HttpRequestMessage BuildRequest(Dictionary<string, object> body)
        {
            var request = new HttpRequestMessage(HttpMethod.Post, _url);

            request.Headers.TryAddWithoutValidation("Accept", "application/json, text/event-stream");

            if (!string.IsNullOrEmpty(_sessionId))
                request.Headers.TryAddWithoutValidation("Mcp-Session-Id", _sessionId);

            if (!string.IsNullOrEmpty(_protocol))
                request.Headers.TryAddWithoutValidation("MCP-Protocol-Version", _protocol);

            request.Content = new StringContent(
                new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Serialize(body),
                Encoding.UTF8, "application/json");

            return request;
        }

        /// <summary>The "result" of the reply with this id; the reply may be plain JSON or an event stream.</summary>
        private static Dictionary<string, object> ReadResult(string text, string mediaType, int id)
        {
            var candidates = new List<string>();

            if (mediaType != null && mediaType.IndexOf("event-stream", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                foreach (string line in text.Split('\n'))
                {
                    string trimmed = line.Trim();

                    if (trimmed.StartsWith("data:", StringComparison.Ordinal))
                        candidates.Add(trimmed.Substring(5).Trim());
                }
            }
            else
            {
                candidates.Add(text);
            }

            var serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };

            foreach (string json in candidates)
            {
                Dictionary<string, object> root;

                try
                {
                    root = serializer.DeserializeObject(json) as Dictionary<string, object>;
                }
                catch (Exception)
                {
                    continue;
                }

                if (root == null) continue;

                object replyId;
                if (root.TryGetValue("id", out replyId) && Convert.ToString(replyId) != id.ToString()) continue;

                object error;
                if (root.TryGetValue("error", out error))
                {
                    var errorDictionary = error as Dictionary<string, object>;
                    object message;

                    throw new Exception("MCP: " + (errorDictionary != null && errorDictionary.TryGetValue("message", out message)
                        ? Convert.ToString(message) : Shorten(Convert.ToString(error))));
                }

                object result;
                if (root.TryGetValue("result", out result))
                    return result as Dictionary<string, object> ?? new Dictionary<string, object>();
            }

            throw new Exception("پاسخ MCP قابل فهم نبود: " + Shorten(text));
        }

        private static string Shorten(string text)
        {
            text = (text ?? string.Empty).Trim();

            return text.Length > 300 ? text.Substring(0, 300) + "…" : text;
        }
    }
}
