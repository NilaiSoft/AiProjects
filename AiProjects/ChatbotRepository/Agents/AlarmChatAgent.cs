using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AiProjects
{
    /// <summary>
    /// The alarm agent: four tools (set / list / cancel / postpone) and the rules for the model.
    /// Without a model the older rule-based <see cref="AlarmAgent"/> answers.
    /// </summary>
    public sealed class AlarmChatAgent : ChatAgentBase
    {
        public override string Name { get { return "alarm"; } }

        // Missing = on; only an explicit "0" switches it off.
        public override bool Enabled { get { return LlmSettings.GetGeneralSetting("AlarmAgent", "1") != "0"; } }

        public override IList<AgentTool> Tools { get { return AlarmTools.Definitions(); } }

        public override string Instructions(DateTime now)
        {
            return
                "ALARMS. " +
                "To create an alarm or reminder call set_alarm. Put what it is for in title. For \"in 20 minutes\" or \"in 2 hours\" use in_minutes. " +
                "For a clock time use time in 24-hour HH:mm (use the part of the day the user said: صبح = morning, عصر/شب = pm; " +
                "with no part of day pick the next upcoming one). Give date (Gregorian yyyy-MM-dd) or jalali_date (yyyy/MM/dd, exactly as the user wrote it, never convert it yourself) only when the user named a day; " +
                "for words like فردا / پس‌فردا / next Saturday compute the Gregorian date from the current date. " +
                "To cancel or move an alarm the user names or describes, first call list_alarms, find the id by title, meaning or time, then call cancel_alarm or postpone_alarm with that id. " +
                "Use all=true only if the user says all of them. " +
                "postpone_alarm: shift_minutes for \"X later / earlier\" (positive = later; ربع = 15, نیم ساعت = 30), or a new time with time / date / jalali_date. " +
                "If you cannot tell which alarm is meant, do not guess: ask one short question in Persian.";
        }

        public override bool LooksRelated(string text)
        {
            if (AlarmTimeParser.Classify(text) != AlarmIntent.None) return true;

            string t = AlarmTimeParser.Normalize(text).Replace('\u0622', '\u0627');

            if (t.Length == 0 || t.Length > 300) return false;

            if (Regex.IsMatch(t, "الارم|یادآور|یاد آور|هشدار|بیدارم|تایمر|alarm|remind|timer"))
                return true;

            // "یادم بنداز فردا ..." without the word alarm; or the name / words of an existing alarm.
            if (Regex.IsMatch(t, "یادم|بیدار|خبرم کن|بهم بگو|اطلاع بده") &&
                Regex.IsMatch(t, "ساعت|دقیقه|ربع|فردا|امشب|دیگه|بعد|\\d"))
                return true;

            foreach (AlarmEntry alarm in AlarmStore.GetPending().Concat(AlarmStore.GetRecentFired(DateTime.Now.AddHours(-12))))
            {
                foreach (string word in AlarmTimeParser.Normalize(alarm.Message).Split(' '))
                {
                    if (word.Length >= 3 && word != "الارم" && t.Contains(word) &&
                        Regex.IsMatch(t, "عقب|دیرتر|زودتر|تاخیر|تأخیر|تعویق|موکول|لغو|کنسل|حذف|پاک|ساعت|دقیقه|ربع|نیم|جلو|بنداز|ببر"))
                        return true;
                }
            }

            return false;
        }

        public override AgentToolResult Call(string tool, Dictionary<string, object> arguments)
        {
            return AlarmTools.Call(tool, arguments);
        }

        public override string Guard(string tool, Dictionary<string, object> arguments, string userText)
        {
            object all;

            // Only the person can ask for "all"; the model's word is not enough.
            if (tool == "cancel_alarm" && arguments != null && arguments.TryGetValue("all", out all) &&
                string.Equals(Convert.ToString(all), "true", StringComparison.OrdinalIgnoreCase) &&
                AlarmTimeParser.CancelTarget(userText) != -1)
                return "Refused: the user did not ask to cancel all alarms. Use the id of the alarm they mean.";

            return null;
        }

        public override bool IsLookup(string tool)
        {
            return tool == "list_alarms";
        }

        public override void Prepare()
        {
            AlarmService.Start(); // the timer that makes alarms ring; it must be created on the UI thread
        }

        public override async Task<string> TryHandleWithRulesAsync(string text, LlmModelEntry model)
        {
            AlarmAgentResult result = await AlarmAgent.TryHandleAsync(text, model);

            return result.Handled ? result.Reply : null;
        }
    }

    /// <summary>The alarm tools. They work with absolute times; the language model only has to fill the fields.</summary>
    public static class AlarmTools
    {
        public static IList<AgentTool> Definitions()
        {
            return new List<AgentTool>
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

        private static AgentTool Tool(string name, string description, Dictionary<string, object> properties, string[] required)
        {
            return AgentSchema.Tool(name, description, properties, required);
        }

        private static Dictionary<string, object> Props(params object[] nameAndSchema)
        {
            return AgentSchema.Props(nameAndSchema);
        }

        private static Dictionary<string, object> Prop(string type, string description)
        {
            return AgentSchema.Prop(type, description);
        }

        public static AgentToolResult Call(string name, Dictionary<string, object> args)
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

        private static AgentToolResult Set(Dictionary<string, object> args)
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
            sb.AppendLine("(شمارهٔ آلارم: " + Math.Max(1, position) + ")");

            if (AlarmStore.WindowsNote != null) sb.Append(AlarmStore.WindowsNote);

            return Ok(sb.ToString());
        }

        private static AgentToolResult ListAlarms()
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

            return new AgentToolResult
            {
                Text = sb.ToString().TrimEnd(),
                UserText = AlarmAgent.ListText()
            };
        }

        private static AgentToolResult Cancel(Dictionary<string, object> args)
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

        private static AgentToolResult Postpone(Dictionary<string, object> args)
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
                "⏳ " + AlarmAgent.DescribeRemaining(newDue - now) +
                (AlarmStore.WindowsNote != null ? "\r\n" + AlarmStore.WindowsNote : string.Empty));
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

        private static AgentToolResult Ok(string text)
        {
            return AgentToolResult.Ok(text);
        }

        private static AgentToolResult Fail(string text)
        {
            return AgentToolResult.Fail(text);
        }
    }
}
