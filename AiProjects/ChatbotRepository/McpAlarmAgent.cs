using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace AiProjects
{
    public enum McpOutcomeKind
    {
        /// <summary>The MCP way did not work (server down, model without tool support ...): use the rules.</summary>
        Failed,

        /// <summary>The model called no tool: the message is not about alarms.</summary>
        NotAlarm,

        Handled
    }

    public sealed class McpOutcome
    {
        public McpOutcomeKind Kind { get; set; }
        public string Reply { get; set; }
        public string Error { get; set; }

        public McpOutcome()
        {
            Reply = string.Empty;
            Error = string.Empty;
        }
    }

    /// <summary>
    /// Understands any wording about alarms: the language model gets the tools of an MCP server (by default
    /// the program's own alarm server) and decides which tool to call and with what. The code only carries
    /// out the calls. The text shown to the person is the tools' own answer, never the model's claim.
    /// </summary>
    public static class McpAlarmAgent
    {
        private const int MaxSteps = 5;

        public static async Task<McpOutcome> RunAsync(string text, LlmModelEntry model)
        {
            try
            {
                string url = McpSettings.LoadUrl();

                // Our own server must be up (it is started with the program; this is a safety net).
                if (McpClient.IsLoopback(url) && !AlarmMcpServer.IsRunning)
                    AlarmMcpServer.StartFromSettings();

                using (var cts = new CancellationTokenSource(TimeSpan.FromSeconds(180)))
                {
                    var client = new McpClient(url);

                    await client.ConnectAsync(cts.Token);

                    List<McpToolInfo> tools = await client.ListToolsAsync(cts.Token);

                    if (tools.Count == 0)
                        return Failed("سرور MCP ابزاری ندارد.");

                    List<Dictionary<string, object>> toolDefinitions = tools.Select(ToModelTool).ToList();

                    var messages = new List<Dictionary<string, object>>
                    {
                        Message("system", SystemPrompt(DateTime.Now)),
                        Message("user", text)
                    };

                    var actions = new List<string>();
                    string lastListText = null;
                    string finalText = null;
                    bool anyTool = false;

                    for (int step = 0; step < MaxSteps; step++)
                    {
                        Dictionary<string, object> reply =
                            await LlmToolClient.ChatAsync(model, messages, toolDefinitions, 90);

                        IList calls = Get(reply, "tool_calls") as IList;
                        string content = Convert.ToString(Get(reply, "content")) ?? string.Empty;

                        if (calls == null || calls.Count == 0)
                        {
                            finalText = content.Trim();
                            break;
                        }

                        anyTool = true;

                        messages.Add(new Dictionary<string, object>
                        {
                            { "role", "assistant" },
                            { "content", content },
                            { "tool_calls", calls }
                        });

                        foreach (object item in calls)
                        {
                            var call = item as Dictionary<string, object>;
                            var function = Get(call, "function") as Dictionary<string, object>;
                            string name = Convert.ToString(Get(function, "name")) ?? string.Empty;
                            Dictionary<string, object> arguments = ReadArguments(Get(function, "arguments"));

                            string forModel;
                            string forUser = null;
                            bool isError = false;

                            if (name == "cancel_alarm" && IsTrue(arguments, "all") &&
                                AlarmTimeParser.CancelTarget(text) != -1)
                            {
                                // Only the person can ask for "all"; the model's word is not enough.
                                forModel = "Refused: the user did not ask to cancel all alarms. Use the id of the alarm they mean.";
                                isError = true;
                            }
                            else
                            {
                                try
                                {
                                    McpToolResult result = await client.CallToolAsync(name, arguments, cts.Token);
                                    forModel = result.Text;
                                    forUser = result.UserText;
                                    isError = result.IsError;
                                }
                                catch (Exception ex)
                                {
                                    forModel = "Tool failed: " + ex.Message;
                                    isError = true;
                                }
                            }

                            if (!isError)
                            {
                                if (name == "list_alarms") lastListText = forUser;
                                else if (!string.IsNullOrWhiteSpace(forUser)) actions.Add(forUser);
                            }

                            var toolMessage = new Dictionary<string, object>
                            {
                                { "role", "tool" },
                                { "content", forModel ?? string.Empty }
                            };

                            object callId = Get(call, "id");
                            if (callId != null) toolMessage["tool_call_id"] = Convert.ToString(callId);
                            if (model.IsOllamaChatEndpoint) toolMessage["tool_name"] = name;

                            messages.Add(toolMessage);
                        }
                    }

                    bool none = string.Equals(finalText, "NONE", StringComparison.OrdinalIgnoreCase) ||
                                (finalText != null && finalText.Trim('.', ' ', '"').Equals("NONE", StringComparison.OrdinalIgnoreCase));

                    if (!anyTool)
                        return new McpOutcome { Kind = McpOutcomeKind.NotAlarm };

                    // What really happened, in the tools' own words.
                    if (actions.Count > 0)
                        return Handled(string.Join("\r\n\r\n", actions));

                    // The model asks which alarm is meant, or explains why nothing was done.
                    if (!string.IsNullOrEmpty(finalText) && !none)
                        return Handled(finalText);

                    if (!string.IsNullOrEmpty(lastListText))
                        return Handled(lastListText);

                    return Failed("مدل نتیجه‌ای نداد.");
                }
            }
            catch (Exception ex)
            {
                return Failed(ex.Message);
            }
        }

        private static string SystemPrompt(DateTime now)
        {
            return
                "You are the alarm assistant of a chat program. The user writes Persian (or English), in any wording. " +
                "You manage the user's alarms and reminders ONLY through the provided tools. " +
                "Current local date and time: " + now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) +
                " (" + now.DayOfWeek + "). In the Persian (Jalali) calendar today is " + now.ToPersianDateTime() + ". " +
                "Rules: " +
                "(1) To create an alarm or reminder call set_alarm. Put what it is for in title. For \"in 20 minutes\" or \"in 2 hours\" use in_minutes. " +
                "For a clock time use time in 24-hour HH:mm (use the part of the day the user said: صبح = morning, عصر/شب = pm; " +
                "with no part of day pick the next upcoming one). Give date (Gregorian yyyy-MM-dd) or jalali_date (yyyy/MM/dd, exactly as the user wrote it, never convert it yourself) only when the user named a day; " +
                "words like فردا / پس‌فردا / next Saturday: compute the Gregorian date from the current date. " +
                "(2) To cancel or move an alarm the user names or describes, first call list_alarms, find the id by title, meaning or time, then call cancel_alarm or postpone_alarm with that id. " +
                "Use all=true only if the user says all of them. " +
                "(3) postpone_alarm: shift_minutes for \"X later / earlier\" (positive = later; ربع = 15, نیم ساعت = 30), or a new time with time / date / jalali_date. " +
                "(4) If you cannot tell which alarm is meant, do not guess: ask one short question in Persian. " +
                "(5) If the message has nothing to do with alarms or reminders (for example a question about documents), call no tool and answer with the single word NONE. " +
                "(6) Never say that you did something without calling the tool. After the tools finish, reply with one short Persian sentence.";
        }

        private static Dictionary<string, object> ToModelTool(McpToolInfo tool)
        {
            return new Dictionary<string, object>
            {
                { "type", "function" },
                { "function", new Dictionary<string, object>
                    {
                        { "name", tool.Name },
                        { "description", tool.Description },
                        { "parameters", tool.InputSchema }
                    }
                }
            };
        }

        private static Dictionary<string, object> Message(string role, string content)
        {
            return new Dictionary<string, object> { { "role", role }, { "content", content } };
        }

        /// <summary>OpenAI-style APIs send the arguments as a JSON string, Ollama as an object.</summary>
        private static Dictionary<string, object> ReadArguments(object raw)
        {
            var dictionary = raw as Dictionary<string, object>;

            if (dictionary != null) return dictionary;

            string text = raw as string;

            if (!string.IsNullOrWhiteSpace(text))
            {
                try
                {
                    var parsed = new JavaScriptSerializer().DeserializeObject(text) as Dictionary<string, object>;

                    if (parsed != null) return parsed;
                }
                catch (Exception)
                {
                    // fall through: no arguments
                }
            }

            return new Dictionary<string, object>();
        }

        private static bool IsTrue(Dictionary<string, object> arguments, string key)
        {
            object value = Get(arguments, key);

            return value != null && string.Equals(Convert.ToString(value), "true", StringComparison.OrdinalIgnoreCase);
        }

        private static object Get(Dictionary<string, object> dictionary, string key)
        {
            object value;

            return dictionary != null && dictionary.TryGetValue(key, out value) ? value : null;
        }

        private static McpOutcome Handled(string reply)
        {
            return new McpOutcome { Kind = McpOutcomeKind.Handled, Reply = reply };
        }

        private static McpOutcome Failed(string error)
        {
            return new McpOutcome { Kind = McpOutcomeKind.Failed, Error = error };
        }
    }
}
