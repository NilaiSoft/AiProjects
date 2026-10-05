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
            int topK = 8)
        {
            if (
                string.IsNullOrWhiteSpace(
                    question))
            {
                return "سؤال وارد نشده است.";
            }

            question =
                question.Normalize()
                         .NormalizeText();

            List<SearchResult> results =
                await _search.SearchWithScoreAsync(
                    question,
                    topK);

            if (
                results == null ||
                results.Count == 0)
            {
                return
                    "اطلاعات مرتبطی در اسناد پیدا نشد.";
            }

            StringBuilder context =
                new StringBuilder();

            foreach (
                SearchResult result
                in results)
            {
                if (
                    result == null ||
                    result.Chunk == null)
                {
                    continue;
                }

                context.AppendLine(
                    "===== DOCUMENT CHUNK =====");

                context.AppendLine(
                    "منبع: " +
                    result.Chunk.FileName);

                context.AppendLine(
                    "Similarity: " +
                    result.Score.ToString("0.000"));

                context.AppendLine();

                context.AppendLine(
                    result.Chunk.Content);

                context.AppendLine(
                    "===== END CHUNK =====");

                context.AppendLine();
            }

            string prompt =
                BuildPrompt(
                    question,
                    context.ToString());

            string answer =
                await _chat.GenerateAsync(
                    prompt);

            if (
                string.IsNullOrWhiteSpace(
                    answer))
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
                "تو یک دستیار پاسخ‌گویی فارسی مبتنی بر اسناد هستی.");

            prompt.AppendLine();

            prompt.AppendLine(
                "قوانین بسیار مهم:");

            prompt.AppendLine(
                "1. فقط و فقط از اطلاعات موجود در بخش CONTEXT استفاده کن.");

            prompt.AppendLine(
                "2. از دانش قبلی خودت برای تکمیل پاسخ استفاده نکن.");

            prompt.AppendLine(
                "3. اگر پاسخ سؤال در CONTEXT وجود ندارد، دقیقاً بگو: اطلاعات کافی در اسناد وجود ندارد.");

            prompt.AppendLine(
                "4. اطلاعات موجود در Context را با اطلاعات خارج از Context ترکیب نکن.");

            prompt.AppendLine(
                "5. اگر چند بخش از Context به سؤال مربوط هستند، اطلاعات مرتبط آنها را با هم ترکیب کن.");

            prompt.AppendLine(
                "6. پاسخ را مستقیم و به زبان فارسی ارائه کن.");

            prompt.AppendLine(
                "7. از حدس، برداشت شخصی و اطلاعات ساختگی خودداری کن.");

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
                "پاسخ را فقط بر اساس Context ارائه کن.");

            prompt.AppendLine(
                "پاسخ نهایی:");

            return prompt.ToString();
        }
    }
}
