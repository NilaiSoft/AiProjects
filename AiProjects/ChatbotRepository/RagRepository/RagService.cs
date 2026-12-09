using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiProjects
{
    public class RagResponse
    {
        public string Answer { get; set; }

        public List<string> Sources { get; set; }

        public RagResponse()
        {
            Sources =
                new List<string>();
        }
    }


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


        public async Task<RagResponse> AskAsync(
            string question,
            int topK = 5)
        {
            RagResponse response =
                new RagResponse();


            if (
                string.IsNullOrWhiteSpace(
                    question))
            {
                response.Answer =
                    "سؤال وارد نشده است.";

                return response;
            }


            // =========================================
            // NORMALIZE QUESTION
            // =========================================

            question =
                question
                    .Normalize()
                    .NormalizeQuestionText();
            //.NormalizeText();


            // =========================================
            // SEARCH
            // =========================================

            // Hybrid = BM25 + vector (RRF). Falls back to vector-only
            // when Rag.UseHybridSearch is false in App.config.
            List<SearchResult> results =
                RagSettings.UseHybridSearch
                    ? await _search.HybridSearchAsync(
                        question,
                        topK,
                        RagSettings.CandidateCount)
                    : await _search.SearchWithScoreAsync(
                        question,
                        topK,
                        RagSettings.CandidateCount);


            if (
                results == null ||
                results.Count == 0)
            {
                response.Answer =
                    "اطلاعات مرتبطی در اسناد پیدا نشد.";

                return response;
            }


            // =========================================
            // SCORE FILTER
            // =========================================

            // The gate uses the cosine similarity (SemanticScore), not the
            // fused RRF Score, because RRF values are tiny and only meant
            // for ordering. A chunk that also matched by keywords (BM25)
            // may pass with a slightly lower similarity.

            double minimumScore =
                RagSettings.MinSemanticScore;

            double minimumScoreWithKeyword =
                Math.Min(
                    minimumScore,
                    RagSettings.MinSemanticScoreWithKeywordMatch);


            List<SearchResult> filteredResults =
                results.FindAll(
                    x =>
                        x != null &&
                        x.Chunk != null &&
                        (x.SemanticScore >= minimumScore ||
                         (x.KeywordScore > 0 &&
                          x.SemanticScore >= minimumScoreWithKeyword)));


            if (
                filteredResults.Count == 0)
            {
                response.Answer =
                    "اطلاعات کافی در اسناد وجود ندارد.";

                return response;
            }


            // =========================================
            // COLLECT SOURCES
            // =========================================

            response.Sources =
                filteredResults
                    .Where(
                        x =>
                            x.Chunk != null &&
                            !string.IsNullOrWhiteSpace(
                                x.Chunk.FileName))
                    .Select(
                        x =>
                            x.Chunk.FileName)
                    .Distinct()
                    .ToList();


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
            // SEND TO OLLAMA
            // =========================================

            string answer =
                await _chat.GenerateAsync(
                    prompt);


            if (
                string.IsNullOrWhiteSpace(
                    answer))
            {
                response.Answer =
                    "پاسخی از سیستم دریافت نشد.";

                return response;
            }


            response.Answer =
                answer.Trim();


            return response;
        }


        // =========================================
        // BUILD PROMPT
        // =========================================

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