using System;
using System.Collections.Generic;

namespace AiProjects
{
    public class ChatMessage
    {
        public string role { get; set; }

        public string content { get; set; }

        public DateTime date { get; set; }

        public string sources { get; set; }
    }


    public class ChatConversation
    {
        public string Id { get; set; }

        public string Title { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }

        public List<ChatMessage> Messages { get; set; }


        public ChatConversation()
        {
            Messages =
                new List<ChatMessage>();
        }
    }


    public class ConversationInfo
    {
        public string Id { get; set; }

        public string Title { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }


    // ============================
    // Ollama
    // ============================

    public class OllamaRequest
    {
        public string model { get; set; }

        public List<OllamaMessage> messages { get; set; }

        public bool stream { get; set; }

        public string format { get; set; }

        public OllamaOptions options { get; set; }
    }

    public class OllamaOptions
    {
        public double Temperature { get; set; } = 0.0;
        public double TopP { get; set; } = 0.8;
        public int TopK { get; set; } = 40;
        public int NumPredict { get; set; } = 2048;
    }


    public class OllamaMessage
    {
        public string role { get; set; }

        public string content { get; set; }
    }


    public class OllamaResponse
    {
        public string model { get; set; }

        public OllamaMessage message { get; set; }

        public bool done { get; set; }
    }

    public class BotResponse
    {
        public string ChatTitle { get; set; }
        public bool is_valid { get; set; }
        public string status { get; set; }
        public string reason { get; set; }
        public string answer { get; set; }
        public string clarification_question { get; set; }
        public MessageData message { get; set; }
        public List<string> sources { get; set; }
    }

    public class MessageData
    {
        public string content { get; set; }
    }
}