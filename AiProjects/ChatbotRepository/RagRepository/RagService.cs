using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace AiProjects
{
    public class RagService
    {
        private readonly SemanticSearch _search;
        private readonly OllamaChat _chat;
        public RagService(
            SemanticSearch search,
            OllamaChat chat)
        {
            _search = search;
            _chat = chat;
        }

        public async Task<string> AskAsync(
            string question,
            int topK = 5)
        {
            if (string.IsNullOrWhiteSpace(question))
            {
                return "سؤال وارد نشده است.";
            }

            question =
                question.Normalize().NormalizeText();

            // =========================================
            // SEARCH
            // =========================================

            List<SearchResult> results =
                await _search.SearchWithScoreAsync(
                    question,
                    topK);

            if (results == null ||
                results.Count == 0)
            {
                return
                    "اطلاعات مرتبطی در اسناد پیدا نشد.";
            }

            // =========================================
            // SCORE FILTER
            // =========================================

            const double minimumScore = 0.65;

            List<SearchResult> filteredResults =
                results.FindAll(
                    x => x.Score >= minimumScore);

            if (filteredResults.Count == 0)
            {
                return
                    "اطلاعات کافی در اسناد وجود ندارد.";
            }

            // =========================================
            // BUILD CONTEXT
            // =========================================

            StringBuilder context =
                new StringBuilder();

            foreach (
                SearchResult result
                in filteredResults)
            {
                context.AppendLine(
                    "SOURCE:");

                context.AppendLine(
                    result.Chunk.Content);

                context.AppendLine();

                context.AppendLine(
                    "--------------------");

                context.AppendLine();
            }

            // =========================================
            // BUILD PROMPT
            // =========================================

            string prompt =
                BuildPrompt(
                    question,
                    context.ToString());

            // =========================================
            // SEND TO LOCAL OLLAMA
            // =========================================

            string answer =
                await _chat.GenerateAsync(
                    prompt);

            if (string.IsNullOrWhiteSpace(answer))
            {
                return
                    "پاسخی از سیستم دریافت نشد.";
            }

            return answer.Trim();
        }

        private string BuildPrompt(
            string question,
            string context)
        {
            StringBuilder prompt =
                new StringBuilder();

            prompt.AppendLine(
                "تو یک سیستم پرسش و پاسخ مبتنی بر اسناد هستی.");

            prompt.AppendLine(
                "فقط و فقط از اطلاعات موجود در CONTEXT استفاده کن.");

            prompt.AppendLine();

            prompt.AppendLine(
                "قوانین:");

            prompt.AppendLine(
                "1. پاسخ باید فقط بر اساس CONTEXT باشد.");

            prompt.AppendLine(
                "2. اطلاعات موجود در CONTEXT را انکار نکن.");

            prompt.AppendLine(
                "3. اگر پاسخ سؤال مستقیماً یا با ترکیب اطلاعات موجود در CONTEXT قابل استخراج است، پاسخ بده.");

            prompt.AppendLine(
                "4. اطلاعاتی که در CONTEXT وجود ندارد را اضافه نکن.");

            prompt.AppendLine(
                "5. حدس و اطلاعات عمومی خارج از CONTEXT ممنوع است.");

            prompt.AppendLine(
                "6. اگر اطلاعات کافی برای پاسخ وجود ندارد، دقیقاً بگو: اطلاعات کافی در اسناد وجود ندارد.");

            prompt.AppendLine(
                "7. پاسخ را به زبان فارسی بده.");

            prompt.AppendLine(
                "8. پاسخ را مستقیم و مختصر بده.");

            prompt.AppendLine(
                "9. نیازی به ذکر SOURCE یا توضیح درباره فرآیند جستجو نیست.");

            prompt.AppendLine();

            prompt.AppendLine(
                "===== CONTEXT =====");

            prompt.AppendLine(
                context);

            prompt.AppendLine(
                "===== END CONTEXT =====");

            prompt.AppendLine();

            prompt.AppendLine(
                "===== QUESTION =====");

            prompt.AppendLine(
                question);

            prompt.AppendLine(
                "===== END QUESTION =====");

            prompt.AppendLine();

            prompt.AppendLine(
                "پاسخ نهایی:");

            return prompt.ToString();
        }
    }
}
