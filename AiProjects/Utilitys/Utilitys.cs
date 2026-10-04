using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AiProjects {
    public static class Utilitys {
        public static string ToPersianDateTime(this DateTime dateTime) {
            var pc = new PersianCalendar();
            return pc.GetYear(dateTime).ToString() + "/" + pc.GetMonth(dateTime).ToString("D2") + "/" + pc.GetDayOfMonth(dateTime).ToString("D2");
        }

        public static string ToOutOfSystemRegion(this DateTime currentDateTime) {
            return currentDateTime.ToString(CultureInfo.InvariantCulture);
        }

        public static string ToPersianNumbers(this string input) {
            string[] englishNumbers = { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" };
            string[] persianNumbers = { "۰", "۱", "۲", "۳", "۴", "۵", "۶", "۷", "۸", "۹" };

            for (int i = 0; i < englishNumbers.Length; i++) {
                input = input.Replace(englishNumbers[i], persianNumbers[i]);
            }

            return input;
        }

        public static string ToPersianDayOfWeek(this DayOfWeek dayOfWeek) {
            switch (dayOfWeek) {
                case DayOfWeek.Saturday: return "شنبه";
                case DayOfWeek.Sunday: return "یکشنبه";
                case DayOfWeek.Monday: return "دوشنبه";
                case DayOfWeek.Tuesday: return "سه‌شنبه";
                case DayOfWeek.Wednesday: return "چهارشنبه";
                case DayOfWeek.Thursday: return "پنجشنبه";
                case DayOfWeek.Friday: return "جمعه";
                default: return "";
            }
        }

        public static string ToPersianDayOfWeek(this DateTime dateTime) {

            var dayOfWeek = DateTime.Now.DayOfWeek;

            switch (dayOfWeek) {
                case DayOfWeek.Saturday: return "شنبه";
                case DayOfWeek.Sunday: return "یکشنبه";
                case DayOfWeek.Monday: return "دوشنبه";
                case DayOfWeek.Tuesday: return "سه‌شنبه";
                case DayOfWeek.Wednesday: return "چهارشنبه";
                case DayOfWeek.Thursday: return "پنجشنبه";
                case DayOfWeek.Friday: return "جمعه";
                default: return "";
            }
        }

        public static string NormalizeText(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // یکسان‌سازی حروف فارسی و عربی
            text = text
                .Replace('ي', 'ی')
                .Replace('ى', 'ی')
                .Replace('ك', 'ک');

            // حذف کاراکترهای مخفی
            text = text
                .Replace("\u200C", " ") // نیم‌فاصله
                .Replace("\u200D", "")
                .Replace("\uFEFF", "")
                .Replace("\u00A0", " ");

            // یکسان‌سازی خط جدید
            text = text
                .Replace("\r\n", "\n")
                .Replace("\r", "\n");

            // حذف فاصله‌های اضافی در هر خط
            var lines = text
                .Split('\n')
                .Select(line =>
                    Regex.Replace(line.Trim(), @"[ \t]+", " "))
                .Where(line => !string.IsNullOrWhiteSpace(line));

            // حفظ پاراگراف‌ها
            text = string.Join("\n", lines);

            return text.Trim();
        }
    }
}
