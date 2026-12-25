using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace AiProjects
{
    public enum AlarmIntent
    {
        None,
        Set,
        List,
        Cancel,
        Postpone
    }

    /// <summary>
    /// Understands Persian (and simple English) alarm requests without any model:
    ///   "یه ساعت دیگه آلارم بذار"          "فردا ساعت ۸ صبح آلارم تنظیم کن برای جلسه"
    ///   "۱۴۰۵/۱۰/۰۵ ساعت ۱۴:۳۰ یادآوری"     "۵ دی ساعت ۹ شب یادآوری بذار"
    ///   "جمعه ساعت ۱۰ آلارم بزن"
    /// Dates may be Jalali or Gregorian. When something is not understood, TryParse says so and
    /// the caller can ask the language model instead.
    /// </summary>
    public static class AlarmTimeParser
    {
        private static readonly string[] Months =
        {
            "فروردین", "اردیبهشت", "خرداد", "تیر", "مرداد", "شهریور",
            "مهر", "آبان", "آذر", "دی", "بهمن", "اسفند"
        };

        private const string Letters = "\\u0600-\\u06FF";

        private static readonly Regex RelativeRegex = new Regex(
            "(?<![" + Letters + "\\d])(?<n>\\d+(?:\\.\\d+)?|پانزده|بیست|چهار|شیش|هفت|هشت|پنج|شش|نیم|یه|یک|دو|سه|ده|نه|سی)" +
            "\\s*(?<u>ثانیه|دقیقه|ساعت|روز|ربع)" +
            "(?:\\s*و\\s*(?<n2>نیم|\\d+)\\s*(?<u2>دقیقه)?)?" +
            "\\s*(?:دیگه|دیگر|بعد|دیگ)(?![" + Letters + "])");

        // "10 دقیقه", "نیم ساعت", "2 ساعت و 30 دقیقه" (used for "عقب بنداز" by an amount)
        private static readonly Regex DurationRegex = new Regex(
            "(?<![" + Letters + "\\d])(?<n>\\d+(?:\\.\\d+)?|پانزده|بیست|چهار|شیش|هفت|هشت|پنج|شش|نیم|یه|یک|دو|سه|ده|نه|سی)" +
            "\\s*(?<u>ثانیه|دقیقه|ساعت|روز|ربع)" +
            "(?:\\s*و\\s*(?<n2>نیم|\\d+)\\s*(?<u2>دقیقه)?)?(?![" + Letters + "])");

        // "آلارم 2", "آلارم شماره 2"
        private static readonly Regex IndexRegex = new Regex(
            "(?:الارم|آلارم|شماره)\\s*(?:شماره\\s*)?(?<i>\\d{1,3})(?!\\s*(?:دقیقه|ساعت|ثانیه|روز|ربع|:|/))");

        private static readonly Regex DayAfterTomorrow = new Regex("(?<![" + Letters + "])پس ?فردا(?![" + Letters + "])");
        private static readonly Regex Tomorrow = new Regex("(?<![" + Letters + "])فردا(?![" + Letters + "])");
        private static readonly Regex Today = new Regex("(?<![" + Letters + "])امروز(?![" + Letters + "])");
        private static readonly Regex Tonight = new Regex("(?<![" + Letters + "])امشب(?![" + Letters + "])");

        private static readonly Regex NumericDate = new Regex(
            "(?<![\\d/])(?<y>\\d{4})\\s*[/\\-]\\s*(?<mo>\\d{1,2})\\s*[/\\-]\\s*(?<d>\\d{1,2})(?!\\d)");

        private static readonly Regex NamedDate = new Regex(
            "(?<![\\d:/])(?<d>\\d{1,2})\\s*(?<mo>فروردین|اردیبهشت|خرداد|تیر|مرداد|شهریور|مهر|آبان|آذر|دی|بهمن|اسفند)" +
            "(?:\\s*ماه)?(?:\\s*(?<y>\\d{4}))?(?![" + Letters + "])");

        private static readonly Regex Weekday = new Regex(
            "(?<![" + Letters + "])(?<w>سه ?شنبه|چهار ?شنبه|پنج ?شنبه|یک ?شنبه|دو ?شنبه|شنبه|جمعه)(?![" + Letters + "])");

        private static readonly Regex TimeColon = new Regex(
            "(?<![\\d:])(?<h>\\d{1,2})\\s*:\\s*(?<mi>\\d{2})(?!\\d)");

        private static readonly Regex TimeSaat = new Regex(
            "ساعت\\s*(?<h>\\d{1,2})(?:\\s*و\\s*(?<x>نیم|ربع|\\d{1,2})(?:\\s*دقیقه)?)?(?![\\d:])");

        private static readonly Regex TimeBeforePeriod = new Regex(
            "(?<![\\d:/])(?<h>\\d{1,2})\\s*(?=صبح|ظهر|عصر|شب|بعد ?از ?ظهر|بامداد)");

        private static readonly Regex Period = new Regex(
            "(?<![" + Letters + "])(?<p>صبح|بامداد|بعد ?از ?ظهر|ظهر|عصر|شب|امشب)(?![" + Letters + "])");

        // "با عنوان جلسه", "عنوانش رو بذار «قرص»", "اسمش: ورزش"  ->  the alarm's title.
        private static readonly Regex ExplicitTitle = new Regex(
            "(?<![" + Letters + "])(?:با\\s+)?(?:عنوان|اسم|نام|تیتر)(?:ش|ی)?(?:\\s+رو|\\s+را)?\\s*[:：]?\\s*" +
            "(?:«(?<t>[^»]+)»|\"(?<t2>[^\"]+)\"|“(?<t4>[^”]+)”|(?<t3>.+?))" +
            "(?=\\s+(?:ساعت|فردا|پس ?فردا|امروز|امشب|\\d|دیگه|دیگر)|$)");

        private static readonly Regex Filler = new Regex(
            "(?<![" + Letters + "])(آلارم|الارم|یادآوری|یادآور|یاد آوری|هشدار|تایمر|برام|برای من|منو|تنظیم کن|تنظیم|" +
            "بذار|بزار|بگذار|بزن|بساز|کن|ست کن|ست|لطفا|لطفاً|ساعت|رو|را|که|بهم|به من|یادم بنداز|بنداز|بیدارم کن|بیدارم|" +
            "برای|در|و|یه|یک)(?![" + Letters + "])", RegexOptions.IgnoreCase);

        // ------------------------------------------------------------------
        // Text helpers
        // ------------------------------------------------------------------

        /// <summary>Latin digits, Persian letters, single spaces, lower case.</summary>
        public static string Normalize(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;

            var sb = new StringBuilder(input.Length);

            foreach (char c in input)
            {
                if (c >= '\u06F0' && c <= '\u06F9') sb.Append((char)('0' + (c - '\u06F0')));
                else if (c >= '\u0660' && c <= '\u0669') sb.Append((char)('0' + (c - '\u0660')));
                else if (c == '\u064A') sb.Append('\u06CC');          // ي -> ی
                else if (c == '\u0643') sb.Append('\u06A9');          // ك -> ک
                else if (c == '\u200C' || c == '\u200F' || c == '\u200E' || c == '\u0640') sb.Append(c == '\u200C' ? ' ' : '\0');
                else if (c == '\u066B' || c == '\u060C') sb.Append(c == '\u066B' ? '.' : ' ');
                else sb.Append(c);
            }

            string text = sb.ToString().Replace("\0", string.Empty).ToLowerInvariant();

            return Regex.Replace(text, "\\s+", " ").Trim();
        }

        // ------------------------------------------------------------------
        // What does the user want?
        // ------------------------------------------------------------------

        public static AlarmIntent Classify(string input)
        {
            string text = Normalize(input).Replace('\u0622', '\u0627'); // آ -> ا, for keyword checks

            if (text.Length == 0) return AlarmIntent.None;

            bool keyword = Regex.IsMatch(text,
                "الارم|یادآوری|یاد آوری|یادآور|هشدار|بیدارم|بیدار کن|زنگ بزن|تایمر|alarm|remind|timer");

            if (!keyword) return AlarmIntent.None;

            // "آلارم چطور کار می‌کند؟" is a question about documents, not a command.
            if ((text.Contains("؟") || text.Contains("?")) &&
                Regex.IsMatch(text, "چطور|چگونه|چرا|چیست|چیه|یعنی چی|توضیح"))
                return AlarmIntent.None;

            if (Regex.IsMatch(text, "لغو|حذف|پاک|کنسل|cancel|delete|remove"))
                return AlarmIntent.Cancel;

            // Move an alarm: "آلارم جلسه رو ۱۰ دقیقه عقب بنداز", "آلارم قرص رو ببر ساعت ۹".
            if (Regex.IsMatch(text,
                "عقب|تاخیر|تأخیر|تعویق|دیرتر|موکول|زودتر بنداز|زودتر کن|جلو ?بنداز|جلو ?ببر|جلوتر|منتقل کن|جابجا کن|تغییر بده|عوض کن|ببر"))
                return AlarmIntent.Postpone;

            bool setMarker = Regex.IsMatch(text,
                "تنظیم|بذار|بزار|بگذار|ست |ست$|بزن|بساز|ایجاد|بنداز|یادم|بیدار|کن$|کن |set|remind|add");

            if (Regex.IsMatch(text, "لیست|نشون بده|نشان بده|نمایش|کدوم|چه الارم|الارم ?های|الارم ?هام|show|list") && !setMarker)
                return AlarmIntent.List;

            if (setMarker || Regex.IsMatch(text, "\\d"))
                return AlarmIntent.Set;

            return AlarmIntent.None;
        }

        /// <summary>For "cancel alarm 2": the number; 0 = not given; -1 = all.</summary>
        public static int CancelTarget(string input)
        {
            string text = Normalize(input);

            if (Regex.IsMatch(text, "(?<![" + Letters + "])(همه|تمام|هرچی|all)(?![" + Letters + "])")) return -1;

            Match m = Regex.Match(text, "(?<!\\d)(\\d{1,3})(?!\\d)");

            return m.Success ? int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) : 0;
        }

        // ------------------------------------------------------------------
        // The time itself
        // ------------------------------------------------------------------

        public static bool TryParse(string input, DateTime now, out DateTime due, out string label, out string error)
        {
            due = DateTime.MinValue;
            label = "آلارم";
            error = null;

            string text = Normalize(input);

            // ---- an explicit title the user gave ("با عنوان جلسه") wins over the guessed one
            string explicitTitle = null;
            Match tm0 = ExplicitTitle.Match(text);

            if (tm0.Success)
            {
                string t = tm0.Groups["t"].Success ? tm0.Groups["t"].Value
                    : tm0.Groups["t2"].Success ? tm0.Groups["t2"].Value
                    : tm0.Groups["t4"].Success ? tm0.Groups["t4"].Value
                    : MakeLabel(tm0.Groups["t3"].Value);

                t = t.Trim();

                if (t.Length >= 2 && t != "آلارم")
                {
                    explicitTitle = t;
                    text = Regex.Replace(text.Remove(tm0.Index, tm0.Length), "\\s+", " ").Trim();
                }
            }

            string rest = text;

            // ---- relative: "10 دقیقه دیگه", "نیم ساعت دیگه", "2 ساعت و 30 دقیقه دیگر"
            Match rel = RelativeRegex.Match(text);

            if (rel.Success)
            {
                TimeSpan span = SpanOf(rel);

                due = now + span;
                label = explicitTitle ?? MakeLabel(text.Remove(rel.Index, rel.Length));

                if (span <= TimeSpan.Zero)
                {
                    error = "مدت زمان معتبر نیست.";
                    return false;
                }

                due = new DateTime(due.Year, due.Month, due.Day, due.Hour, due.Minute, due.Second);
                return true;
            }

            // ---- date
            DateTime? date = null;
            string forcedPeriod = null;

            Match m = DayAfterTomorrow.Match(rest);

            if (m.Success) { date = now.Date.AddDays(2); rest = rest.Remove(m.Index, m.Length); }

            if (date == null)
            {
                m = Tomorrow.Match(rest);
                if (m.Success) { date = now.Date.AddDays(1); rest = rest.Remove(m.Index, m.Length); }
            }

            if (date == null)
            {
                m = Tonight.Match(rest);
                if (m.Success) { date = now.Date; forcedPeriod = "شب"; rest = rest.Remove(m.Index, m.Length); }
            }

            if (date == null)
            {
                m = Today.Match(rest);
                if (m.Success) { date = now.Date; rest = rest.Remove(m.Index, m.Length); }
            }

            if (date == null)
            {
                m = NumericDate.Match(rest);

                if (m.Success)
                {
                    int y = int.Parse(m.Groups["y"].Value, CultureInfo.InvariantCulture);
                    int mo = int.Parse(m.Groups["mo"].Value, CultureInfo.InvariantCulture);
                    int d = int.Parse(m.Groups["d"].Value, CultureInfo.InvariantCulture);

                    try
                    {
                        date = y >= 1300 && y < 1700
                            ? new PersianCalendar().ToDateTime(y, mo, d, 0, 0, 0, 0)
                            : new DateTime(y, mo, d);
                    }
                    catch (Exception)
                    {
                        error = "تاریخ معتبر نیست.";
                        return false;
                    }

                    rest = rest.Remove(m.Index, m.Length);
                }
            }

            if (date == null)
            {
                m = NamedDate.Match(rest);

                if (m.Success)
                {
                    int d = int.Parse(m.Groups["d"].Value, CultureInfo.InvariantCulture);
                    int mo = Array.IndexOf(Months, m.Groups["mo"].Value) + 1;

                    var pc = new PersianCalendar();
                    int year = m.Groups["y"].Success
                        ? int.Parse(m.Groups["y"].Value, CultureInfo.InvariantCulture)
                        : pc.GetYear(now);

                    try
                    {
                        DateTime candidate = pc.ToDateTime(year, mo, d, 0, 0, 0, 0);

                        // No year given and that day has passed: next year.
                        if (!m.Groups["y"].Success && candidate < now.Date)
                            candidate = pc.ToDateTime(year + 1, mo, d, 0, 0, 0, 0);

                        date = candidate;
                    }
                    catch (Exception)
                    {
                        error = "تاریخ معتبر نیست.";
                        return false;
                    }

                    rest = rest.Remove(m.Index, m.Length);
                }
            }

            bool weekdayGiven = false;

            if (date == null)
            {
                m = Weekday.Match(rest);

                if (m.Success)
                {
                    DayOfWeek target = ToDayOfWeek(m.Groups["w"].Value.Replace(" ", string.Empty));

                    int add = ((int)target - (int)now.DayOfWeek + 7) % 7;

                    date = now.Date.AddDays(add);
                    weekdayGiven = true;
                    rest = rest.Remove(m.Index, m.Length);
                }
            }

            // ---- time of day
            int hour;
            int minute = 0;
            bool hasTime = false;

            m = TimeColon.Match(rest);

            if (m.Success)
            {
                hour = int.Parse(m.Groups["h"].Value, CultureInfo.InvariantCulture);
                minute = int.Parse(m.Groups["mi"].Value, CultureInfo.InvariantCulture);
                hasTime = true;
            }
            else
            {
                hour = 0;
                m = TimeSaat.Match(rest);

                if (!m.Success) m = TimeBeforePeriod.Match(rest);

                if (m.Success)
                {
                    hour = int.Parse(m.Groups["h"].Value, CultureInfo.InvariantCulture);

                    if (m.Groups["x"].Success)
                    {
                        string x = m.Groups["x"].Value;
                        minute = x == "نیم" ? 30 : x == "ربع" ? 15 : int.Parse(x, CultureInfo.InvariantCulture);
                    }

                    hasTime = true;
                }
            }

            if (!hasTime)
            {
                error = "ساعت را متوجه نشدم. مثلاً بنویسید: «فردا ساعت ۸ صبح» یا «۱۰ دقیقه دیگه».";
                return false;
            }

            rest = rest.Remove(m.Index, m.Length);

            if (hour > 24 || minute > 59 || (hour == 24 && minute > 0))
            {
                error = "ساعت معتبر نیست.";
                return false;
            }

            string period = forcedPeriod;
            Match pm = Period.Match(rest);

            if (pm.Success)
            {
                if (period == null) period = pm.Groups["p"].Value.Replace(" ", string.Empty);
                rest = rest.Remove(pm.Index, pm.Length);
            }

            bool ambiguous = false;

            if (hour >= 13 || hour == 0)
            {
                // 24-hour clock: nothing to decide.
            }
            else if (period == "صبح" || period == "بامداد")
            {
                hour = hour == 12 ? 0 : hour;
            }
            else if (period == "ظهر")
            {
                hour = hour <= 2 ? hour + 12 : hour; // "۱ ظهر" = 13:00, "۱۲ ظهر" = 12:00
            }
            else if (period == "بعدازظهر" || period == "عصر" || period == "شب" || period == "امشب")
            {
                if (hour == 12) hour = period == "شب" || period == "امشب" ? 24 : 12; // "۱۲ شب" = midnight
                else hour += 12;
            }
            else
            {
                ambiguous = true;
            }

            // ---- put it together
            DateTime result;

            if (date.HasValue)
            {
                DateTime baseDate = date.Value;

                if (ambiguous)
                {
                    // An explicit day: 1..6 o'clock means the afternoon ("فردا ساعت ۳"), 7..12 the morning.
                    hour = hour >= 1 && hour <= 6 ? hour + 12 : hour;
                }

                result = baseDate.AddHours(hour).AddMinutes(minute);

                // A weekday name with a time that has passed today means next week.
                if (weekdayGiven && result <= now) result = result.AddDays(7);
            }
            else
            {
                DateTime today = now.Date;
                result = DateTime.MaxValue;

                // No day given: the next time it will be that hour.
                var hours = new List<int>();

                if (ambiguous)
                {
                    hours.Add(hour % 12);
                    hours.Add(hour % 12 + 12);
                }
                else
                {
                    hours.Add(hour);
                }

                for (int day = 0; day <= 1; day++)
                {
                    foreach (int h in hours)
                    {
                        DateTime candidate = today.AddDays(day).AddHours(h).AddMinutes(minute);

                        if (candidate > now && candidate < result) result = candidate;
                    }
                }

                if (result == DateTime.MaxValue)
                {
                    error = "زمان معتبر پیدا نشد.";
                    return false;
                }
            }

            if (result <= now)
            {
                error = "این زمان گذشته است. تاریخ و ساعت آینده را بنویسید.";
                return false;
            }

            due = result;
            label = explicitTitle ?? MakeLabel(rest);

            return true;
        }

        // ------------------------------------------------------------------
        // Internals
        // ------------------------------------------------------------------

        private static string MakeLabel(string rest)
        {
            string text = Filler.Replace(rest ?? string.Empty, " ");

            text = Regex.Replace(text, "[\\s,،.:؛!؟?\\-]+", " ").Trim();

            return text.Length < 2 ? "آلارم" : text;
        }

        /// <summary>True for "عقب بنداز / دیرتر / تاخیر" and "جلو بنداز / زودتر" (a shift by an amount).</summary>
        public static bool HasShiftWord(string input)
        {
            return Regex.IsMatch(Normalize(input), "عقب|تاخیر|تعویق|دیرتر|زودتر|جلو");
        }

        /// <summary>"10 دقیقه عقب بنداز" -> 10 minutes; earlier = "جلو / زودتر". False when no amount is written.</summary>
        public static bool TryParseShift(string input, out TimeSpan span, out bool earlier)
        {
            string text = Normalize(input);

            earlier = Regex.IsMatch(text, "زودتر|جلو");
            span = TimeSpan.Zero;

            Match m = DurationRegex.Match(text);

            if (!m.Success) return false;

            span = SpanOf(m);

            return span > TimeSpan.Zero;
        }

        /// <summary>The number after the word "آلارم": 0 = none, -2 = "آخری".</summary>
        public static int AlarmIndex(string input)
        {
            string text = Normalize(input);

            Match m = IndexRegex.Match(text);

            if (m.Success) return int.Parse(m.Groups["i"].Value, CultureInfo.InvariantCulture);

            if (Regex.IsMatch(text, "(?<![" + Letters + "])(اولی|اول)(?![" + Letters + "])")) return 1;
            if (Regex.IsMatch(text, "(?<![" + Letters + "])(دومی|دوم)(?![" + Letters + "])")) return 2;
            if (Regex.IsMatch(text, "(?<![" + Letters + "])(سومی|سوم)(?![" + Letters + "])")) return 3;
            if (Regex.IsMatch(text, "(?<![" + Letters + "])(آخری|اخری|آخر)(?![" + Letters + "])")) return -2;

            return 0;
        }

        private static TimeSpan SpanOf(Match rel)
        {
            double n = ParseNumber(rel.Groups["n"].Value);
            string unit = rel.Groups["u"].Value;

            TimeSpan span;

            switch (unit)
            {
                case "ثانیه": span = TimeSpan.FromSeconds(n); break;
                case "دقیقه": span = TimeSpan.FromMinutes(n); break;
                case "ساعت": span = TimeSpan.FromHours(n); break;
                case "ربع": span = TimeSpan.FromMinutes(15 * n); break;
                default: span = TimeSpan.FromDays(n); break;
            }

            if (rel.Groups["n2"].Success)
            {
                string n2 = rel.Groups["n2"].Value;

                if (n2 == "نیم")
                {
                    if (unit == "ساعت") span += TimeSpan.FromMinutes(30);
                    else if (unit == "دقیقه") span += TimeSpan.FromSeconds(30);
                    else if (unit == "روز") span += TimeSpan.FromHours(12);
                }
                else if (unit == "ساعت")
                {
                    span += TimeSpan.FromMinutes(ParseNumber(n2));
                }
            }

            return span;
        }

        private static double ParseNumber(string value)
        {
            switch (value)
            {
                case "نیم": return 0.5;
                case "یه":
                case "یک": return 1;
                case "دو": return 2;
                case "سه": return 3;
                case "چهار": return 4;
                case "پنج": return 5;
                case "شش":
                case "شیش": return 6;
                case "هفت": return 7;
                case "هشت": return 8;
                case "نه": return 9;
                case "ده": return 10;
                case "پانزده": return 15;
                case "بیست": return 20;
                case "سی": return 30;
            }

            double number;

            return double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out number) ? number : 0;
        }

        private static DayOfWeek ToDayOfWeek(string name)
        {
            switch (name)
            {
                case "شنبه": return DayOfWeek.Saturday;
                case "یکشنبه": return DayOfWeek.Sunday;
                case "دوشنبه": return DayOfWeek.Monday;
                case "سهشنبه": return DayOfWeek.Tuesday;
                case "چهارشنبه": return DayOfWeek.Wednesday;
                case "پنجشنبه": return DayOfWeek.Thursday;
                default: return DayOfWeek.Friday;
            }
        }
    }
}
