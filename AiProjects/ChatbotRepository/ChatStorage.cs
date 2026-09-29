using System;
using System.Collections.Generic;
using System.IO;
using System.Web.Script.Serialization;

namespace AiProjects
{
    public class ChatStorage
    {
        private readonly string _baseFolder;

        private readonly string _conversationsFolder;

        private readonly string _indexFile;

        private readonly JavaScriptSerializer _serializer;


        public ChatStorage()
        {
            _baseFolder =
                Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "ChatData");


            _conversationsFolder =
                Path.Combine(
                    _baseFolder,
                    "Conversations");


            _indexFile =
                Path.Combine(
                    _baseFolder,
                    "chats.json");


            _serializer =
                new JavaScriptSerializer();


            Directory.CreateDirectory(
                _baseFolder);

            Directory.CreateDirectory(
                _conversationsFolder);
        }


        // ===================================
        // Get all conversations
        // ===================================

        public List<ConversationInfo>
            GetConversations()
        {
            try
            {
                if (!File.Exists(_indexFile))
                {
                    return new List<ConversationInfo>();
                }


                string json =
                    File.ReadAllText(
                        _indexFile);


                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<ConversationInfo>();
                }


                var result =
                    _serializer.Deserialize<
                        List<ConversationInfo>>(
                            json);


                return result ??
                    new List<ConversationInfo>();
            }
            catch
            {
                return new List<ConversationInfo>();
            }
        }


        // ===================================
        // Save conversation list
        // ===================================

        private void SaveConversationIndex(
            List<ConversationInfo> conversations)
        {
            string json =
                _serializer.Serialize(
                    conversations);


            File.WriteAllText(
                _indexFile,
                json);
        }


        // ===================================
        // Create conversation
        // ===================================

        public ChatConversation
            CreateConversation(
                string title)
        {
            ChatConversation chat =
                new ChatConversation();


            chat.Id =
                Guid.NewGuid().ToString();


            chat.Title =
                string.IsNullOrWhiteSpace(title)
                    ? "گفتگوی جدید"
                    : title;


            chat.CreatedAt =
                DateTime.Now;


            chat.UpdatedAt =
                DateTime.Now;


            SaveConversation(chat);


            return chat;
        }


        // ===================================
        // Save conversation
        // ===================================

        public void SaveConversation(
            ChatConversation chat)
        {
            if (chat == null)
                return;


            chat.UpdatedAt =
                DateTime.Now;


            string file =
                Path.Combine(
                    _conversationsFolder,
                    chat.Id + ".json");


            string json =
                _serializer.Serialize(chat);


            File.WriteAllText(
                file,
                json);


            // Update index

            List<ConversationInfo>
                conversations =
                    GetConversations();


            ConversationInfo existing =
                conversations.Find(
                    x => x.Id == chat.Id);


            if (existing == null)
            {
                conversations.Add(
                    new ConversationInfo
                    {
                        Id = chat.Id,
                        Title = chat.Title,
                        CreatedAt = chat.CreatedAt,
                        UpdatedAt = chat.UpdatedAt
                    });
            }
            else
            {
                existing.Title =
                    chat.Title;

                existing.UpdatedAt =
                    chat.UpdatedAt;
            }


            conversations.Sort(
                delegate (
                    ConversationInfo a,
                    ConversationInfo b)
                {
                    return b.UpdatedAt.CompareTo(
                        a.UpdatedAt);
                });


            SaveConversationIndex(
                conversations);
        }


        // ===================================
        // Load conversation
        // ===================================

        public ChatConversation
            LoadConversation(string id)
        {
            try
            {
                string file =
                    Path.Combine(
                        _conversationsFolder,
                        id + ".json");


                if (!File.Exists(file))
                    return null;


                string json =
                    File.ReadAllText(file);


                return _serializer
                    .Deserialize<ChatConversation>(
                        json);
            }
            catch
            {
                return null;
            }
        }


        // ===================================
        // Delete conversation
        // ===================================

        public void DeleteConversation(
            string id)
        {
            string file =
                Path.Combine(
                    _conversationsFolder,
                    id + ".json");


            if (File.Exists(file))
            {
                File.Delete(file);
            }


            List<ConversationInfo>
                conversations =
                    GetConversations();


            conversations.RemoveAll(
                x => x.Id == id);


            SaveConversationIndex(
                conversations);
        }
    }
}
