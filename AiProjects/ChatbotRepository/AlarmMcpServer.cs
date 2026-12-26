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
    /// A local MCP server (Model Context Protocol, JSON-RPC 2.0 over HTTP) that offers the alarm tools:
    /// set_alarm, list_alarms, cancel_alarm, postpone_alarm. The chat of this program uses it, and so can
    /// any other MCP client (Claude Desktop through an HTTP bridge, other agents).
    /// It listens on the loopback address only (default http://127.0.0.1:8765/mcp), so other computers
    /// cannot reach it; requests with a browser Origin that is not local are refused.
    /// </summary>
    public static class AlarmMcpServer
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
                System.Diagnostics.Debug.WriteLine("AlarmMcpServer.Handle failed: " + ex.Message);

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
                        { "serverInfo", new Dictionary<string, object> { { "name", "AiProjects-Alarm" }, { "version", "1.0" } } }
                    });
                }

                case "ping":
                    return ResultReply(id, new Dictionary<string, object>());

                case "tools/list":
                    return ResultReply(id, new Dictionary<string, object> { { "tools", AlarmTools.Definitions() } });

                case "tools/call":
                {
                    object name, arguments;
                    parameters.TryGetValue("name", out name);
                    parameters.TryGetValue("arguments", out arguments);

                    AlarmToolResult result = AlarmTools.Call(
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

    public sealed class AlarmToolResult
    {
        public string Text = string.Empty;
        public string UserText = string.Empty;
        public bool IsError;
    }

    /// <summary>The alarm tools. They work with absolute times; the language model only has to fill the fields.</summary>
    public static class AlarmTools
    {
        public static List<object> Definitions()
        {
            return new List<object>
            {
                Tool("set_alarm",
                    "Create an alarm / reminder that rings on this computer. Give either in_minutes (relative) or time with an optional date.",
                    Props(
                        "title", Prop("string", "Short title of the alarm, e.g. the meeting or the task. Omit if the user gave none."),
                        "in_minutes", Prop("number", "Ring this many minutes from now (e.g. 90 for an hour and a half)."),
                        "date", Prop("string", "Gregorian date yyyy-MM-dd. Omit for the next occurrence of the time."),
                        "jalali_date", Prop("string", "Jalali (Persian) date yyyy/MM/dd exactly as the user said it, e.g. 1405/10/05. Do not convert it yourself."),
                        "time", Prop("string", "24-hour time HH:mm, e.g. 20:30 for 8:30 pm.")),
                    null),

                Tool("list_alarms",
                    "List the user's alarms with their id and state (waiting, or already rang in the last 12 hours).",
                    Props(),
                    null),

                Tool("cancel_alarm",
                    "Cancel a waiting alarm by its id (get the id from list_alarms). Use all=true only when the user asks to cancel all of them.",
                    Props(
                        "id", Prop("number", "Id of the alarm to cancel."),
                        "all", Prop("boolean", "Cancel every waiting alarm.")),
                    null),

                Tool("postpone_alarm",
                    "Move an alarm (waiting, or one that just rang) to another time, by id. Either shift it with shift_minutes, or give a new time (with an optional date).",
                    Props(
                        "id", Prop("number", "Id of the alarm to move."),
                        "shift_minutes", Prop("number", "Positive = later, negative = earlier (a quarter of an hour = 15, half an hour = 30)."),
                        "date", Prop("string", "New Gregorian date yyyy-MM-dd."),
                        "jalali_date", Prop("string", "New Jalali date yyyy/MM/dd exactly as the user said it."),
                        "time", Prop("string", "New time, 24-hour HH:mm.")),
                    new[] { "id" })
            };
        }

        private static Dictionary<string, object> Tool(
            string name, string description, Dictionary<string, object> properties, string[] required)
        {
            var schema = new Dictionary<string, object> { { "type", "object" }, { "properties", properties } };

            if (required != null) schema["required"] = required;

            return new Dictionary<string, object>
            {
                { "name", name },
                { "description", description },
                { "inputSchema", schema }
            };
        }

        private static Dictionary<string, object> Props(params object[] nameAndSchema)
        {
            var result = new Dictionary<string, object>();

            for (int i = 0; i + 1 < nameAndSchema.Length; i += 2)
                result[(string)nameAndSchema[i]] = nameAndSchema[i + 1];

            return result;
        }

        private static Dictionary<string, object> Prop(string type, string description)
        {
            return new Dictionary<string, object> { { "type", type }, { "description", description } };
        }

        public static AlarmToolResult Call(string name, Dictionary<string, object> args)
        {
            if (args == null) args = new Dictionary<string, object>();

            try
            {
                switch (name)
                {
                    case "set_alarm": return Set(args);
                    case "list_alarms": return ListAlarms();
                    case "cancel_alarm": return Cancel(args);
                    case "postpone_alarm": return Postpone(args);
                }
            }
            catch (Exception ex)
            {
                return Fail("Error: " + ex.Message);
            }

            return Fail("Unknown tool: " + name);
        }

        // ------------------------------------------------------------------

        private static AlarmToolResult Set(Dictionary<string, object> args)
        {
            DateTime now = DateTime.Now;
            DateTime due;
            string error;

            if (!ResolveTime(args, now, true, out due, out error)) return Fail(error);

            if (due <= now) return Fail("That time is in the past (now is " + Iso(now) + "). Give a future time.");
            if (due > now.AddYears(2)) return Fail("Too far away: the limit is two years.");

            string title = (Str(args, "title") ?? string.Empty).Trim();
            if (title.Length < 2) title = "آلارم";

            AlarmStore.Add(due, title);

            int position = AlarmStore.GetPending().FindIndex(a => a.DueAt == due && a.Message == title) + 1;

            var sb = new StringBuilder();
            sb.AppendLine("✅ آلارم تنظیم شد.");
            sb.AppendLine();
            sb.AppendLine("🕒 " + AlarmAgent.DescribeTime(due));
            sb.AppendLine("⏳ " + AlarmAgent.DescribeRemaining(due - now));
            sb.AppendLine("📝 عنوان: " + title);
            sb.AppendLine();
            sb.Append("(شمارهٔ آلارم: " + Math.Max(1, position) + ")");

            return Ok(sb.ToString());
        }

        private static AlarmToolResult ListAlarms()
        {
            DateTime now = DateTime.Now;

            List<AlarmEntry> pending = AlarmStore.GetPending();
            List<AlarmEntry> recent = AlarmStore.GetRecentFired(now.AddHours(-12));

            var sb = new StringBuilder();
            sb.AppendLine("Now: " + Iso(now) + " (" + now.DayOfWeek + ")");

            if (pending.Count + recent.Count == 0)
                sb.AppendLine("(no alarms)");

            foreach (AlarmEntry a in pending)
                sb.AppendLine("id=" + a.Id + " | waiting | " + Iso(a.DueAt) + " | " + a.Message);

            foreach (AlarmEntry a in recent)
                sb.AppendLine("id=" + a.Id + " | already rang | " + Iso(a.DueAt) + " | " + a.Message);

            return new AlarmToolResult
            {
                Text = sb.ToString().TrimEnd(),
                UserText = AlarmAgent.ListText()
            };
        }

        private static AlarmToolResult Cancel(Dictionary<string, object> args)
        {
            List<AlarmEntry> pending = AlarmStore.GetPending();

            if (Bool(args, "all"))
            {
                if (pending.Count == 0) return Ok("⏰ آلارم فعالی برای لغو وجود ندارد.");

                return Ok("🗑 " + AlarmStore.CancelAll() + " آلارم لغو شد.");
            }

            long id;

            if (!Long(args, "id", out id)) return Fail("id is required (see list_alarms).");

            AlarmEntry entry = pending.FirstOrDefault(a => a.Id == id);

            if (entry == null) return Fail("No waiting alarm has id " + id + ". Call list_alarms.");

            AlarmStore.SetStatus(entry.Id, AlarmStore.Cancelled);

            return Ok("🗑 لغو شد: «" + entry.Message + "»  —  " + AlarmAgent.DescribeTime(entry.DueAt));
        }

        private static AlarmToolResult Postpone(Dictionary<string, object> args)
        {
            DateTime now = DateTime.Now;

            long id;

            if (!Long(args, "id", out id)) return Fail("id is required (see list_alarms).");

            AlarmEntry entry = AlarmStore.GetPending().FirstOrDefault(a => a.Id == id)
                ?? AlarmStore.GetRecentFired(now.AddHours(-12)).FirstOrDefault(a => a.Id == id);

            if (entry == null) return Fail("No movable alarm has id " + id + ". Call list_alarms.");

            DateTime newDue;
            double shift;

            if (Number(args, "shift_minutes", out shift) && Math.Abs(shift) >= 0.5)
            {
                // A waiting alarm moves from its own time; one that already rang moves from now.
                DateTime from = entry.Status == AlarmStore.Pending ? entry.DueAt : now;
                newDue = from.AddMinutes(shift);
            }
            else
            {
                string error;

                if (!ResolveTime(args, now, true, out newDue, out error))
                    return Fail("Give shift_minutes, or a new time. " + error);
            }

            if (newDue <= now.AddSeconds(5))
                return Fail("The new time (" + Iso(newDue) + ") is in the past (now is " + Iso(now) + ").");

            DateTime old = entry.DueAt;

            AlarmStore.Reschedule(entry.Id, newDue);

            return Ok("⏩ آلارم «" + entry.Message + "» جابه‌جا شد.\r\n" +
                "قبلی: " + AlarmAgent.DescribeTime(old) + "\r\n" +
                "جدید: " + AlarmAgent.DescribeTime(newDue) + "\r\n" +
                "⏳ " + AlarmAgent.DescribeRemaining(newDue - now));
        }

        // ------------------------------------------------------------------
        // Time and argument helpers
        // ------------------------------------------------------------------

        private static bool ResolveTime(
            Dictionary<string, object> args, DateTime now, bool timeRequired, out DateTime due, out string error)
        {
            due = DateTime.MinValue;
            error = null;

            double minutes;

            if (Number(args, "in_minutes", out minutes) && minutes > 0)
            {
                DateTime target = now.AddMinutes(minutes);
                due = new DateTime(target.Year, target.Month, target.Day, target.Hour, target.Minute, target.Second);
                return true;
            }

            string timeText = AlarmTimeParser.Normalize(Str(args, "time") ?? string.Empty);
            Match tm = Regex.Match(timeText, "(\\d{1,2})\\s*[:.٫]\\s*(\\d{2})");

            if (!tm.Success)
            {
                Match hourOnly = Regex.Match(timeText, "^\\s*(\\d{1,2})\\s*$");

                if (hourOnly.Success) tm = hourOnly;
            }

            if (!tm.Success)
            {
                error = "time (HH:mm) or in_minutes is required.";
                return false;
            }

            int hour = int.Parse(tm.Groups[1].Value, CultureInfo.InvariantCulture);
            int minute = tm.Groups.Count > 2 && tm.Groups[2].Success
                ? int.Parse(tm.Groups[2].Value, CultureInfo.InvariantCulture) : 0;

            if (hour > 23 || minute > 59)
            {
                error = "time must be 00:00 - 23:59.";
                return false;
            }

            DateTime day;

            string jalali = AlarmTimeParser.Normalize(Str(args, "jalali_date") ?? string.Empty);
            string gregorian = AlarmTimeParser.Normalize(Str(args, "date") ?? string.Empty);

            if (jalali.Trim().Length > 0)
            {
                Match jm = Regex.Match(jalali, "(\\d{4})\\s*[/\\-.]\\s*(\\d{1,2})\\s*[/\\-.]\\s*(\\d{1,2})");

                if (!jm.Success)
                {
                    error = "jalali_date must look like 1405/10/05.";
                    return false;
                }

                try
                {
                    day = new PersianCalendar().ToDateTime(
                        int.Parse(jm.Groups[1].Value, CultureInfo.InvariantCulture),
                        int.Parse(jm.Groups[2].Value, CultureInfo.InvariantCulture),
                        int.Parse(jm.Groups[3].Value, CultureInfo.InvariantCulture), 0, 0, 0, 0);
                }
                catch (Exception)
                {
                    error = "jalali_date is not a real date.";
                    return false;
                }
            }
            else if (gregorian.Trim().Length > 0)
            {
                if (!DateTime.TryParseExact(gregorian.Trim().Replace('/', '-'), new[] { "yyyy-MM-dd", "yyyy-M-d" },
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out day))
                {
                    error = "date must look like 2026-12-31.";
                    return false;
                }
            }
            else
            {
                // No date: the next time this clock time comes.
                day = now.Date;

                if (day.AddHours(hour).AddMinutes(minute) <= now.AddSeconds(5)) day = day.AddDays(1);
            }

            due = day.Date.AddHours(hour).AddMinutes(minute);

            return true;
        }

        private static string Iso(DateTime value)
        {
            return value.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        }

        private static string Str(Dictionary<string, object> args, string key)
        {
            object value;

            return args.TryGetValue(key, out value) && value != null ? Convert.ToString(value, CultureInfo.InvariantCulture) : null;
        }

        private static bool Number(Dictionary<string, object> args, string key, out double result)
        {
            result = 0;

            string text = Str(args, key);

            return text != null && double.TryParse(
                AlarmTimeParser.Normalize(text), NumberStyles.Float, CultureInfo.InvariantCulture, out result);
        }

        private static bool Long(Dictionary<string, object> args, string key, out long result)
        {
            double number;
            result = 0;

            if (!Number(args, key, out number)) return false;

            result = (long)number;

            return true;
        }

        private static bool Bool(Dictionary<string, object> args, string key)
        {
            return string.Equals(Str(args, key), "true", StringComparison.OrdinalIgnoreCase);
        }

        private static AlarmToolResult Ok(string text)
        {
            return new AlarmToolResult { Text = text, UserText = text };
        }

        private static AlarmToolResult Fail(string text)
        {
            return new AlarmToolResult { Text = text, UserText = text, IsError = true };
        }
    }
}
