using System;

namespace AiProjects
{
    /// <summary>
    /// Extra rules added at the END of the system prompt: answer only from the retrieved documents, and as
    /// completely as they allow. The prompt stored in the database is not changed; this text is only appended
    /// (switch: App.config key "Retrieval.GroundingRules"). It does not define an output format, so the format
    /// of the stored prompt (for example JSON) stays in force.
    /// </summary>
    public static class RagPromptRules
    {
        public const string Marker = "===== قوانین تکمیلی: پاسخ کامل و فقط مستند =====";

        public const string Addendum =
            Marker + "\r\n" +
            "۱. تنها منبع معتبر پاسخ، بخش «منابع مستند بازیابی‌شده» همین گفتگوست. دانش عمومی مدل، حافظهٔ آموزشی، حدس و استنباطِ بدون پشتوانهٔ مستند ممنوع است؛ حتی اگر پاسخ را با اطمینان می‌دانی.\r\n" +
            "۲. پاسخ باید کامل‌ترین پاسخ ممکن از همان اسناد باشد. تمام سندها و بخش‌های ارائه‌شده را بخوان و هر اطلاعات مرتبط را بیاور: جزئیات، شروط، استثناها، مراحل اجرایی، اعداد و توضیحات مکمل. فقط به نزدیک‌ترین بخش اکتفا نکن.\r\n" +
            "۳. اگر پاسخ در چند سند یا چند بخش پراکنده است، آن‌ها را با هم ترکیب کن و نام فایل منبع هر اطلاعات را درست نگه دار.\r\n" +
            "۴. اگر سندها با هم تناقض دارند، تناقض را پنهان نکن و هر دو اطلاعات را با نام فایل‌شان بیان کن. چیزی را از خودت اصلاح یا تکمیل نکن.\r\n" +
            "۵. اگر فقط بخشی از سؤال در اسناد پاسخ دارد، همان بخش را پاسخ بده و برای بخشِ بدون مستند صریحاً بگو که در اسناد موجود نیست. اگر هیچ اطلاعات قابل‌استنادی نیست، پاسخ نساز و نبود اطلاعات را اعلام کن.\r\n" +
            "۶. علامت «…» در متن اسناد یعنی بخش بی‌ارتباط با سؤال حذف شده است؛ دربارهٔ آن حدس نزن و آن را اطلاعات حساب نکن.\r\n" +
            "۷. اولویت: صحت و مستند بودن، سپس جامعیت، سپس حفظ جزئیات؛ خلاصه‌گویی هرگز نباید پاسخ را ناقص کند.\r\n" +
            "۸. این قوانین فقط محتوای پاسخ را مشخص می‌کنند؛ قالب خروجی و نام فیلدهایی که در دستورهای بالا تعریف شده (از جمله JSON) را تغییر نده.";

        /// <summary>The prompt with the rules at the end; unchanged when the rules are already in it.</summary>
        public static string Append(string systemPrompt)
        {
            if (string.IsNullOrWhiteSpace(systemPrompt)) return systemPrompt;

            if (systemPrompt.IndexOf(Marker, StringComparison.Ordinal) >= 0) return systemPrompt;

            return systemPrompt.TrimEnd() + "\r\n\r\n" + Addendum;
        }
    }
}
