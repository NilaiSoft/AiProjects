using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace AiProjects
{
    /// <summary>
    /// A local MCP server (Model Context Protocol, JSON-RPC 2.0 over HTTP) that offers the tools of every
    /// enabled agent (<see cref="AgentHub"/>): today the alarm tools, tomorrow whatever agents are added.
    /// The chat of this program uses it, and so can any other MCP client (other agents, an HTTP bridge).
    /// It listens on the loopback address only (default http://127.0.0.1:8765/mcp), so other computers
    /// cannot reach it; requests with a browser Origin that is not local are refused.
    /// </summary>
    public static class McpServer
    {
        private static readonly object Sync = new object();
        private static HttpListener _listener;
        private static string _path = "/mcp";

        public static string LastError { get; private set; }

        public static bool IsRunning
        {
            get { lock (Sync) { return _listener != null && _listener.IsListening; } }
        }

        /// <summary>Starts (or stops) the server as the settings say. Safe to call many times.</summary>
        public static bool StartFromSettings()
        {
            if (LlmSettings.GetGeneralSetting("AlarmMcp", "1") == "0")
            {
                Stop();
                return false;
            }

            return Start(McpSettings.LoadUrl());
        }

        public static bool Start(string url)
        {
            lock (Sync)
            {
                LastError = null;

                Uri uri;

                if (!Uri.TryCreate(url, UriKind.Absolute, out uri) || uri.Scheme != Uri.UriSchemeHttp || !uri.IsLoopback)
                {
                    // An address of another machine: this program is only a client of it.
                    StopInternal();
                    LastError = "آدرس MCP محلی نیست؛ سرور داخلی راه‌اندازی نشد.";
                    return false;
                }

                string prefix = uri.Scheme + "://" + uri.Host + ":" + uri.Port + "/";
                string path = uri.AbsolutePath.TrimEnd('/');

                if (path.Length == 0) path = "/mcp";

                if (_listener != null && _listener.IsListening && _listener.Prefixes.Contains(prefix) && _path == path)
                    return true;

                StopInternal();

                try
                {
                    var listener = new HttpListener();
                    listener.Prefixes.Add(prefix);
                    listener.Start();

                    _listener = listener;
                    _path = path;

                    Task.Run(() => Loop(listener, path));

                    return true;
                }
                catch (Exception ex)
                {
                    LastError = "سرور MCP روی " + prefix + " راه‌اندازی نشد: " + ex.Message;
                    _listener = null;
                    return false;
                }
            }
        }

        public static void Stop()
        {
            lock (Sync) { StopInternal(); }
        }

        private static void StopInternal()
        {
            if (_listener == null) return;

            try { _listener.Close(); } catch (Exception) { }

            _listener = null;
        }

        private static async Task Loop(HttpListener listener, string path)
        {
            while (listener.IsListening)
            {
                HttpListenerContext context;

                try
                {
                    context = await listener.GetContextAsync();
                }
                catch (Exception)
                {
                    break; // the listener was closed
                }

                var captured = context;
                var ignored = Task.Run(() => Handle(captured, path));
            }
        }

        private static void Handle(HttpListenerContext context, string path)
        {
            try
            {
                HttpListenerRequest request = context.Request;
                HttpListenerResponse response = context.Response;

                // A web page in a browser must not be able to call the local server.
                string origin = request.Headers["Origin"];

                if (!string.IsNullOrEmpty(origin))
                {
                    Uri originUri;

                    if (!Uri.TryCreate(origin, UriKind.Absolute, out originUri) || !originUri.IsLoopback)
                    {
                        Send(response, 403, null);
                        return;
                    }
                }

                if (!string.Equals(request.Url.AbsolutePath.TrimEnd('/'), path, StringComparison.OrdinalIgnoreCase))
                {
                    Send(response, 404, null);
                    return;
                }

                if (request.HttpMethod == "DELETE")
                {
                    Send(response, 200, null);
                    return;
                }

                if (request.HttpMethod != "POST")
                {
                    response.AddHeader("Allow", "POST");
                    Send(response, 405, null);
                    return;
                }

                string body;

                using (var reader = new StreamReader(request.InputStream, Encoding.UTF8))
                    body = reader.ReadToEnd();

                string reply = Process(body);

                if (reply == null) Send(response, 202, null);
                else Send(response, 200, reply);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("McpServer.Handle failed: " + ex.Message);

                try { context.Response.Abort(); } catch (Exception) { }
            }
        }

        private static void Send(HttpListenerResponse response, int status, string json)
        {
            response.StatusCode = status;

            if (json != null)
            {
                byte[] bytes = Encoding.UTF8.GetBytes(json);

                response.ContentType = "application/json; charset=utf-8";
                response.ContentLength64 = bytes.Length;
                response.OutputStream.Write(bytes, 0, bytes.Length);
            }
            else
            {
                response.ContentLength64 = 0;
            }

            response.Close();
        }

        // ------------------------------------------------------------------
        // JSON-RPC
        // ------------------------------------------------------------------

        private static string Process(string body)
        {
            var serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };

            object parsed;

            try
            {
                parsed = serializer.DeserializeObject(body);
            }
            catch (Exception)
            {
                return serializer.Serialize(ErrorReply(null, -32700, "Parse error"));
            }

            var batch = parsed as object[];

            if (batch != null)
            {
                var replies = new List<object>();

                foreach (object item in batch)
                {
                    Dictionary<string, object> one = HandleOne(item as Dictionary<string, object>);
                    if (one != null) replies.Add(one);
                }

                return replies.Count == 0 ? null : serializer.Serialize(replies);
            }

            Dictionary<string, object> single = HandleOne(parsed as Dictionary<string, object>);

            return single == null ? null : serializer.Serialize(single);
        }

        /// <summary>The reply to one request; null for a notification (a message without id).</summary>
        private static Dictionary<string, object> HandleOne(Dictionary<string, object> request)
        {
            if (request == null) return ErrorReply(null, -32600, "Invalid Request");

            object id;
            bool hasId = request.TryGetValue("id", out id);

            object methodValue;
            request.TryGetValue("method", out methodValue);
            string method = Convert.ToString(methodValue) ?? string.Empty;

            object paramsValue;
            request.TryGetValue("params", out paramsValue);
            var parameters = paramsValue as Dictionary<string, object> ?? new Dictionary<string, object>();

            if (!hasId) return null; // notifications/initialized and the like

            switch (method)
            {
                case "initialize":
                {
                    object requested;
                    parameters.TryGetValue("protocolVersion", out requested);

                    string version = Convert.ToString(requested);

                    if (version != "2024-11-05" && version != "2025-03-26" && version != "2025-06-18")
                        version = "2025-03-26";

                    return ResultReply(id, new Dictionary<string, object>
                    {
                        { "protocolVersion", version },
                        { "capabilities", new Dictionary<string, object>
                            { { "tools", new Dictionary<string, object> { { "listChanged", false } } } } },
                        { "serverInfo", new Dictionary<string, object> { { "name", "AiProjects" }, { "version", "1.0" } } }
                    });
                }

                case "ping":
                    return ResultReply(id, new Dictionary<string, object>());

                case "tools/list":
                {
                    var tools = new List<object>();

                    foreach (AgentTool tool in AgentHub.Tools())
                    {
                        tools.Add(new Dictionary<string, object>
                        {
                            { "name", tool.Name },
                            { "description", tool.Description },
                            { "inputSchema", tool.InputSchema }
                        });
                    }

                    return ResultReply(id, new Dictionary<string, object> { { "tools", tools } });
                }

                case "tools/call":
                {
                    object name, arguments;
                    parameters.TryGetValue("name", out name);
                    parameters.TryGetValue("arguments", out arguments);

                    AgentToolResult result = AgentHub.CallTool(
                        Convert.ToString(name), arguments as Dictionary<string, object>);

                    var content = new List<object>
                    {
                        new Dictionary<string, object>
                        {
                            { "type", "text" },
                            { "text", result.Text },
                            { "annotations", new Dictionary<string, object> { { "audience", new[] { "assistant" } } } }
                        }
                    };

                    // A nicer text for the person (e.g. the numbered list), when it differs.
                    if (!string.IsNullOrEmpty(result.UserText) && result.UserText != result.Text)
                    {
                        content.Add(new Dictionary<string, object>
                        {
                            { "type", "text" },
                            { "text", result.UserText },
                            { "annotations", new Dictionary<string, object> { { "audience", new[] { "user" } } } }
                        });
                    }

                    return ResultReply(id, new Dictionary<string, object>
                    {
                        { "content", content },
                        { "isError", result.IsError }
                    });
                }

                default:
                    return ErrorReply(id, -32601, "Method not found: " + method);
            }
        }

        private static Dictionary<string, object> ResultReply(object id, object result)
        {
            return new Dictionary<string, object> { { "jsonrpc", "2.0" }, { "id", id }, { "result", result } };
        }

        private static Dictionary<string, object> ErrorReply(object id, int code, string message)
        {
            return new Dictionary<string, object>
            {
                { "jsonrpc", "2.0" },
                { "id", id },
                { "error", new Dictionary<string, object> { { "code", code }, { "message", message } } }
            };
        }
    }
}
