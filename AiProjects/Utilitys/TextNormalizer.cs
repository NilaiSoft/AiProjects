using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace AiProjects
{
    public static class TextNormalizer
    {
        /// <summary>
        /// نرمال‌سازی متن اسناد برای پردازش و جست‌وجوی RAG
        /// </summary>
        public static string NormalizeDocumentText(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // یکسان‌سازی حروف فارسی و عربی
            text = text
                .Replace('ي', 'ی')
                .Replace('ى', 'ی')
                .Replace('ك', 'ک');

            // یکسان‌سازی فاصله‌های خاص
            text = text
                .Replace('\u00A0', ' ')  // Non-breaking space
                    .Replace("\u200B", "")    // Zero-width space
                    .Replace("\u200D", "")    // Zero-width joiner
                .Replace("\uFEFF", "");  // BOM

            // حفظ نیم‌فاصله فارسی
            // تبدیل انواع خط جدید به یک شکل
            text = text
                .Replace("\r\n", "\n")
                .Replace("\r", "\n");

            // حذف فاصله‌های اضافی داخل هر خط
            var lines = text
                .Split('\n')
                .Select(line =>
                    Regex.Replace(
                        line,
                        @"[ \t]+",
                        " ").Trim());

            text = string.Join("\n", lines);

            // حذف خطوط خالی متوالی بیش از یک خط
            text = Regex.Replace(
                text,
                @"\n[ \t]*\n(?:[ \t]*\n)+",
                "\n\n");

            return text.Trim();
        }

        /// <summary>
        /// نرمال‌سازی سؤال کاربر برای جست‌وجوی معنایی
        /// </summary>
        public static string NormalizeQuestionText(this string question)
        {
            if (string.IsNullOrWhiteSpace(question))
                return string.Empty;

            // یکسان‌سازی حروف فارسی و عربی
            question = question
                .Replace('ي', 'ی')
                .Replace('ى', 'ی')
                .Replace('ك', 'ک');

            // حذف کاراکترهای نامرئی و فاصله‌های خاص
            question = question
                .Replace('\u00A0', ' ')
                .Replace("\u200B", "")
                .Replace("\u200C", " ")
                .Replace("\u200D", "")
                .Replace("\uFEFF", "");

            // یکسان‌سازی خط جدید
            question = question
                .Replace("\r\n", "\n")
                .Replace("\r", "\n");

            // یکسان‌سازی فاصله‌ها بدون حذف متن سؤال
            question = Regex.Replace(
                question,
                @"[ \t]+",
                " ");

            // حذف خطوط خالی اضافی
            question = Regex.Replace(
                question,
                @"\n[ \t]*\n+",
                "\n");

            return question.Trim();
        }
    }
}