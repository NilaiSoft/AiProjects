using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Script.Serialization;

namespace AiProjects
{
    public class ChatMemory
    {
        private readonly string _filePath;

        private readonly JavaScriptSerializer _serializer;

        public ChatMemory()
        {
            _filePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "chat_history.json"
            );

            _serializer =
                new JavaScriptSerializer();
        }

        // ============================
        // Save
        // ============================

        public void Save(List<OllamaMessage> messages)
        {
            try
            {
                string json =
                    _serializer.Serialize(messages);

                File.WriteAllText(
                    _filePath,
                    json
                );
            }
            catch
            {
                // در صورت خطا، برنامه متوقف نشود
            }
        }

        // ============================
        // Load
        // ============================

        public List<OllamaMessage> Load()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    return new List<OllamaMessage>();
                }

                string json =
                    File.ReadAllText(_filePath);

                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<OllamaMessage>();
                }

                var messages =
                    _serializer.Deserialize<List<OllamaMessage>>(
                        json
                    );

                if (messages == null)
                {
                    return new List<OllamaMessage>();
                }

                return messages;
            }
            catch
            {
                return new List<OllamaMessage>();
            }
        }

        // ============================
        // Clear
        // ============================

        public void Clear()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    File.Delete(_filePath);
                }
            }
            catch
            {
            }
        }
    }
}