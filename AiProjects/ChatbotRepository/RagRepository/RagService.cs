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
            int topK = 3)
        {
            if (string.IsNullOrWhiteSpace(question))
            {
                return "سؤال وارد نشده است.";
            }


            // 1. پیدا کردن مرتبط‌ترین Chunkها

            List<SearchResult> results =
                await _search.SearchWithScoreAsync(
                    question,
                    topK);


            if (results.Count == 0)
            {
                return
                    "اطلاعات مرتبطی در اسناد پیدا نشد.";
            }


            // 2. ساخت Context

            StringBuilder context =
                new StringBuilder();


            foreach (SearchResult result in results)
            {
                context.AppendLine(
                    "منبع: " +
                    result.Chunk.FileName);

                context.AppendLine(
                    result.Chunk.Content);

                context.AppendLine();

                context.AppendLine(
                    "--------------------");

                context.AppendLine();
            }


            // 3. ساخت Prompt

            string prompt =
                BuildPrompt(
                    question,
                    context.ToString());


            // 4. ارسال به LLM

            string answer =
                await _chat.GenerateAsync(
                    prompt);


            return answer;
        }


        //private string BuildPrompt(
        //    string question,
        //    string context)
        //{
        //    StringBuilder prompt =
        //        new StringBuilder();


        //    prompt.AppendLine(
        //        "تو یک سیستم پاسخگویی مبتنی بر اسناد هستی.");

        //    prompt.AppendLine();

        //    prompt.AppendLine(
        //        "قوانین:");

        //    prompt.AppendLine(
        //        "1. فقط بر اساس Context پاسخ بده.");

        //    prompt.AppendLine(
        //        "2. اگر پاسخ در Context وجود ندارد، صریحاً بگو اطلاعات کافی در اسناد وجود ندارد.");

        //    prompt.AppendLine(
        //        "3. اطلاعاتی که در Context نیست را حدس نزن.");

        //    prompt.AppendLine(
        //        "4. پاسخ را به زبان فارسی بده.");

        //    prompt.AppendLine(
        //        "5. پاسخ را واضح و مختصر ارائه کن.");

        //    prompt.AppendLine();

        //    prompt.AppendLine(
        //        "===== CONTEXT =====");

        //    prompt.AppendLine(
        //        context);

        //    prompt.AppendLine(
        //        "===== END CONTEXT =====");

        //    prompt.AppendLine();

        //    prompt.AppendLine(
        //        "سؤال کاربر:");

        //    prompt.AppendLine(
        //        question);

        //    prompt.AppendLine();

        //    prompt.AppendLine(
        //        "پاسخ:");

        //    return prompt.ToString();
        //}

        private string BuildPrompt(
    string question,
    string context)
        {
            StringBuilder prompt =
                new StringBuilder();

            prompt.AppendLine(
                "به سؤال کاربر فقط با استفاده از متن اسناد پاسخ بده.");

            prompt.AppendLine(
                "اگر جواب صریحاً یا با استنتاج مستقیم از متن قابل استخراج است، حتماً پاسخ بده.");

            prompt.AppendLine(
                "فقط وقتی بگو اطلاعات کافی وجود ندارد که واقعاً پاسخ در اسناد موجود نباشد.");

            prompt.AppendLine(
                "پاسخ را به زبان فارسی بده.");

            prompt.AppendLine();

            prompt.AppendLine("===== اسناد =====");

            prompt.AppendLine(context);

            prompt.AppendLine("===== پایان اسناد =====");

            prompt.AppendLine();

            prompt.AppendLine("سؤال:");

            prompt.AppendLine(question);

            prompt.AppendLine();

            prompt.AppendLine(
                "پاسخ را مستقیماً ارائه کن:");

            return prompt.ToString();
        }
    }
}