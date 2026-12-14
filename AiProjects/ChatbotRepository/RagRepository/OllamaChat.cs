using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace AiProjects
{
    public class OllamaChat
    {
        private readonly HttpClient _client;

        private const string Url =
            "http://127.0.0.1:11434/api/generate";

        private const string Model =
            "llama3.1:8b";

        public OllamaChat()
        {
            _client = new HttpClient();

            _client.Timeout =
                TimeSpan.FromMinutes(10);
        }

        public async Task<string> GenerateAsync(
            string prompt)
        {
            // مدل انتخاب‌شده در فرم «مدل‌های زبانی»؛ اگر مدلی فعال نباشد، کد قبلی اجرا می‌شود.
            LlmModelEntry active = LlmSettings.Load().GetActive();

            if (active != null)
            {
                return await LlmChatClient.ChatAsync(
                    active,
                    new System.Collections.Generic.List<System.Collections.Generic.KeyValuePair<string, string>>
                    {
                        new System.Collections.Generic.KeyValuePair<string, string>("user", prompt)
                    },
                    600);
            }

            JavaScriptSerializer serializer =
                new JavaScriptSerializer();

            serializer.MaxJsonLength =
                int.MaxValue;

            ChatRequest request =
                new ChatRequest
                {
                    model = Model,
                    prompt = prompt,
                    stream = false
                };

            string json =
                serializer.Serialize(request);

            using (StringContent content =
                   new StringContent(
                       json,
                       Encoding.UTF8,
                       "application/json"))
            {
                HttpResponseMessage response =
                    await _client.PostAsync(
                        Url,
                        content);

                string responseJson =
                    await response.Content
                        .ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        response.StatusCode +
                        "\r\n" +
                        responseJson);
                }

                ChatResponse2 result =
                    serializer.Deserialize<ChatResponse2>(
                        responseJson);

                if (result == null ||
                    string.IsNullOrWhiteSpace(result.Answer))
                {
                    throw new Exception(
                        "پاسخی از Ollama دریافت نشد.");
                }

                return result.Answer;
            }
        }
    }

    public class ChatRequest
    {
        public string model { get; set; }

        public string prompt { get; set; }

        public bool stream { get; set; }
    }

    public class ChatResponse
    {
        public string response { get; set; }

        public bool done { get; set; }
    }

    public class ChatResponse2
    {
        public string ChatTitle { get; set; }

        public bool IsValid { get; set; }

        public string Status { get; set; }

        public string Reason { get; set; }

        public string ClarificationQuestion { get; set; }

        public string Answer { get; set; }
    }
}