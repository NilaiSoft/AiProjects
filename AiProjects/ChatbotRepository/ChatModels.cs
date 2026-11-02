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
}