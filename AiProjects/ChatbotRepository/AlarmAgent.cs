using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace AiProjects
{
    public sealed class AlarmAgentResult
    {
        /// <summary>True = the message was an alarm command and Reply is the answer; the RAG pipeline is skipped.</summary>
        public bool Handled { get; set; }

        public string Reply { get; set; }

        public AlarmAgentResult()
        {
            Reply = string.Empty;
        }
    }

    /// <summary>
    /// The alarm agent of the chat. A message such as "فردا ساعت ۸ صبح آلارم بذار برای جلسه" is NOT sent
    /// to the document search: the time is understood (first by AlarmTimeParser, then, if needed, by the
    /// language model), the alarm is saved and a confirmation with the exact time is returned.
    ///   "لیست آلارم‌ها"        shows the waiting alarms
    ///   "آلارم ۲ را لغو کن"    cancels the 2nd one (also "همهٔ آلارم‌ها را لغو کن")
    /// Every other message returns Handled = false and goes to the normal RAG answer.
    /// </summary>
    public static class AlarmAgent
    {
        public static async Task<AlarmAgentResult> TryHandleAsync(string text, LlmModelEntry model)
        {
            AlarmIntent intent = AlarmTimeParser.Classify(text);

            // Any wording: the model chooses a tool of the MCP server (set / list / cancel / postpone).
            // If that does not work (server down, model without tools) the rules below take over.
            if (model != null && LlmSettings.GetGeneralSetting("AlarmMcp", "1") != "0" &&
                (intent != AlarmIntent.None || LooksRelated(text)))
            {
                try
                {
                    AlarmService.Start();

                    McpOutcome outcome = await McpAlarmAgent.RunAsync(text, model);

                    if (outcome.Kind == McpOutcomeKind.Handled)
                        return Reply(outcome.Reply);

                    // The model saw no alarm in it; trust that only for messages with no alarm word.
                    if (outcome.Kind == McpOutcomeKind.NotAlarm && intent == AlarmIntent.None)
                        return new AlarmAgentResult();

                    if (!string.IsNullOrEmpty(outcome.Error))
                        System.Diagnostics.Debug.WriteLine("MCP alarm agent failed: " + outcome.Error);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("MCP alarm agent failed: " + ex.Message);
                }
            }

            if (intent == AlarmIntent.None)
                return new AlarmAgentResult();

            try
            {
                AlarmService.Start();

                switch (intent)
                {
                    case AlarmIntent.List: return Reply(ListText());
                    case AlarmIntent.Cancel: return Reply(CancelText(text));
                    case AlarmIntent.Postpone: return Reply(PostponeText(text));
                    default: return await SetAsync(text, model);
                }
            }
            catch (Exception ex)
            {
                return Reply("❌ مشکل در کار با آلارم‌ها:\r\n" + ex.Message);
            }
        }

        /// <summary>A cheap check, so ordinary document questions never cost a model call.</summary>
        private static bool LooksRelated(string text)
        {
            string t = AlarmTimeParser.Normalize(text).Replace('\u0622', '\u0627');

            if (t.Length == 0 || t.Length > 300) return false;

            if (System.Text.RegularExpressions.Regex.IsMatch(t,
                    "الارم|یادآور|یاد آور|هشدار|بیدارم|تایمر|alarm|remind|timer"))
                return true;

            // "یادم بنداز فردا ..." without the word alarm; or the name / words of an existing alarm.
            if (System.Text.RegularExpressions.Regex.IsMatch(t, "یادم|بیدار|خبرم کن|بهم بگو|اطلاع بده") &&
                System.Text.RegularExpressions.Regex.IsMatch(t, "ساعت|دقیقه|ربع|فردا|امشب|دیگه|بعد|\\d"))
                return true;

            foreach (AlarmEntry alarm in AlarmStore.GetPending().Concat(AlarmStore.GetRecentFired(DateTime.Now.AddHours(-12))))
            {
                foreach (string word in AlarmTimeParser.Normalize(alarm.Message).Split(' '))
                {
                    if (word.Length >= 3 && word != "الارم" && t.Contains(word) &&
                        System.Text.RegularExpressions.Regex.IsMatch(t,
                            "عقب|دیرتر|زودتر|تاخیر|تأخیر|تعویق|موکول|لغو|کنسل|حذف|پاک|ساعت|دقیقه|ربع|نیم|جلو|بنداز|ببر"))
                        return true;
                }
            }

            return false;
        }

        // ------------------------------------------------------------------
        // Set
        // ------------------------------------------------------------------

        private static async Task<AlarmAgentResult> SetAsync(string text, LlmModelEntry model)
        {
            DateTime now = DateTime.Now;
            DateTime due;
            string label;
            string error;

            bool ok = AlarmTimeParser.TryParse(text, now, out due, out label, out error);

            // Not understood by the rules (e.g. "هفتهٔ بعد", "اول ماه"): ask the language model.
            if (!ok && model != null)
            {
                LlmAlarm fromModel = await AskModelAsync(text, now, model);

                if (fromModel.Ok)
                {
                    due = fromModel.Due;
                    label = fromModel.Label;
                    ok = true;
                    error = null;
                }
                else if (fromModel.NotAlarm)
                {
                    return new AlarmAgentResult(); // not an alarm request after all: normal answer
                }
            }

            if (!ok)
            {
                return Reply("⏰ نتوانستم زمان آلارم را بفهمم" +
                    (string.IsNullOrEmpty(error) ? "." : ":\r\n" + error) +
                    "\r\n\r\nنمونه‌ها:\r\n• ۱۰ دقیقه دیگه آلارم بذار\r\n• فردا ساعت ۸ صبح آلارم تنظیم کن برای جلسه\r\n• ۵ دی ساعت ۹ شب یادآوری بذار");
            }

            if (due > now.AddYears(2))
                return Reply("⏰ زمان خیلی دور است. حداکثر دو سال بعد را می‌توانم تنظیم کنم.");

            AlarmStore.Add(due, label);

            int position = AlarmStore.GetPending().FindIndex(a => a.DueAt == due && a.Message == label) + 1;

            var sb = new StringBuilder();
            sb.AppendLine("✅ آلارم تنظیم شد.");
            sb.AppendLine();
            sb.AppendLine("🕒 " + DescribeTime(due));
            sb.AppendLine("⏳ " + DescribeRemaining(due - now));
            sb.AppendLine("📝 عنوان: " + label);
            sb.AppendLine();
            sb.Append("(شمارهٔ آلارم: " + Math.Max(1, position) + " — «لیست آلارم‌ها» یا «آلارم " +
                Math.Max(1, position) + " را لغو کن»)");

            return Reply(sb.ToString());
        }

        private sealed class LlmAlarm
        {
            public bool Ok;
            public bool NotAlarm;
            public DateTime Due;
            public string Label = "آلارم";
        }

        private static async Task<LlmAlarm> AskModelAsync(string text, DateTime now, LlmModelEntry model)
        {
            var result = new LlmAlarm();

            try
            {
                string jalali = now.ToPersianDateTime();

                var messages = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("system",
                        "You extract alarm / reminder requests from a user's message (Persian or English). " +
                        "Current local date and time: " + now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) +
                        " (" + now.DayOfWeek + "). In the Persian (Jalali) calendar today is " + jalali + ". " +
                        "The user may write Jalali dates and Persian digits: convert them to the Gregorian calendar. " +
                        "Reply with ONE JSON object only, no other text: " +
                        "{\"action\":\"set\",\"datetime\":\"yyyy-MM-dd HH:mm\",\"message\":\"short label\"}. " +
                        "Use \"action\":\"none\" if the message is not a request to set an alarm or reminder, " +
                        "or if the date and time cannot be determined. " +
                        "The datetime must be in the future, 24-hour clock, local time."),
                    new KeyValuePair<string, string>("user", text)
                };

                string answer = await LlmChatClient.ChatAsync(model, messages, 60, true) ?? string.Empty;

                int a = answer.IndexOf('{');
                int b = answer.LastIndexOf('}');

                if (a < 0 || b <= a) return result;

                var data = new JavaScriptSerializer().DeserializeObject(answer.Substring(a, b - a + 1))
                    as Dictionary<string, object>;

                if (data == null) return result;

                object action;
                data.TryGetValue("action", out action);

                if (Convert.ToString(action) != "set")
                {
                    result.NotAlarm = true;
                    return result;
                }

                object when;
                data.TryGetValue("datetime", out when);

                DateTime parsed;

                if (!DateTime.TryParseExact(Convert.ToString(when),
                        new[] { "yyyy-MM-dd HH:mm", "yyyy-MM-dd HH:mm:ss", "yyyy-MM-ddTHH:mm" },
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
                    return result;

                if (parsed <= now) return result;

                object message;
                data.TryGetValue("message", out message);

                string name = (Convert.ToString(message) ?? string.Empty).Trim();

                result.Due = parsed;
                result.Label = name.Length < 2 ? "آلارم" : name;
                result.Ok = true;

                return result;
            }
            catch (Exception)
            {
                return result;
            }
        }

        // ------------------------------------------------------------------
        // List / cancel
        // ------------------------------------------------------------------

        internal static string ListText()
        {
            List<AlarmEntry> pending = AlarmStore.GetPending();

            if (pending.Count == 0)
                return "⏰ هیچ آلارم فعالی ندارید.\r\n\r\nمثلاً بنویسید: «۱۰ دقیقه دیگه آلارم بذار».";

            var sb = new StringBuilder();
            sb.AppendLine("⏰ آلارم‌های فعال شما:");
            sb.AppendLine();

            for (int i = 0; i < pending.Count; i++)
            {
                sb.AppendLine((i + 1) + ". " + DescribeTime(pending[i].DueAt) + "  —  " + pending[i].Message);
            }

            sb.AppendLine();
            sb.Append("برای لغو: «آلارم ۲ را لغو کن» یا «همهٔ آلارم‌ها را لغو کن»");

            return sb.ToString();
        }

        private static string CancelText(string text)
        {
            List<AlarmEntry> pending = AlarmStore.GetPending();

            if (pending.Count == 0) return "⏰ آلارم فعالی برای لغو وجود ندارد.";

            if (AlarmTimeParser.CancelTarget(text) == -1)
            {
                int count = AlarmStore.CancelAll();
                return "🗑 " + count + " آلارم لغو شد.";
            }

            string problem;
            AlarmEntry entry = Resolve(text, pending, pending, out problem);

            if (entry == null)
                return problem + "\r\n\r\nمثلاً: «آلارم ۲ را لغو کن» یا «آلارم جلسه را لغو کن».\r\n\r\n" + ListText();

            AlarmStore.SetStatus(entry.Id, AlarmStore.Cancelled);

            return "🗑 لغو شد: «" + entry.Message + "»  —  " + DescribeTime(entry.DueAt);
        }

        // ------------------------------------------------------------------
        // Move an alarm ("آلارم جلسه را ۱۰ دقیقه عقب بنداز", "آلارم ۲ را ببر ساعت ۹")
        // ------------------------------------------------------------------

        private static string PostponeText(string text)
        {
            DateTime now = DateTime.Now;

            List<AlarmEntry> pending = AlarmStore.GetPending();

            // An alarm that already rang (in the last 12 hours) can be moved too.
            var pool = new List<AlarmEntry>(pending);
            pool.AddRange(AlarmStore.GetRecentFired(now.AddHours(-12)));

            if (pool.Count == 0) return "⏰ آلارمی برای جابه‌جایی وجود ندارد.";

            string problem;
            AlarmEntry entry = Resolve(text, pending, pool, out problem);

            if (entry == null)
                return problem + "\r\n\r\nمثلاً: «آلارم جلسه را ۱۰ دقیقه عقب بنداز» یا «آلارم ۲ را ببر ساعت ۹».\r\n\r\n" + ListText();

            DateTime newDue;
            string note = string.Empty;

            if (AlarmTimeParser.HasShiftWord(text))
            {
                TimeSpan span;
                bool earlier;

                if (!AlarmTimeParser.TryParseShift(text, out span, out earlier))
                {
                    span = TimeSpan.FromMinutes(10);
                    note = " (مقدار را نگفتید؛ ۱۰ دقیقه در نظر گرفتم)";
                }

                // An alarm that already rang is moved from now; a waiting one from its own time.
                DateTime from = entry.Status == AlarmStore.Pending ? entry.DueAt : now;

                newDue = earlier ? from - span : from + span;
            }
            else
            {
                string label;
                string error;

                if (!AlarmTimeParser.TryParse(text, now, out newDue, out label, out error))
                {
                    return "زمان جدید را نفهمیدم" + (string.IsNullOrEmpty(error) ? "." : ": " + error) +
                        "\r\nمثلاً: «آلارم " + entry.Message + " را ۱۰ دقیقه عقب بنداز» یا «... را ببر ساعت ۹».";
                }
            }

            if (newDue <= now.AddSeconds(5))
                return "⏰ زمان جدید گذشته است. آلارم را به زمان آینده ببرید.";

            DateTime old = entry.DueAt;

            AlarmStore.Reschedule(entry.Id, newDue);
            AlarmService.Start();

            return "⏩ آلارم «" + entry.Message + "» جابه‌جا شد" + note + ".\r\n\r\n" +
                "قبلی: " + DescribeTime(old) + "\r\n" +
                "جدید: " + DescribeTime(newDue) + "\r\n" +
                "⏳ " + DescribeRemaining(newDue - now);
        }

        // ------------------------------------------------------------------
        // Which alarm does the message mean? By number ("آلارم ۲"), "آخری", or by its title.
        // ------------------------------------------------------------------

        private static AlarmEntry Resolve(
            string text, List<AlarmEntry> pending, List<AlarmEntry> pool, out string problem)
        {
            problem = null;

            int index = AlarmTimeParser.AlarmIndex(text);

            if (index == -2) index = pending.Count;

            if (index >= 1 && index <= pending.Count)
                return pending[index - 1];

            List<AlarmEntry> byName = FindByName(text, pool);

            if (byName.Count == 1) return byName[0];

            if (byName.Count > 1)
            {
                problem = "چند آلارم با این نام هست؛ شمارهٔ آن را بنویسید:\r\n" +
                    string.Join("\r\n", byName.Select(a => "• " + a.Message + "  —  " + DescribeTime(a.DueAt)));
                return null;
            }

            // Nothing named and only one alarm exists: that one.
            if (index == 0 && pool.Count == 1) return pool[0];

            problem = index > 0
                ? "آلارم شمارهٔ " + index + " وجود ندارد."
                : "نتوانستم بفهمم کدام آلارم را می‌گویید.";

            return null;
        }

        /// <summary>The alarms whose title (or words of it) appear in the message; the best match only.</summary>
        private static List<AlarmEntry> FindByName(string text, List<AlarmEntry> pool)
        {
            string normalized = AlarmTimeParser.Normalize(text);

            var skip = new HashSet<string>
            {
                "الارم", "آلارم", "رو", "را", "برای", "با", "و", "در", "از", "به", "که", "یه", "یک", "من"
            };

            var best = new List<AlarmEntry>();
            int bestScore = 0;

            foreach (AlarmEntry alarm in pool)
            {
                string title = AlarmTimeParser.Normalize(alarm.Message);

                if (title.Length < 2 || title == "آلارم" || title == "الارم") continue;

                int score = 0;

                if (ContainsWord(normalized, title))
                {
                    score = 1000 + title.Length; // the whole title is written
                }
                else
                {
                    foreach (string word in title.Split(' '))
                    {
                        if (word.Length >= 2 && !skip.Contains(word) && ContainsWord(normalized, word))
                            score++;
                    }
                }

                if (score == 0) continue;

                if (score > bestScore)
                {
                    bestScore = score;
                    best.Clear();
                    best.Add(alarm);
                }
                else if (score == bestScore)
                {
                    best.Add(alarm);
                }
            }

            return best;
        }

        private static bool ContainsWord(string text, string word)
        {
            // Not inside another word at the start; a suffix ("جلسه‌ام", "جلسه‌ها") is fine.
            return System.Text.RegularExpressions.Regex.IsMatch(
                text, "(?<![\\u0600-\\u06FF])" + System.Text.RegularExpressions.Regex.Escape(word));
        }

        // ------------------------------------------------------------------
        // Text for the user
        // ------------------------------------------------------------------

        public static string DescribeTime(DateTime due)
        {
            return (due.DayOfWeek.ToPersianDayOfWeek() + " " + due.ToPersianDateTime() +
                    "  ساعت " + due.ToString("HH:mm", CultureInfo.InvariantCulture)).ToPersianNumbers() +
                   "  (" + due.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ")";
        }

        internal static string DescribeRemaining(TimeSpan span)
        {
            if (span.TotalMinutes < 1) return "کمتر از یک دقیقه دیگر";

            var parts = new List<string>();

            if (span.Days > 0) parts.Add(span.Days + " روز");
            if (span.Hours > 0) parts.Add(span.Hours + " ساعت");
            if (span.Minutes > 0) parts.Add(span.Minutes + " دقیقه");

            return string.Join(" و ", parts).ToPersianNumbers() + " دیگر";
        }

        private static AlarmAgentResult Reply(string text)
        {
            return new AlarmAgentResult { Handled = true, Reply = text };
        }
    }

    /// <summary>
    /// Checks the saved alarms every few seconds and opens the ring window when one is due.
    /// Started once (idempotent) on the UI thread; alarms that came due while the program was closed
    /// ring at the next start, marked as missed.
    /// </summary>
    public static class AlarmService
    {
        private static Timer _timer;

        public static void Start()
        {
            if (_timer != null) return;

            _timer = new Timer { Interval = 5000 };
            _timer.Tick += (s, e) => Check();
            _timer.Start();

            Check();
        }

        private static void Check()
        {
            try
            {
                foreach (AlarmEntry alarm in AlarmStore.GetDue(DateTime.Now))
                {
                    AlarmStore.SetStatus(alarm.Id, AlarmStore.Fired);

                    var ring = new frmAlarmRing(alarm);
                    ring.Show();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("AlarmService.Check failed: " + ex.Message);
            }
        }
    }
}
