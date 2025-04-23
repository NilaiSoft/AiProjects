using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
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
    }
}
