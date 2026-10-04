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

            // نورمالسازی متن پرسش
            question = question.Normalize().NormalizeText();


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
                "تو یک دستیار هوشمند فارسی هستی.");

            prompt.AppendLine(
                "وظیفه تو پاسخ دادن به سؤال کاربر بر اساس اسناد ارائه شده است.");

            prompt.AppendLine();

            prompt.AppendLine(
                "قوانین بسیار مهم:");

            prompt.AppendLine(
                "1. از اسناد زیر برای پیدا کردن اطلاعات مرتبط با سؤال استفاده کن.");

            prompt.AppendLine(
                "2. بعد از خواندن اسناد، خودت یک پاسخ طبیعی و مستقیم تولید کن.");

            prompt.AppendLine(
                "3. متن اسناد را صرفاً کپی نکن.");

            prompt.AppendLine(
                "4. فقط اطلاعاتی را بیان کن که از اسناد قابل استخراج است.");

            prompt.AppendLine(
                "5. اگر پاسخ در اسناد وجود ندارد، بگو: اطلاعات کافی در اسناد وجود ندارد.");

            prompt.AppendLine(
                "6. پاسخ را به زبان فارسی بده.");

            prompt.AppendLine(
                "7. پاسخ را مختصر، واضح و مستقیم ارائه کن.");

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
                "اکنون سؤال را با استفاده از Context پاسخ بده.");

            prompt.AppendLine(
                "پاسخ نهایی:");

            return prompt.ToString();
        }
    }
}