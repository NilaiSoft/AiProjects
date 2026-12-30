using AiProjects.Database.Models;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace AiProjects
{
    public partial class frmMyDocumentChatbot_New : Form
    {
        // =========================================
        // FIELDS
        // =========================================
        private IMessageFilter _chatWheelFilter;
        private HttpClient _httpClient;

        private ChatStorage _storage;

        private ChatConversation _currentChat;


        private const string OllamaUrl = "http://127.0.0.1:11434/api/chat";


        private const string Model = "llama3.1:8b";

        private string databaseFile { get; set; }

        private QdrantService _qdrant;
        private OllamaEmbedding _embedding;
        private TextChunker _chunker;
        private KnowledgeIndexer _indexer;

        // =========================================
        // CONSTRUCTOR
        // =========================================
        private void InitializeRagServices()
        {
            _qdrant = new QdrantService();

            _embedding = new OllamaEmbedding();

            _chunker = new TextChunker(1000, 150);

            _indexer = new KnowledgeIndexer(
                _chunker,
                _embedding,
                _qdrant);
        }

        public frmMyDocumentChatbot_New()
        {
            InitializeComponent();
            ApplyVisualPolish();   // visual helpers live in the Designer partial (kept out of InitializeComponent)
            ApplyTheme(LlmSettings.Load().DarkTheme);
            LoadModelSwitcher();
            InitializeRagServices();
            flowLayoutPanel1.AutoScroll = true;
            _chatWheelFilter = new ChatWheelMessageFilter(flowLayoutPanel1);
            Application.AddMessageFilter(_chatWheelFilter);
            this.FormClosed += (s, e) =>
            {
                Application.RemoveMessageFilter(_chatWheelFilter);
            };
            ControlHelper.AttachContextMenuToAllTextBoxes(this);
            // =====================================
            // HTTP CLIENT
            // =====================================

            _httpClient = new HttpClient();

            _httpClient.Timeout = TimeSpan.FromMinutes(20);


            // =====================================
            // CHAT STORAGE
            // =====================================

            _storage = new ChatStorage("aiChatDocument");


            // =====================================
            // LOAD CONVERSATIONS
            // =====================================

            LoadConversations();


            // =====================================
            // OPEN FIRST CHAT
            // =====================================

            if (lstChats.Items.Count == 0)
            {
                CreateNewChat();
            }
            else
            {
                ConversationInfo info = lstChats.Items[0] as ConversationInfo;


                if (info != null)
                {
                    //OpenChat(info.Id);
                }
            }

            databaseFile = Path.Combine(Application.StartupPath, "Data", "knowledge.db");
        }

        private string LoadSystemPrompt()
        {
            string databaseFile = Path.Combine(
                Application.StartupPath,
                "Data",
                "knowledge.db");

            using (SQLiteConnection connection =
                new SQLiteConnection(
                    "Data Source=" + databaseFile + ";Version=3;"))
            {
                connection.Open();

                string sql = @"
            SELECT PromptText
            FROM SystemPrompts
            WHERE IsActive = 1
            LIMIT 1;";

                using (SQLiteCommand command =
                    new SQLiteCommand(sql, connection))
                {
                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        throw new Exception(
                            "هیچ System Prompt فعالی در دیتابیس وجود ندارد.");
                    }

                    return result.ToString();
                }
            }
        }

        // =========================================
        // LOAD CONVERSATIONS
        // =========================================

        private void LoadConversations()
        {
            lstChats.Items.Clear();


            List<ConversationInfo> conversations = _storage.GetConversations();


            foreach (ConversationInfo chat in conversations)
            {
                lstChats.Items.Add(chat);
            }
        }


        // =========================================
        // NEW CHAT
        // =========================================

        private void BtnNewChat_Click(object sender, EventArgs e)
        {
            CreateNewChat();
        }


        private void CreateNewChat()
        {
            ChatConversation chat = _storage.CreateConversation("گفتگوی جدید");


            _currentChat = chat;


            LoadConversations();


            SelectChat(chat.Id);


            txtMessage.Clear();


            lblStatus.Text = "● آماده";


            lblStatus.ForeColor = Color.LightGreen;


            txtMessage.Focus();
        }


        // =========================================
        // SELECT CHAT
        // =========================================

        private void SelectChat(string id)
        {
            for (int i = 0; i < lstChats.Items.Count; i++)
            {
                ConversationInfo info = lstChats.Items[i] as ConversationInfo;

                if (info != null && info.Id == id)
                {
                    lstChats.SelectedIndex = i;

                    return;
                }
            }
        }


        // =========================================
        // OPEN CHAT
        // =========================================

        private void LstChats_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConversationInfo info = lstChats.SelectedItem as ConversationInfo;

            if (info == null)
                return;

            OpenChat(info.Id);
        }


        private void OpenChat(string id)
        {
            ChatConversation chat = _storage.LoadConversation(id);

            if (chat == null)
                return;

            _currentChat = chat;

            this.Text = chat.Title;
            // پاک کردن پیام‌های گفتگوی قبلی
            flowLayoutPanel1.SuspendLayout();

            try
            {
                flowLayoutPanel1.Controls.Clear();

                foreach (ChatMessage message in chat.Messages)
                {
                    if (message.role == "user")
                    {
                        AddUserMessage(message.content, message);
                    }
                    else if (message.role == "assistant")
                    {
                        AddBotMessage(
                            message.content,
                            message.sources ?? "");
                    }
                }
            }
            finally
            {
                flowLayoutPanel1.ResumeLayout(true);
            }

            lblStatus.Text = "● آماده";
            lblStatus.ForeColor = Color.LightGreen;

            ScrollChatToBottom();

            txtMessage.Focus();
        }


        // =========================================
        // DELETE CHAT
        // =========================================

        private void BtnDeleteChat_Click(object sender, EventArgs e)
        {
            if (_currentChat == null)
                return;

            DialogResult result =
                MessageBox.Show(
                    $"{_currentChat.Title}\n\n\nاین گفتگو حذف شود؟",
                    "حذف گفتگو",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);


            if (result != DialogResult.Yes)
            {
                return;
            }


            string id = _currentChat.Id;


            _storage.DeleteConversation(id);


            _currentChat = null;


            LoadConversations();


            if (lstChats.Items.Count > 0)
            {
                lstChats.SelectedIndex =
                    0;
            }
            else
            {
                CreateNewChat();
            }
        }


        // =========================================
        // SEND BUTTON
        // =========================================

        private async void BtnSend_Click(object sender, EventArgs e)
        {
            string text = txtMessage.Text.Trim();
            //await TestSemanticSearchDetailed();
            if (_currentChat == null)
                CreateNewChat();
            await SendMessageAsync(text);
        }


        // =========================================
        // ENTER KEY
        // =========================================

        private async void TxtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Shift && e.KeyCode == Keys.Enter)
            {
                // اضافه کردن خط جدید در محل کرسر
                int selectionIndex = txtMessage.SelectionStart;
                txtMessage.Text = txtMessage.Text.Insert(selectionIndex, Environment.NewLine);
                txtMessage.SelectionStart = selectionIndex + Environment.NewLine.Length;

                // جلوگیری از صدای بوق و پردازش پیش‌فرض دکمه Enter
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                //string text = txtMessage.Text.Trim();
                //await SendMessageAsync(text);
                BtnSend_Click(e, null);
            }
        }


        // =========================================
        // SEND MESSAGE
        // =========================================

        private async Task SendMessageAsync(string text)
        {
            if (_currentChat == null)
                return;


            if (string.IsNullOrWhiteSpace(text))
            {
                return;
            }


            // =====================================
            // CLEAR INPUT
            // =====================================

            txtMessage.Clear();


            // =====================================
            // DISPLAY USER MESSAGE
            // =====================================

            var userMessage = new ChatMessage
            {
                role = "user",

                content = text,

                date = DateTime.Now
            };

            AddUserMessage(text, userMessage);


            // =====================================
            // SAVE USER MESSAGE
            // =====================================

            _currentChat.Messages.Add(userMessage);

            //var rtb = new List<string>();
            //foreach (Control parentControl in flowLayoutPanel1.Controls)
            //    foreach (Control control in parentControl.Controls)
            //    {
            //        if (control.GetType() == typeof(RichTextBox))
            //        {
            //            rtb.Add(control.Text);
            //        }
            //    }

            //_currentChat.Messages.Add(new ChatMessage
            //{
            //    role = "assistant",

            //    content = string.Join(",", rtb.SelectMany(x => x.Trim().Split(','))),

            //    date = DateTime.Now
            //});

            // =====================================
            // CREATE CHAT TITLE
            // =====================================

            if (_currentChat.Messages.Count == 1)
            {
                _currentChat.Title = CreateTitle(text);
            }


            _storage.SaveConversation(_currentChat);


            // =====================================
            // DISABLE UI
            // =====================================

            btnSend.Enabled = false;

            txtMessage.Enabled = false;


            //lblStatus.Text =
            //    "● در حال جستجو در اسناد...";


            lblStatus.Text = "● در حال آماده‌سازی پاسخ...";

            lblStatus.ForeColor = Color.Gold;

            try
            {
                // =================================
                // RAG
                // =================================

                //string answer = await AskRagAsync(text);

                // =====================================
                // STEP 1: ANALYZE USER QUESTION
                // =====================================


                // =====================================
                // STEP 2: CHECK QUESTION COMPLETENESS
                // =====================================



                // =====================================
                // STEP 3: SEND COMPLETE QUESTION TO RAG
                // =====================================

                // The answer is shown piece by piece while the model writes it; the live bubble
                // is replaced by the normal message (with sources and copy button) at the end.
                BotResponse answer;

                // An answer bubble with a loading indicator appears right after the question;
                // it turns into the live (streaming) bubble and finally into the answer.
                ShowPendingAnswer(-1);

                // The chat title is applied live as soon as the model has written "ChatTitle".
                BeginLiveTitle(_currentChat.Messages.Count == 1 ? _currentChat : null);

                try
                {
                    // Switch: "نمایش تیکه‌تیکهٔ پاسخ" in the model settings form.
                    bool showLive = LlmSettings.Load().StreamAnswer;

                    answer = await AskRagWithSourceAsync(
                        text,
                        showLive ? (Action<string>)UpdateLiveAnswer : null);
                }
                catch
                {
                    // On an error the live bubble goes away; the normal error handling follows.
                    RemoveLiveAnswer();
                    throw;
                }
                finally
                {
                    EndLiveTitle();
                }


                // =================================
                // DISPLAY AI MESSAGE
                // =================================

                // The final message is added BEFORE the live bubble is removed, inside one layout
                // pass, so the chat does not shrink, flicker or jump in between.
                flowLayoutPanel1.SuspendLayout();

                try
                {
                    AddBotMessage(answer.message.content, string.Join(",", answer.sources));
                }
                finally
                {
                    RemoveLiveAnswer();
                    flowLayoutPanel1.ResumeLayout(true);
                }

                ScrollChatToBottom();

                // =================================
                // SAVE AI MESSAGE
                // =================================

                _currentChat.Messages.Add(
                    new ChatMessage
                    {
                        role = "assistant",
                        content = answer.message.content,
                        sources = string.Join(",", answer.sources),
                        date = DateTime.Now,
                    });


                if (_currentChat.Messages.Count == 2)
                {
                    ApplyChatTitle(_currentChat, CreateTitle(answer.ChatTitle));
                }

                _storage.SaveConversation(_currentChat);

                // =================================
                // REFRESH CHAT LIST
                // =================================

                //LoadConversations();


                SelectChat(_currentChat.Id);


                lblStatus.Text = "● آماده";


                lblStatus.ForeColor = Color.LightGreen;
            }
            catch (Exception ex)
            {
                RemovePendingAnswer();

                AddBotMessage("❌ خطا در اجرای RAG:\r\n\r\n" + ex.Message, "");

                lblStatus.Text = "● خطا";

                lblStatus.ForeColor = Color.Red;
            }
            finally
            {
                // =================================
                // ENABLE UI
                // =================================

                btnSend.Enabled = true;


                txtMessage.Enabled = true;

                txtMessage.Focus();
            }
        }


        // =========================================
        // CREATE TITLE
        // =========================================

        private string CreateTitle(
            string text)
        {
            if (text.Length <= 30)
                return text;


            return text.Substring(0, 30) + "...";
        }


        // =========================================
        // RAG
        // =========================================

        private async Task<string> AskRagAsync(string question)
        {
            // =====================================
            // VECTOR FILE
            // =====================================

            string vectorFile = Path.Combine(Application.StartupPath, "Data", "vectors.json");


            // =====================================
            // CHECK VECTOR FILE
            // =====================================

            if (!File.Exists(vectorFile))
            {
                throw new FileNotFoundException(
                    "فایل vectors.json پیدا نشد.\r\n\r\n" +
                    "ابتدا اسناد را Index کنید.",
                    vectorFile);
            }


            // =====================================
            // EMBEDDING
            // =====================================

            OllamaEmbedding embedding = new OllamaEmbedding();


            // =====================================
            // VECTOR STORE
            // =====================================

            LocalVectorStore store = new LocalVectorStore(vectorFile);


            // =====================================
            // SEMANTIC SEARCH
            // =====================================

            SemanticSearch search = new SemanticSearch(embedding, store);


            // =====================================
            // OLLAMA CHAT
            // =====================================

            OllamaChat chat = new OllamaChat();


            // =====================================
            // RAG SERVICE
            // =====================================

            RagService rag = new RagService(search, chat);


            // =====================================
            // ASK RAG
            // =====================================

            //string answer =
            //    await rag.AskAsync(
            //        question,
            //        8);



            //if (
            //    string.IsNullOrWhiteSpace(
            //        answer))
            //{
            //    return "پاسخی از سیستم دریافت نشد.";
            //}


            //return answer;

            var result = await rag.AskAsync(question, 8);

            var output = new StringBuilder();

            output.AppendLine(result.Answer);

            if (
                result.Sources != null &&
                result.Sources.Count > 0)
            {
                output.AppendLine();
                output.AppendLine("📚 منابع:");

                foreach (string source in result.Sources)
                {
                    output.AppendLine(
                        "• " + source);
                }
            }

            return output.ToString();
        }

        private string _lastContextChatId;
        private List<KnowledgeChunk> _lastContextChunks = new List<KnowledgeChunk>();

        private static string NormalizeForCompare(string text)
        {
            return string.Join(" ", Bm25Ranker.Tokenize(text ?? string.Empty));
        }

        // Words that show a message depends on the earlier conversation.
        private static readonly string[] FollowUpStarts =
        {
            "غیر", "بجز", "جز", "و", "همچنین", "بیشتر", "ادامه", "پس", "یعنی", "اون", "آن", "این",
            "همون", "همین", "بعدی", "قبلی", "گزینه", "مورد", "او", "وی"
        };

        private static bool IsFollowUpLike(string question)
        {
            if (string.IsNullOrWhiteSpace(question)) return false;

            string[] words = question.Replace('\u200C', ' ').Replace('?', ' ').Replace('؟', ' ')
                .Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

            if (words.Length == 0 || words.Length > 8) return false;

            // "غیر از برنامه نویسی", "و بقیه؟", "گزینه 2 رو توضیح بده", ...
            return FollowUpStarts.Contains(words[0]) ||
                   words.Any(w => w == "گزینه" || w == "بعدی" || w == "قبلی" || w == "همون" || w == "اون");
        }

        // =========================================
        // FOLLOW-UP QUESTION -> STANDALONE SEARCH QUERY
        // =========================================
        // The retrieval only sees the text it is given. "گزینه 2 رو توضیح بده" has no
        // topic words, so the right chunks are not found. When the chat has history, one
        // short model call resolves such references (like ChatGPT does). Any failure
        // returns the original question, so nothing can break.
        private async Task<string> BuildStandaloneQuestionAsync(string question)
        {
            try
            {
                // ابتدا ارجاعات عددی را بدون نیاز به LLM حل کن
                string resolvedQuestion;

                if (TryResolveNumberedReference(
                    question,
                    out resolvedQuestion))
                {
                    return resolvedQuestion;
                }

                // The current question is already the last message of the chat.
                int historyCount = Math.Max(0, _currentChat.Messages.Count - 1);

                var history = new List<ChatMessage>();

                for (int i = historyCount - 1; i >= 0 && history.Count < 4; i--)
                {
                    ChatMessage m = _currentChat.Messages[i];

                    if (m == null || string.IsNullOrWhiteSpace(m.content)) continue;
                    if (m.role != "user" && m.role != "assistant") continue;

                    history.Insert(0, m);
                }

                if (history.Count == 0)
                    return question;

                // A long question that names its own subject needs no rewrite: this saves one model
                // call per question (switch: Retrieval.SkipRewriteForStandalone, default true).
                string skipRaw = System.Configuration.ConfigurationManager.AppSettings["Retrieval.SkipRewriteForStandalone"];
                bool skipStandalone = !string.Equals(skipRaw, "false", StringComparison.OrdinalIgnoreCase);

                if (skipStandalone &&
                    !IsFollowUpLike(question) &&
                    question.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length >= 6)
                {
                    System.Diagnostics.Debug.WriteLine("[REWRITE] skipped: question is standalone");

                    return question;
                }

                var transcript = new StringBuilder();

                foreach (ChatMessage m in history)
                {
                    string text = m.content.Trim();

                    if (text.Length > 1200)
                        text = text.Substring(0, 1200) + "…";

                    transcript.AppendLine(m.role + ": " + text);
                }

                var messages = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("system",
                        "Rewrite the user's LAST message as one standalone search query. " +
                        "A message that is short, has no subject, or starts with a connective or an exclusion " +
                        "(for example \"other than X\", \"and Y?\", \"more\", \"option 2\", \"that one\", \"him\") " +
                        "is NOT standalone: you MUST add the person, topic and key terms from the previous user " +
                        "question and answer. " +
                        "Example: previous question \"list Ali's skills\", last message \"other than programming\" " +
                        "=> \"Ali's skills other than programming\". " +
                        "Keep the same language as the last message. Do not answer the question. " +
                        "Only if the last message already names its own subject, output it unchanged. " +
                        "Output only the query, on one line, with no quotes or explanation."),
                    new KeyValuePair<string, string>("user",
                        "Conversation:\n" + transcript +
                        "\nLast message: " + question)
                };

                // Same model as the answers; no active model = the built-in Ollama model.
                LlmModelEntry model = LlmSettings.Load().GetActive() ??
                    new LlmModelEntry { Url = OllamaUrl, Model = Model };

                string rewritten = await LlmChatClient.ChatAsync(model, messages, 60);

                rewritten = (rewritten ?? "")
                    .Replace("\r", " ").Replace("\n", " ")
                    .Trim().Trim('"', '\'', '«', '»').Trim();

                if (rewritten.Length == 0 || rewritten.Length > 400)
                    rewritten = question;

                // A small model sometimes returns the message unchanged. For a message that
                // clearly depends on the conversation, prefix the previous user question so the
                // topic is never lost.
                if (IsFollowUpLike(question) &&
                    NormalizeForCompare(rewritten) == NormalizeForCompare(question))
                {
                    ChatMessage lastUser = history.LastOrDefault(m => m.role == "user");

                    if (lastUser != null)
                    {
                        string previous = lastUser.content.Trim();

                        if (previous.Length > 300) previous = previous.Substring(0, 300);

                        rewritten = previous + " " + question;
                    }
                }

                System.Diagnostics.Debug.WriteLine(
                    "[REWRITE] \"" + question + "\" -> \"" + rewritten + "\"");

                return rewritten;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[REWRITE] skipped: " + ex.Message);

                return question;
            }
        }

        // =========================================
        // QUICK MODEL SWITCH (header): Ollama <-> OpenRouter, any saved model
        // =========================================
        private bool _loadingModels;

        private void LoadModelSwitcher()
        {
            _loadingModels = true;

            try
            {
                LlmSettings saved = LlmSettings.Load();
                LlmModelEntry active = saved.GetActive();

                cmbActiveModel.Items.Clear();

                foreach (LlmModelEntry entry in saved.Models)
                    cmbActiveModel.Items.Add(entry);

                if (cmbActiveModel.Items.Count == 0)
                {
                    cmbActiveModel.Items.Add("Ollama (پیش‌فرض)");
                    cmbActiveModel.SelectedIndex = 0;
                    cmbActiveModel.Enabled = false;
                }
                else
                {
                    cmbActiveModel.Enabled = true;

                    int index = 0;

                    for (int i = 0; i < saved.Models.Count; i++)
                    {
                        if (active != null && saved.Models[i].Id == active.Id)
                        {
                            index = i;
                            break;
                        }
                    }

                    cmbActiveModel.SelectedIndex = index;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("LoadModelSwitcher failed: " + ex.Message);
            }
            finally
            {
                _loadingModels = false;
            }
        }

        private void CmbActiveModel_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loadingModels) return;

            LlmModelEntry chosen = cmbActiveModel.SelectedItem as LlmModelEntry;

            if (chosen == null) return;

            try
            {
                // The next question uses this model (a question already running keeps its own).
                LlmSettings.SaveActiveId(chosen.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "تغییر مدل", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task<BotResponse> AskRagWithSourceAsync(string question, Action<string> onAnswerText = null)
        {
            if (string.IsNullOrWhiteSpace(question))
            {
                return SimpleBotResponse("لطفاً سؤال خود را وارد کنید.");
            }

            var ragTimer = new RagTimer();

            // 0. Follow-up questions ("explain option 2") are rewritten into a standalone
            //    question for the SEARCH only; the model still gets the original question + history.
            string searchQuestion = await BuildStandaloneQuestionAsync(question);
            ragTimer.Mark("rewrite");

            // 1. Create question embedding
            float[] queryEmbedding =
                await _embedding.CreateEmbeddingAsync(searchQuestion);

            if (queryEmbedding == null || queryEmbedding.Length == 0)
            {
                throw new Exception("ساخت Embedding برای سؤال ناموفق بود.");
            }

            ragTimer.Mark("embed-query");

            // 2. Search in Qdrant. The question is also translated (Persian <-> English)
            //    and embedded, so documents written in the other language can match too.
            Action<string> ragLog = msg => System.Diagnostics.Debug.WriteLine(msg);
            RetrievalOptions retrievalOptions = RetrievalOptions.FromConfig().ForQuestion(searchQuestion);
            var translatedVectors = new List<float[]>();

            if (retrievalOptions.CrossLingual)
            {
                string translatedQuestion =
                    await QueryTranslator.TranslateAsync(searchQuestion, retrievalOptions, ragLog);

                if (!string.IsNullOrWhiteSpace(translatedQuestion))
                {
                    try
                    {
                        float[] translatedEmbedding =
                            await _embedding.CreateEmbeddingAsync(translatedQuestion);

                        if (translatedEmbedding != null && translatedEmbedding.Length > 0)
                            translatedVectors.Add(translatedEmbedding);
                    }
                    catch (Exception ex)
                    {
                        ragLog("[XLING] embedding of the translation failed: " + ex.Message);
                    }
                }
            }

            List<KnowledgeChunk> results =
                await _qdrant.HybridSearchAsync(
                    searchQuestion,
                    queryEmbedding,
                    limit: 8,
                    options: retrievalOptions,
                    log: ragLog,
                    extraVectors: translatedVectors);

            ragTimer.Mark("search");

            // 3. Validate results
            List<KnowledgeChunk> relevantResults =
                results?
                    .Where(x =>
                        x != null &&
                        !string.IsNullOrWhiteSpace(x.Content))
                    .ToList()
                ?? new List<KnowledgeChunk>();

            // A follow-up like "other than programming" may find nothing on its own: reuse the
            // chunks of the previous answer in the same chat so the model can still answer.
            if (relevantResults.Count == 0 &&
                IsFollowUpLike(question) &&
                _currentChat != null &&
                _lastContextChatId == _currentChat.Id &&
                _lastContextChunks.Count > 0)
            {
                ragLog("[FOLLOWUP] nothing new found: reusing " + _lastContextChunks.Count +
                       " chunk(s) of the previous answer");

                relevantResults = _lastContextChunks.ToList();
            }

            if (relevantResults.Count == 0)
            {
                return SimpleBotResponse("اطلاعات کافی برای پاسخ به این سؤال در داکیومنت موجود نیست.");
            }

            if (_currentChat != null)
            {
                _lastContextChatId = _currentChat.Id;
                _lastContextChunks = relevantResults.ToList();
            }

            // 4. Build context
            StringBuilder context = new StringBuilder();

            int index = 1;

            foreach (KnowledgeChunk chunk in relevantResults)
            {
                context.AppendLine("===== سند " + index + " =====");
                context.AppendLine("نام فایل: " + chunk.FileName);
                context.AppendLine("محتوای مرتبط:");
                context.AppendLine(chunk.Content);
                context.AppendLine("============================");

                index++;
            }

            string finalContext = context.ToString();

            // 5. Save context for debugging
            string debugPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "RagContextDebug.txt");

            File.WriteAllText(
                debugPath,
                finalContext,
                Encoding.UTF8);

            // 6. Load system prompt
            string systemPrompt = LoadPrompt("System");

            var conversations = _storage.GetConversations();
            var chatTitles = conversations.Select(x => x.Title);
            var existTitles = string.Join(",", chatTitles);
            systemPrompt = systemPrompt.Replace("ExistsChatTitles", existTitles);

            if (string.IsNullOrWhiteSpace(systemPrompt))
            {
                throw new Exception("System Prompt خالی است.");
            }

            // The rules "only from the documents, as completely as possible" are added at the END of the
            // prompt (the stored prompt itself is not changed; switch: Retrieval.GroundingRules).
            if (retrievalOptions.GroundingRules)
                systemPrompt = RagPromptRules.Append(systemPrompt);

            // 7. Ask Ollama
            //BotResponse answer = await AskOllamaWithRagAsync(
            //    question,
            //    finalContext,
            //    systemPrompt);

            ragTimer.Mark("prepare");

            bool firstTokenSeen = false;
            Action<string> timedAnswerCallback = onAnswerText == null
                ? (Action<string>)null
                : text =>
                {
                    if (!firstTokenSeen && !string.IsNullOrEmpty(text))
                    {
                        firstTokenSeen = true;
                        ragTimer.Mark("first-token");
                    }

                    onAnswerText(text);
                };

            BotResponse answer = await AskOllamaWithRagAsync(
                question,
                searchQuestion,
                finalContext,
                systemPrompt,
                timedAnswerCallback);

            ragTimer.Mark("answer");

            LlmModelEntry loggedModel = LlmSettings.Load().GetActive();

            ragTimer.Write(
                "context=" + (finalContext ?? string.Empty).Length + " chars, " +
                "stream=" + (onAnswerText != null) + ", " +
                "model=" + (loggedModel != null ? loggedModel.Model : "default"));

            // 8. Validate response
            if (answer == null ||
                answer.message == null ||
                string.IsNullOrWhiteSpace(answer.message.content))
            {
                return SimpleBotResponse("پاسخی از سیستم دریافت نشد.");
            }

            // 9. Return answer
            return answer;
        }

        // پر کردن فیلدهای خالی تا بقیه‌ی کد با null کرش نکند
        private static BotResponse NormalizeBotResponse(BotResponse r)
        {
            if (r == null)
                r = new BotResponse();

            if (r.sources == null)
                r.sources = new List<string>();

            string text = r.message != null ? r.message.content : null;

            if (string.IsNullOrWhiteSpace(text))
                text = r.answer;

            // حالت سؤال شفاف‌سازی: متن نمایشی همان سؤال است
            if (string.IsNullOrWhiteSpace(text) &&
                !string.IsNullOrWhiteSpace(r.clarification_question))
            {
                text = r.clarification_question;
            }

            if (string.IsNullOrWhiteSpace(text))
                throw new Exception("Ollama returned an empty response.");

            r.message = new MessageData { content = text };

            if (string.IsNullOrWhiteSpace(r.answer))
                r.answer = text;

            if (string.IsNullOrWhiteSpace(r.ChatTitle))
                r.ChatTitle = "گفتگوی جدید";

            return r;
        }

        private static BotResponse SimpleBotResponse(string text)
        {
            return new BotResponse
            {
                ChatTitle = "گفتگوی جدید",
                is_valid = true,
                status = "VALID",
                answer = text,
                message = new MessageData { content = text },
                sources = new List<string>()
            };
        }

        // مدل‌های ابری گاهی JSON را داخل ```json ... ``` برمی‌گردانند.
        private BotResponse ParseCloudAnswer(string text)
        {
            string t = (text ?? "").Replace("**OUTPUT**", "").Trim();

            int a = t.IndexOf('{');
            int b = t.LastIndexOf('}');

            // اگر مدل با وجود JSON mode متن ساده برگرداند، همان متن نمایش داده می‌شود.
            if (a < 0 || b <= a)
                return string.IsNullOrWhiteSpace(t)
                    ? NormalizeBotResponse(null)
                    : SimpleBotResponse(t);

            t = t.Substring(a, b - a + 1);

            try
            {
                var serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
                return NormalizeBotResponse(serializer.Deserialize<BotResponse>(t));
            }
            catch (Exception)
            {
                throw new Exception("خروجی مدل JSON معتبر نبود:\r\n" + text);
            }
        }

        private async Task<BotResponse> AskOllamaWithRagAsync(
            string question,
            string searchQuestion,
            string context,
            string systemPrompt,
            Action<string> onAnswerText = null)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                var messages = new List<OllamaMessage>();

                messages.Add(new OllamaMessage
                {
                    role = "system",
                    content = systemPrompt
                });

                int historyCount = Math.Max(
                    0, _currentChat.Messages.Count - 1);

                int startIndex = Math.Max(0, historyCount - 10);

                for (int i = startIndex; i < historyCount; i++)
                {
                    ChatMessage oldMessage = _currentChat.Messages[i];

                    if (oldMessage == null ||
                        string.IsNullOrWhiteSpace(oldMessage.content))
                        continue;

                    if (oldMessage.role != "user" &&
                        oldMessage.role != "assistant")
                        continue;

                    messages.Add(new OllamaMessage
                    {
                        role = oldMessage.role,
                        content = oldMessage.content
                    });
                }

                //string userContent =
                //    "منابع مستند بازیابی‌شده:\r\n" +
                //    (context ?? "") +
                //    "\r\n===== سؤال فعلی کاربر =====\r\n" +
                //    question;

                string userContent =
                    "منابع مستند بازیابی‌شده:\r\n" +
                    (context ?? "") +

                    "\r\n===== سؤال مستقل برای درک موضوع =====\r\n" +
                    searchQuestion +

                    "\r\n===== سؤال اصلی کاربر =====\r\n" +
                    question;

                // برای سؤال‌های «جداگانه / با جزئیات» یادآوری آخر پیام می‌گذاریم
                // تا مدل ۸B فقط عنوان‌ها را برنگرداند.
                string[] detailWords =
                    { "جداگانه", "جزئیات", "هرکدام", "هر کدام", "توضیح بده", "شرح بده" };

                if (detailWords.Any(w => question.Contains(w)))
                {
                    userContent +=
                        "\r\n\r\n===== یادآوری =====\r\n" +
                        "برای هر مورد یک بند شماره‌دار بنویس: عنوان مورد و سپس توضیح کامل آن " +
                        "با تمام جزئیاتی که در سایر بخش‌های اسناد درباره‌ی آن آمده است. " +
                        "فقط نوشتن نام موردها پاسخ ناقص است.";
                }

                // اگر منابع بازیابی‌شده از چند فایل است، مدل باید اطلاعات همهٔ فایل‌ها را بیاورد
                // (در غیر این صورت معمولاً فقط یکی از فایل‌ها را جواب می‌دهد).
                List<string> contextFiles = System.Text.RegularExpressions.Regex
                    .Matches(context ?? "", @"نام فایل:\s*(.+)")
                    .Cast<System.Text.RegularExpressions.Match>()
                    .Select(m => m.Groups[1].Value.Trim())
                    .Where(n => n.Length > 0)
                    .Distinct()
                    .ToList();

                if (contextFiles.Count > 1)
                {
                    userContent +=
                        "\r\n\r\n===== یادآوری: چند فایل =====\r\n" +
                        "منابع بالا از " + contextFiles.Count + " فایل است: " +
                        string.Join("، ", contextFiles) + ".\r\n" +
                        "اطلاعات مرتبط با سؤال را از هر فایل جداگانه و کامل بیاور " +
                        "(برای هر فایل یک بخش، با ذکر نام آن فایل) و هیچ فایلی را حذف یا خلاصه نکن؛ " +
                        "حتی اگر یک فایل طولانی‌تر یا شبیه‌تر به سؤال باشد. " +
                        "اگر فایل‌ها توضیحات متفاوتی دارند، هر دو را بیان کن. " +
                        "نام فایل‌هایی که در پاسخ استفاده کردی را در sources بنویس.";
                }

                messages.Add(new OllamaMessage
                {
                    role = "user",
                    content = userContent
                });

                // --- انتخاب مدل از فرم تنظیمات (لیست مدل‌ها) ---
                // مدل فعال نباشد: همان آدرس و مدل قبلیِ همین فایل استفاده می‌شود.
                LlmModelEntry active = LlmSettings.Load().GetActive();

                if (active != null)
                {
                    string llmError = active.Validate();

                    if (llmError != null)
                        throw new Exception(llmError);

                    // هر آدرسی غیر از «/api/chat» اولاما: درخواست عمومی (مثل OpenRouter و OpenAI)
                    if (!active.IsOllamaChatEndpoint)
                    {
                        var pairs = messages
                            .Select(m => new KeyValuePair<string, string>(m.role, m.content))
                            .ToList();

                        if (onAnswerText == null)
                        {
                            // Streaming OFF: one complete response, as before.
                            string cloudText = await LlmChatClient.ChatAsync(active, pairs, 180, true);

                            return ParseCloudAnswer(cloudText);
                        }

                        var cloudExtractor = new StreamingAnswerExtractor();

                        LlmStreamResult cloudResult = await LlmChatClient.ChatStreamAsync(
                            active, pairs, 180, true,
                            delta =>
                            {
                                string shown = cloudExtractor.Append(delta);

                                NotifyLiveTitle(cloudExtractor.ChatTitle);

                                if (onAnswerText != null) onAnswerText(shown);
                            });

                        return ParseCloudAnswer(cloudResult.Text);
                    }
                }

                // Ollama: تنظیمات num_ctx و format=json حفظ می‌شود.
                string ollamaChatUrl = active != null
                    ? active.Url.Trim()
                    : OllamaUrl;

                string ollamaModel = active != null ? active.Model.Trim() : Model;

                // No callback = streaming is switched off in the settings form.
                bool streamAnswer = onAnswerText != null;

                var request = new OllamaRequest
                {
                    model = ollamaModel,
                    messages = messages,
                    stream = streamAnswer,
                    format = "json",
                    keep_alive = LlmChatClient.OllamaKeepAlive,
                    options = new OllamaOptions
                    {
                        temperature = 0.0,
                        top_p = 0.8,
                        top_k = 40,
                        num_predict = 4096,
                        num_ctx = LlmChatClient.OllamaNumCtx
                    }
                };

                var serializer = new JavaScriptSerializer
                {
                    MaxJsonLength = int.MaxValue
                };

                string json = serializer.Serialize(request);

                System.Diagnostics.Debug.WriteLine(
                    $"Ollama URL: {ollamaChatUrl}");

                System.Diagnostics.Debug.WriteLine(
                    $"Model: {ollamaModel}");

                System.Diagnostics.Debug.WriteLine(
                    $"Messages: {messages.Count}");

                System.Diagnostics.Debug.WriteLine(
                    $"Context chars: {(context ?? "").Length}");

                System.Diagnostics.Debug.WriteLine(
                    $"Request JSON chars: {json.Length}");

                using (var httpRequest = new HttpRequestMessage(
                    HttpMethod.Post, ollamaChatUrl))
                {
                    // اگر برای این مدل کلید API ثبت شده باشد (مثلاً Ollama پشت پروکسی)
                    if (active != null && active.HasApiKey)
                        httpRequest.Headers.Authorization =
                            new System.Net.Http.Headers.AuthenticationHeaderValue(
                                "Bearer", active.ApiKey.Trim());

                    httpRequest.Content = new StringContent(
                        json, Encoding.UTF8, "application/json");

                    using (HttpResponseMessage response =
                        await _httpClient.SendAsync(
                            httpRequest,
                            streamAnswer
                                ? HttpCompletionOption.ResponseHeadersRead
                                : HttpCompletionOption.ResponseContentRead))
                    {
                        // Streaming ON: the answer is shown piece by piece.
                        if (streamAnswer)
                        {
                            System.Diagnostics.Debug.WriteLine(
                                $"HTTP status: {(int)response.StatusCode}");

                            if (!response.IsSuccessStatusCode)
                            {
                                string errorBody =
                                    await response.Content.ReadAsStringAsync();

                                throw new Exception(
                                    "Ollama HTTP error: " +
                                    response.StatusCode + "\r\n" +
                                    errorBody);
                            }

                            // The answer arrives piece by piece (one JSON object per line).
                            var extractor = new StreamingAnswerExtractor();
                            LlmStreamResult streamed;

                            using (var streamTimeout = new System.Threading.CancellationTokenSource(
                                TimeSpan.FromSeconds(600)))
                            {
                                streamed = await LlmChatClient.ReadStreamAsync(
                                    response,
                                    delta =>
                                    {
                                        string shown = extractor.Append(delta);

                                        NotifyLiveTitle(extractor.ChatTitle);

                                        if (onAnswerText != null) onAnswerText(shown);
                                    },
                                    streamTimeout.Token);
                            }

                            string streamRawPath = Path.Combine(
                                Application.StartupPath,
                                "Data",
                                "Debug_RawResponse.txt");

                            File.WriteAllText(
                                streamRawPath,
                                streamed.Text,
                                Encoding.UTF8);

                            System.Diagnostics.Debug.WriteLine(
                                $"Elapsed: {sw.Elapsed}");

                            // اگر خروجی به سقف num_predict رسیده باشد، JSON ناقص است
                            if (streamed.DoneReason == "length")
                            {
                                throw new Exception(
                                    "پاسخ مدل به سقف طول مجاز رسید و ناقص ماند. " +
                                    "مقدار num_predict را بیشتر کنید.");
                            }

                            BotResponse streamBot;

                            try
                            {
                                streamBot = serializer.Deserialize<BotResponse>(
                                    streamed.Text.Replace("**OUTPUT**", ""));
                            }
                            catch (Exception)
                            {
                                throw new Exception(
                                    "خروجی مدل JSON معتبر نبود:\r\n" +
                                    streamed.Text);
                            }

                            return NormalizeBotResponse(streamBot);
                        }

                        // Streaming OFF: exactly the original behaviour (one complete response).
                        string responseJson =
                            await response.Content.ReadAsStringAsync();

                        string rawResponsePath = Path.Combine(
    Application.StartupPath,
    "Data",
    "Debug_RawResponse.txt");

                        File.WriteAllText(
                            rawResponsePath,
                            responseJson,
                            Encoding.UTF8);

                        System.Diagnostics.Debug.WriteLine(
                            $"HTTP status: {(int)response.StatusCode}");

                        System.Diagnostics.Debug.WriteLine(
                            $"Elapsed: {sw.Elapsed}");

                        if (!response.IsSuccessStatusCode)
                        {
                            throw new Exception(
                                "Ollama HTTP error: " +
                                response.StatusCode + "\r\n" +
                                responseJson);
                        }

                        OllamaResponse firstResult
                            = serializer.Deserialize<OllamaResponse>(responseJson);

                        // اگر خروجی به سقف num_predict رسیده باشد، JSON ناقص است
                        if (firstResult.done_reason == "length")
                        {
                            throw new Exception(
                                "پاسخ مدل به سقف طول مجاز رسید و ناقص ماند. " +
                                "مقدار num_predict را بیشتر کنید.");
                        }

                        BotResponse result;

                        try
                        {
                            result = serializer.Deserialize<BotResponse>(
                                firstResult.message.content.Replace("**OUTPUT**", ""));
                        }
                        catch (Exception)
                        {
                            throw new Exception(
                                "خروجی مدل JSON معتبر نبود:\r\n" +
                                firstResult.message.content);
                        }

                        return NormalizeBotResponse(result);
                    }
                }
            }
            catch (TaskCanceledException ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Ollama canceled after {sw.Elapsed}");

                System.Diagnostics.Debug.WriteLine(
                    $"HttpClient timeout: {_httpClient.Timeout}");

                System.Diagnostics.Debug.WriteLine(ex.ToString());

                throw;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Ollama error after {sw.Elapsed}");

                System.Diagnostics.Debug.WriteLine(ex.ToString());

                throw;
            }
        }


        // =========================================
        // OLLAMA DIRECT CHAT
        // =========================================
        // این متد فعلاً برای Chat معمولی نگه
        // داشته شده و توسط RAG استفاده نمی‌شود.
        // =========================================

        private async Task<string>
            AskOllamaAsync()
        {
            // مدل انتخاب‌شده در فرم «مدل‌های زبانی»؛ اگر مدلی فعال نباشد، کد قبلی اجرا می‌شود.
            LlmModelEntry activeModel = LlmSettings.Load().GetActive();

            if (activeModel != null)
            {
                var pairs = _currentChat.Messages
                    .Where(m => m != null && !string.IsNullOrWhiteSpace(m.content))
                    .Select(m => new KeyValuePair<string, string>(m.role, m.content))
                    .ToList();

                return await LlmChatClient.ChatAsync(activeModel, pairs, 300);
            }

            List<OllamaMessage> messages = new List<OllamaMessage>();


            foreach (ChatMessage message in _currentChat.Messages)
            {
                messages.Add(
                    new OllamaMessage
                    {
                        role =
                            message.role,

                        content =
                            message.content
                    });
            }


            OllamaRequest request =
                new OllamaRequest
                {
                    model =
                        Model,

                    messages =
                        messages,

                    stream =
                        false
                };


            JavaScriptSerializer serializer = new JavaScriptSerializer();


            string json = serializer.Serialize(request);

            using (
                StringContent content =
                    new StringContent(
                        json,
                        Encoding.UTF8,
                        "application/json"))
            {
                HttpResponseMessage response =
                    await _httpClient.PostAsync(
                        OllamaUrl,
                        content);


                string responseJson = await response.Content.ReadAsStringAsync();


                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        response.StatusCode +
                        "\r\n" +
                        responseJson);
                }


                OllamaResponse result = serializer.Deserialize<OllamaResponse>(responseJson);

                if (
                    result == null ||
                    result.message == null)
                {
                    return "پاسخی دریافت نشد.";
                }


                return result.message.content;
            }
        }


        // =========================================
        // USER MESSAGE
        // =========================================

        private void AddUserMessage(string message, ChatMessage source = null)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => AddUserMessage(message, source)));
                return;
            }

            flowLayoutPanel1.SuspendLayout();

            try
            {
                int panelWidth = Math.Max(200, flowLayoutPanel1.ClientSize.Width - 30
                );

                Panel messagePanel = new Panel
                {
                    Width = panelWidth,
                    AutoSize = false,
                    BackColor = ThemeUserBubble,
                    Margin = new Padding(5, 5, 5, 10),
                    Padding = new Padding(10),
                    Tag = source // lets the "send again" button find its own message
                };
                StyleCard(messagePanel, ThemeUserBar);

                RichTextBox messageBox = new RichTextBox
                {
                    BorderStyle = BorderStyle.None,
                    ReadOnly = true,
                    DetectUrls = true,
                    WordWrap = true,
                    ScrollBars = RichTextBoxScrollBars.None,
                    BackColor = messagePanel.BackColor,
                    RightToLeft = RightToLeft.Yes,
                    Font = new Font("Tahoma", 10),
                    Location = new Point(10, 10),
                    Width = panelWidth - 20
                };

                messageBox.SelectionColor = ThemeAccentText;
                messageBox.SelectionFont = new Font("Tahoma", 10, FontStyle.Bold);

                messageBox.AppendText("شما:\r\n");

                messageBox.SelectionColor = ThemeText;
                messageBox.SelectionFont = new Font("Tahoma", 10);

                messageBox.AppendText(message);

                // محاسبه ارتفاع متن
                int textHeight = TextRenderer.MeasureText(
                    messageBox.Text + " ",
                    messageBox.Font,
                    new Size(messageBox.Width, 100000),
                    TextFormatFlags.WordBreak |
                    TextFormatFlags.TextBoxControl
                ).Height;

                messageBox.Height = Math.Max(40, textHeight + 15);

                // تنظیم ارتفاع پنل متناسب با متن
                messagePanel.Height = messageBox.Height + 20;

                ToolTip toolTip = new ToolTip();

                Button btnCopy = CreateCopyButton(message);
                toolTip.SetToolTip(btnCopy, "رونوشت");
                btnCopy.Location = new Point(10, messagePanel.ClientSize.Height - btnCopy.Height - 5);
                messagePanel.Controls.Add(btnCopy);
                btnCopy.BringToFront();

                Button btnResarch = CreateResearchButton(message, source);
                toolTip.SetToolTip(btnResarch, "ارسال دوباره");
                btnResarch.Location = new Point(10 + btnCopy.Width + 4, messagePanel.ClientSize.Height - btnResarch.Height - 5);
                messagePanel.Controls.Add(btnResarch);
                btnResarch.BringToFront();

                Button btnEdit = CreateEditButton(message);
                toolTip.SetToolTip(btnEdit, "ویرایش");
                btnEdit.Location = new Point(10 + btnCopy.Width + btnResarch.Width + 8, messagePanel.ClientSize.Height - btnEdit.Height - 5);
                messagePanel.Controls.Add(btnEdit);
                btnEdit.BringToFront();

                messagePanel.Controls.Add(messageBox);

                // اضافه کردن پنل به لیست پیام‌ها
                flowLayoutPanel1.Controls.Add(messagePanel);
            }
            finally
            {
                flowLayoutPanel1.ResumeLayout(true);
                ScrollChatToBottom();
            }

        }

        private Button CreateCopyButton(string message)
        {
            Button btnCopy = new Button
            {
                Text = "📋",
                Width = 35,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                BackColor = ThemeSurface,
                ForeColor = ThemeMuted,
                Font = new Font("Segoe UI Emoji", 11),
                Cursor = Cursors.Hand,
                TabStop = false,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };

            btnCopy.FlatAppearance.BorderSize = 0;
            btnCopy.FlatAppearance.MouseOverBackColor = ThemeHover;

            btnCopy.Click += (sender, e) =>
            {
                try
                {
                    Clipboard.SetText(message);

                    ToolTip tip = new ToolTip();
                    tip.Show("متن کپی شد", btnCopy, 0, -25, 1500);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "خطا در کپی متن:\r\n" + ex.Message,
                        "خطا",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            };

            StyleActionButton(btnCopy, "کپی متن");
            return btnCopy;
        }

        private Button CreateResearchButton(string message, ChatMessage source = null)
        {
            Button btnResarch = new Button
            {
                Text = "🔃",
                Width = 35,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                BackColor = ThemeSurface,
                ForeColor = ThemeMuted,
                Font = new Font("Segoe UI Emoji", 11),
                Cursor = Cursors.Hand,
                TabStop = false,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };

            btnResarch.FlatAppearance.BorderSize = 0;
            btnResarch.FlatAppearance.MouseOverBackColor =
                ThemeHover;

            btnResarch.Click += async (sender, e) =>
            {
                if (!txtMessage.Enabled)
                    return;

                try
                {
                    ToolTip tip = new ToolTip();
                    tip.Show("در حال جستجوی دوباره", btnResarch, 0, -25, 1500);

                    if (source != null && btnResarch.Parent is Panel)
                    {
                        // Replace the previous answer of this question with a new one.
                        await RegenerateAnswerAsync(source, (Panel)btnResarch.Parent);
                    }
                    else
                    {
                        await SendMessageAsync(message);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "خطا در جستجوی دوباره:\r\n" + ex.Message,
                        "خطا",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            };

            StyleActionButton(btnResarch, "جستجوی دوباره و جایگزینی پاسخ");
            return btnResarch;
        }

        private Button CreateEditButton(string message)
        {
            Button btnResarch = new Button
            {
                Text = "🎨",
                Width = 35,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                BackColor = ThemeSurface,
                ForeColor = ThemeMuted,
                Font = new Font("Segoe UI Emoji", 11),
                Cursor = Cursors.Hand,
                TabStop = false,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };

            btnResarch.FlatAppearance.BorderSize = 0;
            btnResarch.FlatAppearance.MouseOverBackColor =
                ThemeHover;

            btnResarch.Click += async (sender, e) =>
            {
                if (!txtMessage.Enabled)
                    return;

                try
                {
                    txtMessage.Text = message;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "خطا در جستجوی دوباره:\r\n" + ex.Message,
                        "خطا",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            };

            StyleActionButton(btnResarch, "ویرایش پیام در کادر ورودی");
            return btnResarch;
        }
        // =========================================
        // AI MESSAGE
        // =========================================


        // =========================================
        // LIVE CHAT TITLE
        // =========================================
        // The model writes "ChatTitle" before the answer. While the answer streams, the title
        // is applied to the window, the chat list and the chat as soon as it is complete.

        private ChatConversation _liveTitleChat;
        private bool _liveTitleApplied;

        private void BeginLiveTitle(ChatConversation chat)
        {
            _liveTitleChat = chat;
            _liveTitleApplied = false;
        }

        private void EndLiveTitle()
        {
            _liveTitleChat = null;
            _liveTitleApplied = false;
        }

        private void NotifyLiveTitle(string rawTitle)
        {
            ChatConversation chat = _liveTitleChat;

            if (chat == null || _liveTitleApplied || string.IsNullOrWhiteSpace(rawTitle))
                return;

            _liveTitleApplied = true;

            string title = CreateTitle(rawTitle.Trim());

            if (this.InvokeRequired)
                this.BeginInvoke(new Action(() => ApplyChatTitle(chat, title)));
            else
                ApplyChatTitle(chat, title);
        }

        private void ApplyChatTitle(ChatConversation chat, string title)
        {
            if (chat == null || string.IsNullOrWhiteSpace(title))
                return;

            chat.Title = title;

            // Only touch the screen if this chat is still the open one.
            if (_currentChat == null || _currentChat.Id != chat.Id)
                return;

            this.Text = title;

            for (int i = 0; i < lstChats.Items.Count; i++)
            {
                ConversationInfo info = lstChats.Items[i] as ConversationInfo;

                if (info != null && info.Id == chat.Id)
                {
                    info.Title = title;
                    break;
                }
            }

            lstChats.Invalidate();
        }

        // =========================================
        // SEND AGAIN: REPLACE THE OLD ANSWER
        // =========================================

        private Panel _pendingPanel;
        private System.Windows.Forms.Timer _pendingTimer;
        private int _answerInsertIndex = -1;

        private void ShowPendingAnswer(int index)
        {
            RemovePendingAnswer();

            int panelWidth = Math.Max(200, flowLayoutPanel1.ClientSize.Width - 30);

            _pendingPanel = new Panel
            {
                Width = panelWidth,
                Height = 56,
                BackColor = ThemeBotBubble,
                Margin = new Padding(5, 5, 5, 10),
                Padding = new Padding(10)
            };
            StyleCard(_pendingPanel, ThemeBotBar);

            Label label = new Label
            {
                Dock = DockStyle.Fill,
                RightToLeft = RightToLeft.Yes,
                Font = new Font("Tahoma", 10, FontStyle.Bold),
                ForeColor = Color.DarkGoldenrod,
                TextAlign = ContentAlignment.MiddleRight,
                Text = "⏳ در حال دریافت پاسخ"
            };

            _pendingPanel.Controls.Add(label);

            int dots = 0;

            _pendingTimer = new System.Windows.Forms.Timer { Interval = 450 };
            _pendingTimer.Tick += (s, e) =>
            {
                dots = (dots + 1) % 4;
                label.Text = "⏳ در حال دریافت پاسخ جدید" + new string('.', dots);
            };
            _pendingTimer.Start();

            flowLayoutPanel1.Controls.Add(_pendingPanel);

            if (index >= 0 && index < flowLayoutPanel1.Controls.Count)
                flowLayoutPanel1.Controls.SetChildIndex(_pendingPanel, index);

            flowLayoutPanel1.ScrollControlIntoView(_pendingPanel);
        }

        private void RemovePendingAnswer()
        {
            if (_pendingTimer != null)
            {
                _pendingTimer.Stop();
                _pendingTimer.Dispose();
                _pendingTimer = null;
            }

            if (_pendingPanel != null)
            {
                flowLayoutPanel1.Controls.Remove(_pendingPanel);
                _pendingPanel.Dispose();
                _pendingPanel = null;
            }
        }

        // The "send again" button of a question: the old answer is removed, a "receiving"
        // bubble takes its place, and the new answer is written there. The question is answered
        // with the chat history as it was at that point (messages after it are not used).
        private async Task RegenerateAnswerAsync(ChatMessage userMessage, Panel userPanel)
        {
            if (_currentChat == null || userMessage == null || userPanel == null)
                return;

            if (!txtMessage.Enabled)
                return; // an answer is already being prepared

            ChatConversation chat = _currentChat;
            List<ChatMessage> fullList = chat.Messages;
            int msgIndex = fullList.IndexOf(userMessage);
            int panelIndex = flowLayoutPanel1.Controls.IndexOf(userPanel);

            if (msgIndex < 0 || panelIndex < 0 || string.IsNullOrWhiteSpace(userMessage.content))
                return;

            // ---- take the old answer out of the screen (kept until the new one is ready)
            var oldPanels = new List<Control>();

            for (int i = panelIndex + 1; i < flowLayoutPanel1.Controls.Count; i++)
            {
                Control c = flowLayoutPanel1.Controls[i];

                if (c.Tag is ChatMessage) break; // the next question

                oldPanels.Add(c);
            }

            int insertIndex = panelIndex + 1;

            flowLayoutPanel1.SuspendLayout();

            try
            {
                foreach (Control c in oldPanels)
                    flowLayoutPanel1.Controls.Remove(c);

                ShowPendingAnswer(insertIndex);
            }
            finally
            {
                flowLayoutPanel1.ResumeLayout(true);
            }

            _answerInsertIndex = insertIndex;

            btnSend.Enabled = false;
            txtMessage.Enabled = false;
            lblStatus.Text = "● در حال دریافت پاسخ جدید...";
            lblStatus.ForeColor = Color.Gold;

            // The pipeline treats the last message of the chat as the current question, so it
            // sees only the history up to this question.
            chat.Messages = fullList.GetRange(0, msgIndex + 1);

            bool succeeded = false;

            try
            {
                BotResponse answer;

                BeginLiveTitle(msgIndex == 0 ? chat : null);

                try
                {
                    bool showLive = LlmSettings.Load().StreamAnswer;

                    answer = await AskRagWithSourceAsync(
                        userMessage.content,
                        showLive ? (Action<string>)UpdateLiveAnswer : null);
                }
                finally
                {
                    EndLiveTitle();
                }

                // ---- the new answer goes exactly where the old one was
                flowLayoutPanel1.SuspendLayout();

                try
                {
                    AddBotMessage(answer.message.content, string.Join(",", answer.sources));

                    Control added = flowLayoutPanel1.Controls[flowLayoutPanel1.Controls.Count - 1];

                    if (insertIndex < flowLayoutPanel1.Controls.Count - 1)
                        flowLayoutPanel1.Controls.SetChildIndex(added, insertIndex);

                    foreach (Control c in oldPanels)
                        c.Dispose();

                    oldPanels.Clear();

                    // queued after the scroll-to-bottom of AddBotMessage, so it wins
                    flowLayoutPanel1.BeginInvoke(new Action(() =>
                    {
                        if (!added.IsDisposed) flowLayoutPanel1.ScrollControlIntoView(added);
                    }));
                }
                finally
                {
                    RemoveLiveAnswer();
                    flowLayoutPanel1.ResumeLayout(true);
                }

                // ---- data: old answer out, new answer in
                chat.Messages = fullList;

                if (msgIndex + 1 < fullList.Count && fullList[msgIndex + 1].role == "assistant")
                    fullList.RemoveAt(msgIndex + 1);

                fullList.Insert(msgIndex + 1, new ChatMessage
                {
                    role = "assistant",
                    content = answer.message.content,
                    sources = string.Join(",", answer.sources),
                    date = DateTime.Now
                });

                if (msgIndex == 0)
                    ApplyChatTitle(chat, CreateTitle(answer.ChatTitle));

                _storage.SaveConversation(chat);

                succeeded = true;

                lblStatus.Text = "● آماده";
                lblStatus.ForeColor = Color.LightGreen;
            }
            catch (Exception ex)
            {
                // The old answer stays; the error is shown after it.
                RemoveLiveAnswer();

                flowLayoutPanel1.SuspendLayout();

                try
                {
                    for (int i = 0; i < oldPanels.Count; i++)
                    {
                        flowLayoutPanel1.Controls.Add(oldPanels[i]);
                        flowLayoutPanel1.Controls.SetChildIndex(oldPanels[i], insertIndex + i);
                    }

                    AddBotMessage("❌ خطا در دریافت پاسخ جدید:\r\n\r\n" + ex.Message, "");

                    Control errorPanel = flowLayoutPanel1.Controls[flowLayoutPanel1.Controls.Count - 1];
                    int errorIndex = insertIndex + oldPanels.Count;

                    if (errorIndex < flowLayoutPanel1.Controls.Count - 1)
                        flowLayoutPanel1.Controls.SetChildIndex(errorPanel, errorIndex);
                }
                finally
                {
                    flowLayoutPanel1.ResumeLayout(true);
                }

                lblStatus.Text = "● خطا";
                lblStatus.ForeColor = Color.Red;
            }
            finally
            {
                // Whatever happened, the chat gets its complete message list back.
                chat.Messages = fullList;

                RemoveLiveAnswer();

                btnSend.Enabled = true;
                txtMessage.Enabled = true;
                txtMessage.Focus();

                if (!succeeded)
                    _answerInsertIndex = -1;
            }
        }

        // =========================================
        // LIVE (STREAMING) ANSWER BUBBLE
        // =========================================
        // A light bubble that grows while the model writes. It is removed when the answer is
        // complete and the normal message (sources, copy button) is added.
        private Panel _liveAnswerPanel;
        private RichTextBox _liveAnswerBox;
        private string _liveShown = string.Empty;
        private DateTime _liveLastUpdate = DateTime.MinValue;

        private void UpdateLiveAnswer(string fullText)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => UpdateLiveAnswer(fullText)));
                return;
            }

            if (string.IsNullOrEmpty(fullText) || fullText == _liveShown) return;

            // About 15 screen updates per second are enough and keep the form smooth.
            if (_liveAnswerPanel != null &&
                (DateTime.UtcNow - _liveLastUpdate).TotalMilliseconds < 70)
                return;

            _liveLastUpdate = DateTime.UtcNow;

            if (_liveAnswerPanel == null)
                CreateLiveAnswerBubble();

            if (fullText.StartsWith(_liveShown, StringComparison.Ordinal))
            {
                _liveAnswerBox.AppendText(fullText.Substring(_liveShown.Length));
            }
            else
            {
                // The text changed earlier than what is shown (rare): redraw it.
                _liveAnswerBox.Clear();
                _liveAnswerBox.SelectionColor = ThemeBotAccent;
                _liveAnswerBox.SelectionFont = new Font("Tahoma", 10, FontStyle.Bold);
                _liveAnswerBox.AppendText("🤖 AI:\r\n");
                _liveAnswerBox.SelectionColor = ThemeText;
                _liveAnswerBox.SelectionFont = new Font("Tahoma", 10);
                _liveAnswerBox.AppendText(fullText);
            }

            _liveShown = fullText;

            int textHeight = TextRenderer.MeasureText(
                _liveAnswerBox.Text + " ",
                _liveAnswerBox.Font,
                new Size(_liveAnswerBox.Width, 100000),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl).Height;

            _liveAnswerBox.Height = Math.Max(40, textHeight + 15);
            _liveAnswerPanel.Height = _liveAnswerBox.Height + 68; // same as the final message (text + buttons)

            if (_answerInsertIndex >= 0)
                flowLayoutPanel1.ScrollControlIntoView(_liveAnswerPanel);
            else
                ScrollChatToBottom();
        }

        private void CreateLiveAnswerBubble()
        {
            int panelWidth = Math.Max(200, flowLayoutPanel1.ClientSize.Width - 30);

            _liveAnswerPanel = new Panel
            {
                Width = panelWidth,
                Height = 108,
                AutoSize = false,
                BackColor = ThemeBotBubble,
                Margin = new Padding(5, 5, 5, 10),
                Padding = new Padding(10)
            };
            StyleCard(_liveAnswerPanel, ThemeBotBar);

            _liveAnswerBox = new RichTextBox
            {
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                WordWrap = true,
                ScrollBars = RichTextBoxScrollBars.None,
                BackColor = _liveAnswerPanel.BackColor,
                RightToLeft = RightToLeft.Yes,
                Font = new Font("Tahoma", 10),
                Location = new Point(10, 10),
                Width = panelWidth - 20,
                Height = 40
            };

            _liveAnswerBox.SelectionColor = ThemeBotAccent;
            _liveAnswerBox.SelectionFont = new Font("Tahoma", 10, FontStyle.Bold);
            _liveAnswerBox.AppendText("🤖 AI:\r\n");
            _liveAnswerBox.SelectionColor = ThemeText;
            _liveAnswerBox.SelectionFont = new Font("Tahoma", 10);

            _liveAnswerPanel.Controls.Add(_liveAnswerBox);

            RemovePendingAnswer();

            flowLayoutPanel1.Controls.Add(_liveAnswerPanel);

            // "Send again": the new answer is written in the place of the old one.
            if (_answerInsertIndex >= 0 &&
                _answerInsertIndex < flowLayoutPanel1.Controls.Count)
                flowLayoutPanel1.Controls.SetChildIndex(_liveAnswerPanel, _answerInsertIndex);
        }

        private void RemoveLiveAnswer()
        {
            if (_liveAnswerPanel != null)
            {
                flowLayoutPanel1.Controls.Remove(_liveAnswerPanel);
                _liveAnswerPanel.Dispose();
            }

            _liveAnswerPanel = null;
            _liveAnswerBox = null;
            _liveShown = string.Empty;
            _liveLastUpdate = DateTime.MinValue;

            RemovePendingAnswer();
            _answerInsertIndex = -1;
        }

        private void AddBotMessage(string message, string source)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => AddBotMessage(message, source)));
                return;
            }

            flowLayoutPanel1.SuspendLayout();

            try
            {
                int panelWidth = Math.Max(
                    200,
                    flowLayoutPanel1.ClientSize.Width - 30
                );

                // پنل اصلی پیام
                Panel messagePanel = new Panel
                {
                    Width = panelWidth,
                    AutoSize = false,
                    BackColor = ThemeBotBubble,
                    Margin = new Padding(5, 5, 5, 0),
                    Padding = new Padding(10)
                };
                StyleCard(messagePanel, ThemeBotBar);

                // متن پیام
                RichTextBox messageBox = new RichTextBox
                {
                    BorderStyle = BorderStyle.None,
                    ReadOnly = true,
                    DetectUrls = true,
                    WordWrap = true,
                    ScrollBars = RichTextBoxScrollBars.None,
                    BackColor = messagePanel.BackColor,
                    RightToLeft = RightToLeft.Yes,
                    Font = new Font("Tahoma", 10),
                    Location = new Point(10, 10),
                    Width = panelWidth - 20
                };

                messageBox.SelectionColor = ThemeBotAccent;
                messageBox.SelectionFont =
                    new Font("Tahoma", 10, FontStyle.Bold);

                messageBox.AppendText("🤖 AI:\r\n");

                messageBox.SelectionColor = ThemeText;
                messageBox.SelectionFont = new Font("Tahoma", 10);

                messageBox.AppendText(message);

                // محاسبه ارتفاع متن
                int textHeight = TextRenderer.MeasureText(
                    messageBox.Text + " ",
                    messageBox.Font,
                    new Size(messageBox.Width, 100000),
                    TextFormatFlags.WordBreak |
                    TextFormatFlags.TextBoxControl
                ).Height;

                messageBox.Height = Math.Max(40, textHeight + 15);

                // دکمه باز و بسته کردن منابع
                Button btnExpand = new Button
                {
                    Text = "▼ منابع",
                    Width = 90,
                    Height = 28,
                    FlatStyle = FlatStyle.Flat,
                    BackColor = ThemeBotBubble,
                    ForeColor = ThemeText,
                    Font = new Font("Tahoma", 9),
                    Cursor = Cursors.Hand
                };

                StyleActionButton(btnExpand, "نمایش یا پنهان‌کردن منابع");
                btnExpand.ForeColor = ThemeAccentText;
                btnExpand.Font = new Font("Tahoma", 9, FontStyle.Bold);

                // پنل فرزند منابع
                Panel sourcePanel = new Panel
                {
                    Width = panelWidth,
                    BackColor = ThemeSources,
                    Visible = false,
                    Margin = Padding.Empty,
                    Padding = new Padding(14, 10, 14, 10)
                };
                StyleCard(sourcePanel, ThemeUserBar);

                // ریچ تکست باکس منابع
                RichTextBox sourceBox = new RichTextBox
                {
                    BorderStyle = BorderStyle.None,
                    ReadOnly = true,
                    DetectUrls = true,
                    WordWrap = true,
                    ScrollBars = RichTextBoxScrollBars.None,
                    BackColor = ThemeSources,
                    ForeColor = ThemeText,
                    RightToLeft = RightToLeft.Yes,
                    Font = new Font("Tahoma", 9.5F),
                    Dock = DockStyle.Fill,
                };

                sourcePanel.Controls.Add(sourceBox);

                // نمونه منابع
                // در آینده منابع واقعی را اینجا اضافه کن
                var sources = source.Split(',').Distinct();
                int sourceLines = 0;
                foreach (var src in sources)
                {
                    if (string.IsNullOrWhiteSpace(src)) continue;
                    sourceBox.AppendText("📄  " + src.Trim());
                    sourceBox.AppendText(Environment.NewLine);
                    sourceLines++;
                }

                // اندازه پنل فرزند
                sourcePanel.Height = Math.Min(220, 28 + Math.Max(1, sourceLines) * 24);
                if (28 + sourceLines * 24 > 220) sourceBox.ScrollBars = RichTextBoxScrollBars.Vertical;

                // تنظیم ارتفاع پنل والد
                messagePanel.Height =
                    messageBox.Height + btnExpand.Height + 40;

                // محل قرارگیری کنترل‌ها
                btnExpand.Location = new Point(50, messagePanel.ClientSize.Height - btnExpand.Height - 5);
                messagePanel.Controls.Add(messageBox);

                ToolTip toolTip = new ToolTip();
                Button btnCopy = CreateCopyButton(message);
                toolTip.SetToolTip(btnCopy, "رونوشت");
                btnCopy.Location = new Point(10, messagePanel.ClientSize.Height - btnCopy.Height - 5);
                messagePanel.Controls.Add(btnCopy);
                btnCopy.BringToFront();

                messagePanel.Controls.Add(btnExpand);

                // پنل والد و فرزند در یک پنل مشترک قرار می‌گیرند
                Panel container = new Panel
                {
                    Width = panelWidth,
                    AutoSize = false,
                    BackColor = Color.Transparent,
                    Margin = new Padding(5, 5, 5, 10)
                };

                container.Controls.Add(messagePanel);
                container.Controls.Add(sourcePanel);

                messagePanel.Location = new Point(0, 0);

                sourcePanel.Location = new Point(
                    0,
                    messagePanel.Height
                );

                // رویداد باز و بسته شدن منابع
                btnExpand.Click += (s, e) =>
                {
                    flowLayoutPanel1.SuspendLayout();

                    try
                    {
                        sourcePanel.Visible = !sourcePanel.Visible;

                        if (sourcePanel.Visible)
                        {
                            btnExpand.Text = "▲ بستن منابع";

                            sourcePanel.Location = new Point(
                                0,
                                messagePanel.Height
                            );

                            container.Height =
                                messagePanel.Height + sourcePanel.Height;
                        }
                        else
                        {
                            btnExpand.Text = "▼ منابع";

                            container.Height = messagePanel.Height;
                        }

                        // Standard behaviour: keep the reader's place; only scroll as much as needed
                        // so the opened sources are visible (no jump to the end of the chat).
                        if (sourcePanel.Visible)
                        {
                            flowLayoutPanel1.BeginInvoke(new Action(() =>
                            {
                                if (!flowLayoutPanel1.IsDisposed)
                                    flowLayoutPanel1.ScrollControlIntoView(sourcePanel);
                            }));
                        }
                    }
                    finally
                    {
                        flowLayoutPanel1.ResumeLayout(true);
                    }
                };

                container.Height = messagePanel.Height;

                flowLayoutPanel1.Controls.Add(container);
            }
            finally
            {
                flowLayoutPanel1.ResumeLayout(true);
                ScrollChatToBottom();
            }
        }

        private void ScrollChatToBottom()
        {
            if (flowLayoutPanel1.IsDisposed ||
                !flowLayoutPanel1.IsHandleCreated)
                return;

            flowLayoutPanel1.BeginInvoke(new Action(() =>
            {
                if (flowLayoutPanel1.IsDisposed)
                    return;

                flowLayoutPanel1.PerformLayout();

                int max = flowLayoutPanel1.VerticalScroll.Maximum
                        - flowLayoutPanel1.VerticalScroll.LargeChange + 1;

                if (max < flowLayoutPanel1.VerticalScroll.Minimum)
                    max = flowLayoutPanel1.VerticalScroll.Minimum;

                flowLayoutPanel1.VerticalScroll.Value = max;

                flowLayoutPanel1.PerformLayout();
            }));
        }
        // =========================================
        // RENAME CHAT
        // =========================================

        private void LstChats_DoubleClick(object sender, EventArgs e)
        {
            ConversationInfo info = lstChats.SelectedItem as ConversationInfo;

            if (info == null)
                return;

            string newTitle = ShowInputDialog(
                "تغییر نام گفتگو",
                "نام جدید گفتگو:",
                info.Title);

            RenameChat(newTitle);
        }

        private void RenameChat(string newTitle)
        {
            if (_currentChat == null)
                return;

            if (string.IsNullOrWhiteSpace(newTitle))
                return;

            newTitle = newTitle.Trim();

            ChatConversation chat =
                _storage.LoadConversation(_currentChat.Id);

            if (chat == null)
                return;

            chat.Title = newTitle;

            _storage.SaveConversation(chat);

            _currentChat.Title = newTitle;

            LoadConversations();

            SelectChat(chat.Id);
        }


        // =========================================
        // INPUT DIALOG
        // =========================================

        private string ShowInputDialog(string title, string message, string defaultValue)
        {
            Form form = new Form();

            Label label = new Label();

            TextBox textBox = new TextBox();

            Button buttonOk = new Button();

            Button buttonCancel = new Button();

            // =====================================
            // FORM
            // =====================================

            form.Text = title;

            form.StartPosition = FormStartPosition.CenterParent;

            form.FormBorderStyle = FormBorderStyle.FixedDialog;

            form.ClientSize = new Size(400, 150);

            form.MinimizeBox = false;

            form.MaximizeBox = false;

            form.ShowInTaskbar = false;

            // =====================================
            // LABEL
            // =====================================

            label.Text = message;


            label.AutoSize = true;


            label.Location = new Point(20, 20);


            // =====================================
            // TEXTBOX
            // =====================================

            textBox.Text = defaultValue;

            textBox.Location = new Point(20, 50);

            textBox.Width = 350;

            textBox.RightToLeft = RightToLeft.Yes;

            // =====================================
            // OK
            // =====================================

            buttonOk.Text = "ذخیره";

            buttonOk.DialogResult = DialogResult.OK;

            buttonOk.Location = new Point(210, 95);

            buttonOk.Width = 75;

            // =====================================
            // CANCEL
            // =====================================

            buttonCancel.Text = "انصراف";


            buttonCancel.DialogResult = DialogResult.Cancel;

            buttonCancel.Location = new Point(295, 95);

            buttonCancel.Width = 75;


            // =====================================
            // ADD CONTROLS
            // =====================================

            form.Controls.Add(label);

            form.Controls.Add(textBox);

            form.Controls.Add(buttonOk);

            form.Controls.Add(buttonCancel);

            form.AcceptButton = buttonOk;

            form.CancelButton = buttonCancel;

            textBox.SelectAll();

            textBox.Focus();

            if (
                form.ShowDialog(this) == DialogResult.OK)
            {
                return textBox.Text;
            }

            return null;
        }


        // =========================================
        // PROFESSIONAL CHAT LIST
        // =========================================

        private void LstChats_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
                return;

            ConversationInfo info = lstChats.Items[e.Index] as ConversationInfo;

            if (info == null)
                return;

            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            using (SolidBrush background = new SolidBrush(selected ? ThemeSelected : ThemeSidebar))
                e.Graphics.FillRectangle(background, e.Bounds);

            // Selection bar on the right edge (like the Qdrant collection list).
            if (selected)
            {
                using (SolidBrush bar = new SolidBrush(ThemeAccentText))
                    e.Graphics.FillRectangle(bar, e.Bounds.Right - 4, e.Bounds.Y, 4, e.Bounds.Height);
            }

            using (Pen line = new Pen(ThemeSideLine))
                e.Graphics.DrawLine(line, e.Bounds.X + 12, e.Bounds.Bottom - 1, e.Bounds.Right - 12, e.Bounds.Bottom - 1);

            using (Font iconFont = new Font("Segoe UI Emoji", 13F))
            using (SolidBrush iconBrush = new SolidBrush(selected ? ThemeAccentText : ThemeSideSub))
                e.Graphics.DrawString("💬", iconFont, iconBrush, e.Bounds.X + 12, e.Bounds.Y + 14);

            string title = string.IsNullOrWhiteSpace(info.Title) ? "گفتگوی جدید" : info.Title;

            DateTime stamp = info.UpdatedAt != default(DateTime) ? info.UpdatedAt : info.CreatedAt;
            string sub = stamp == default(DateTime)
                ? string.Empty
                : stamp.ToString("yyyy-MM-dd   HH:mm", System.Globalization.CultureInfo.InvariantCulture);

            Rectangle titleRect = new Rectangle(e.Bounds.X + 46, e.Bounds.Y + 8, e.Bounds.Width - 64, 24);
            Rectangle subRect = new Rectangle(e.Bounds.X + 46, e.Bounds.Y + 32, e.Bounds.Width - 64, 18);

            const TextFormatFlags flags =
                TextFormatFlags.Right | TextFormatFlags.RightToLeft |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;

            using (Font titleFont = new Font("Tahoma", 9.75F, FontStyle.Bold))
                TextRenderer.DrawText(e.Graphics, title, titleFont, titleRect, ThemeSideText, flags);

            if (sub.Length > 0)
            {
                using (Font subFont = new Font("Tahoma", 8.25F))
                    TextRenderer.DrawText(e.Graphics, sub, subFont, subRect, ThemeSideSub, flags);
            }
        }


        // =========================================
        // TEST EMBEDDING
        // =========================================

        private async Task TestEmbedding()
        {
            OllamaEmbedding embedding = new OllamaEmbedding();


            float[] vector = await embedding.CreateEmbeddingAsync(
                    "شرکت ما در سال 1395 تأسیس شد.");


            MessageBox.Show("تعداد اعداد Vector: " + vector.Length);
        }

        private async Task TestSemanticSearchDetailed()
        {
            string vectorFile =
                Path.Combine(
                    Application.StartupPath,
                    "Data",
                    "vectors.json");

            OllamaEmbedding embedding = new OllamaEmbedding();

            LocalVectorStore store = new LocalVectorStore(vectorFile);

            SemanticSearch search = new SemanticSearch(embedding, store);

            string question = "مهرکام پارس چه محصولاتی تولید می کند؟";

            List<SearchResult> results = await search.SearchWithScoreAsync(question, 100);

            StringBuilder sb = new StringBuilder();

            sb.AppendLine("QUESTION:");
            sb.AppendLine(question);
            sb.AppendLine();
            sb.AppendLine("RESULT COUNT: " + results.Count);
            sb.AppendLine();

            int index = 1;

            foreach (SearchResult result in results)
            {
                sb.AppendLine("RESULT #" + index);

                sb.AppendLine("Score: " + result.Score.ToString("0.000000"));

                sb.AppendLine("File: " + result.Chunk.FileName);

                sb.AppendLine("ChunkIndex: " + result.Chunk.ChunkIndex);

                sb.AppendLine();

                sb.AppendLine(result.Chunk.Content);

                sb.AppendLine();
                sb.AppendLine("================================");

                sb.AppendLine();

                index++;
            }

            MessageBox.Show(sb.ToString(), "Detailed Semantic Search");
        }


        // =========================================
        // TEST SEMANTIC SEARCH
        // =========================================

        private async Task TestSemanticSearch()
        {
            string vectorFile = Path.Combine(Application.StartupPath, "Data", "vectors.json");

            OllamaEmbedding embedding = new OllamaEmbedding();

            LocalVectorStore store = new LocalVectorStore(vectorFile);

            SemanticSearch search = new SemanticSearch(embedding, store);

            List<SearchResult> results = await search.SearchWithScoreAsync("زبان برنامه نویسی پروژه چیست؟", 3);

            StringBuilder sb = new StringBuilder();


            foreach (
                SearchResult result
                in results)
            {
                sb.AppendLine(
                    "Score: " +
                    result.Score.ToString(
                        "0.000"));


                sb.AppendLine(
                    "File: " +
                    result.Chunk.FileName);


                sb.AppendLine(
                    result.Chunk.Content);


                sb.AppendLine(
                    "-------------------------");
            }


            MessageBox.Show(
                sb.ToString());
        }

        private async void BtnRebuildVectors_Click(object sender, EventArgs e)
        {
            await btnIndexDocument_Click();
            //await RebuildVectorsAsync();
        }

        private async Task btnIndexDocument_Click()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Documents|*.txt;*.docx";
                dialog.Multiselect = true;
                dialog.Title = "انتخاب اسناد برای ایندکس";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                DialogResult result = MessageBox.Show("برای بازسازی اطلاعات اطمینان دارید؟", "بازسازی اطلاعات"
                    , MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (
                    result !=
                    DialogResult.Yes)
                {
                    return;
                }

                // Unchanged files are skipped; hold Shift while clicking to index them anyway.
                bool forceIndex = (Control.ModifierKeys & Keys.Shift) == Keys.Shift;
                _indexer.ResetStats();

                BtnRebuildVectors.Enabled = false;
                int processedFiles = 0;
                try
                {
                    int totalChunks = 0;

                    foreach (string file in dialog.FileNames)
                    {
                        string fileName = Path.GetFileName(file);

                        lblStatus.Text = "● در حال Index کردن: "
                            + fileName + "\r\n"
                            + processedFiles
                            + " از "
                            + dialog.FileNames.Length;

                        lblStatus.Refresh();

                        int count = await _indexer.IndexFileAsync(file, forceIndex);

                        processedFiles++;
                        lblStatus.Text = "● در حال Index کردن: "
                            + fileName + "\r\n"
                            + processedFiles
                            + " از "
                            + dialog.FileNames.Length;

                        lblStatus.Refresh();

                        totalChunks += count;
                    }

                    MessageBox.Show(Owner == null ? this : Owner,
                        "ایندکس با موفقیت انجام شد.\n\n" +
                        "تعداد فایل‌ها: " + dialog.FileNames.Length + "\n" +
                        "فایل‌های بدون تغییر (رد شد): " + _indexer.SkippedFiles + "\n" +
                        "قطعات جدید امبد‌شده: " + _indexer.EmbeddedChunks +
                        (_indexer.ReusedChunks > 0 ? "  |  قطعات بازاستفاده‌شده: " + _indexer.ReusedChunks : "") + "\n" +
                        "تعداد قطعات ذخیره‌شده: " + totalChunks +
                        (_indexer.SkippedFiles == dialog.FileNames.Length
                            ? "\n\nهمهٔ فایل‌ها بدون تغییر بودند. برای ایندکس اجباری هنگام کلیک Shift را نگه دارید."
                            : string.Empty),
                        "Index Completed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.ToString(),
                        "Index Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                finally
                {
                    BtnRebuildVectors.Enabled = true;
                }
            }
        }

        private (string answer, string sources) ParseBotResponse(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return ("", "");

            const string sourcesTag = "منابع:";

            int index = message.IndexOf(
                sourcesTag,
                StringComparison.OrdinalIgnoreCase
            );

            if (index == -1)
                return (message.Trim(), "");

            // استخراج متن پاسخ
            string answer = message
                .Substring(0, index)
                .Trim();

            // استخراج منابع
            string sources = message
                .Substring(index + sourcesTag.Length)
                .Trim();

            return (answer, sources);
        }

        //private async Task RebuildVectorsAsync()
        //{
        //    string vectorFile =
        //        Path.Combine(
        //            Application.StartupPath,
        //            "Data",
        //            "vectors.json");


        //    // =========================================
        //    // DIRECTORY
        //    // =========================================

        //    string sourceDirectory =
        //        @"C:\Test";


        //    // =========================================
        //    // CHECK DIRECTORY
        //    // =========================================

        //    if (!Directory.Exists(sourceDirectory))
        //    {
        //        MessageBox.Show(
        //            "دایرکتوری پیدا نشد:\r\n\r\n" +
        //            sourceDirectory,
        //            "خطا",
        //            MessageBoxButtons.OK,
        //            MessageBoxIcon.Error);

        //        return;
        //    }


        //    try
        //    {
        //        btnSend.Enabled = false;


        //        lblStatus.Text =
        //            "● در حال پیدا کردن فایل‌های TXT...";

        //        lblStatus.ForeColor =
        //            Color.Gold;


        //        // =========================================
        //        // GET ALL TXT FILES
        //        // =========================================

        //        string[] files =
        //            Directory.GetFiles(
        //                sourceDirectory,
        //                "*.txt",
        //                SearchOption.TopDirectoryOnly);


        //        if (files.Length == 0)
        //        {
        //            MessageBox.Show(
        //                "هیچ فایل TXT در دایرکتوری پیدا نشد.",
        //                "RAG",
        //                MessageBoxButtons.OK,
        //                MessageBoxIcon.Information);

        //            return;
        //        }


        //        // =========================================
        //        // DELETE OLD VECTOR DATA
        //        // =========================================

        //        if (File.Exists(vectorFile))
        //        {
        //            File.Delete(vectorFile);
        //        }


        //        // =========================================
        //        // CREATE COMPONENTS
        //        // =========================================

        //        OllamaEmbedding embedding =
        //            new OllamaEmbedding();


        //        LocalVectorStore store =
        //            new LocalVectorStore(
        //                vectorFile);


        //        TextChunker chunker =
        //            new TextChunker(
        //                500,
        //                100);


        //        KnowledgeIndexer indexer =
        //            new KnowledgeIndexer(
        //                chunker,
        //                embedding,
        //                store);


        //        // =========================================
        //        // INDEX FILES
        //        // =========================================

        //        int totalChunks = 0;

        //        int processedFiles = 0;


        //        foreach (string file in files)
        //        {
        //            processedFiles++;


        //            string fileName =
        //                Path.GetFileName(file);


        //            lblStatus.Text =
        //                "● در حال Index کردن: " +
        //                fileName +
        //                " (" +
        //                processedFiles +
        //                "/" +
        //                files.Length +
        //                ")";


        //            // =====================================
        //            // INDEX FILE
        //            // =====================================

        //            int count =
        //                await indexer.IndexFileAsync(
        //                    file);


        //            totalChunks += count;
        //        }


        //        // =========================================
        //        // SUCCESS
        //        // =========================================

        //        lblStatus.Text =
        //            "● آماده";

        //        lblStatus.ForeColor =
        //            Color.LightGreen;


        //        MessageBox.Show(
        //            "Index کردن با موفقیت انجام شد.\r\n\r\n" +

        //            "تعداد فایل‌ها: " +
        //            processedFiles +
        //            "\r\n" +

        //            "تعداد Chunkها: " +
        //            totalChunks,

        //            "RAG",

        //            MessageBoxButtons.OK,
        //            MessageBoxIcon.Information);
        //    }
        //    catch (Exception ex)
        //    {
        //        lblStatus.Text =
        //            "● خطا";

        //        lblStatus.ForeColor =
        //            Color.Red;


        //        MessageBox.Show(
        //            "خطا در Index کردن فایل‌ها:\r\n\r\n" +
        //            ex.Message,

        //            "خطا",

        //            MessageBoxButtons.OK,
        //            MessageBoxIcon.Error);
        //    }
        //    finally
        //    {
        //        btnSend.Enabled = true;
        //    }
        //}

        #region OldVectorMethod
        //private async Task RebuildVectorsAsync()
        //{
        //    string vectorFile =
        //        Path.Combine(
        //            Application.StartupPath,
        //            "Data",
        //            "vectors.json");


        //    string sourceFile =
        //        @"C:\Test\test.txt";


        //    if (!File.Exists(sourceFile))
        //    {
        //        MessageBox.Show(
        //            "فایل منبع پیدا نشد:\r\n\r\n" +
        //            sourceFile);

        //        return;
        //    }


        //    try
        //    {
        //        btnSend.Enabled = false;

        //        lblStatus.Text =
        //            "● در حال بازسازی Vectorها...";

        //        lblStatus.ForeColor =
        //            Color.Gold;


        //        // =====================================
        //        // DELETE OLD VECTOR DATA
        //        // =====================================

        //        if (File.Exists(vectorFile))
        //        {
        //            File.Delete(vectorFile);
        //        }


        //        // =====================================
        //        // CREATE COMPONENTS
        //        // =====================================

        //        OllamaEmbedding embedding =
        //            new OllamaEmbedding();


        //        LocalVectorStore store =
        //            new LocalVectorStore(
        //                vectorFile);


        //        TextChunker chunker =
        //            new TextChunker(
        //                1000,
        //                150);


        //        KnowledgeIndexer indexer =
        //            new KnowledgeIndexer(
        //                chunker,
        //                embedding,
        //                store);


        //        // =====================================
        //        // INDEX NEW DOCUMENT
        //        // =====================================

        //        int count =
        //            await indexer.IndexFileAsync(
        //                sourceFile);


        //        lblStatus.Text =
        //            "● آماده";

        //        lblStatus.ForeColor =
        //            Color.LightGreen;


        //        MessageBox.Show(
        //            "بازسازی Vector با موفقیت انجام شد.\r\n\r\n" +
        //            "تعداد Chunkهای جدید: " +
        //            count,
        //            "RAG",
        //            MessageBoxButtons.OK,
        //            MessageBoxIcon.Information);
        //    }
        //    catch (Exception ex)
        //    {
        //        lblStatus.Text =
        //            "● خطا";

        //        lblStatus.ForeColor =
        //            Color.Red;


        //        MessageBox.Show(
        //            "خطا در بازسازی Vector:\r\n\r\n" +
        //            ex.Message,
        //            "خطا",
        //            MessageBoxButtons.OK,
        //            MessageBoxIcon.Error);
        //    }
        //    finally
        //    {
        //        btnSend.Enabled = true;
        //    }
        //}
        #endregion

        #region NewVectorMethodForMoreFiles

        private async Task RebuildVectorsAsync()
        {
            string sourceDirectory =
                @"C:\Test";

            if (!Directory.Exists(sourceDirectory))
            {
                MessageBox.Show(
                    "پوشه منبع پیدا نشد:\r\n\r\n" +
                    sourceDirectory,
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            try
            {
                btnSend.Enabled = false;

                lblStatus.Text =
                    "● در حال پیدا کردن فایل‌ها...";

                lblStatus.ForeColor = Color.Gold;

                string[] files =
                    Directory.GetFiles(sourceDirectory, "*.*", SearchOption.TopDirectoryOnly)
                    .Where(file =>
                    {
                        string extension =
                            Path.GetExtension(file).ToLowerInvariant();

                        return extension == ".txt"
                            || extension == ".docx"
                            || extension == ".doc";
                    })
                        .ToArray();

                LocalVectorStore store = new LocalVectorStore(databaseFile);

                if (files.Length == 0)
                {
                    store.Clear();

                    MessageBox.Show(
                        "هیچ فایل TXT در پوشه پیدا نشد.",
                        "RAG",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                // =========================================
                // CREATE COMPONENTS
                // =========================================

                OllamaEmbedding embedding =
                    new OllamaEmbedding();

                TextChunker chunker =
                    new TextChunker(1000, 150);

                QdrantService qdrant = new QdrantService();

                KnowledgeIndexer indexer =
                    new KnowledgeIndexer(
                        chunker,
                        embedding,
                        qdrant);

                // =========================================
                // CLEAR OLD DATA BEFORE REBUILD
                // =========================================

                store.Clear();

                // =========================================
                // INDEX ALL FILES
                // =========================================

                int totalChunks = 0;
                int processedFiles = 0;

                foreach (string file in files)
                {
                    processedFiles++;

                    string fileName =
                        Path.GetFileName(file);

                    lblStatus.Text =
                        "● در حال Index کردن: " +
                        fileName +
                        "\r\n" +
                        processedFiles +
                        " از " +
                        files.Length;

                    lblStatus.Refresh();

                    int count =
                        await indexer.IndexFileAsync(file);

                    totalChunks += count;
                }

                lblStatus.Text = "● آماده";
                lblStatus.ForeColor = Color.LightGreen;

                MessageBox.Show(
                    "Index کردن با موفقیت انجام شد.\r\n\r\n" +
                    "تعداد فایل‌ها: " + processedFiles + "\r\n" +
                    "تعداد Chunkها: " + totalChunks + "\r\n\r\n" +
                    "مسیر دیتابیس:\r\n" + databaseFile,
                    "RAG",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblStatus.Text = "● خطا";
                lblStatus.ForeColor = Color.Red;

                MessageBox.Show(
                    "خطا در Index کردن فایل‌ها:\r\n\r\n" +
                    ex.ToString(),
                    "خطا",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnSend.Enabled = true;
            }
        }
        #endregion

        private string ReadWordFile(string filePath)
        {
            using (var document =
                DocumentFormat.OpenXml.Packaging
                    .WordprocessingDocument.Open(filePath, false))
            {
                return document.MainDocumentPart?
                    .Document?
                    .Body?
                    .InnerText ?? string.Empty;
            }
        }

        private string LoadPrompt(string promptType)
        {
            string databaseFile = Path.Combine(
                Application.StartupPath,
                "Data",
                "knowledge.db");

            if (!File.Exists(databaseFile))
                throw new FileNotFoundException("فایل دیتابیس پیدا نشد.");

            using (SQLiteConnection connection =
                new SQLiteConnection(
                    "Data Source=" + databaseFile + ";Version=3;"))
            {
                connection.Open();

                string sql = @"
            SELECT PromptText
            FROM SystemPrompts
            WHERE PromptType = @type
              AND IsActive = 1
            LIMIT 1;";

                using (SQLiteCommand command =
                    new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@type", promptType);

                    object result = command.ExecuteScalar();

                    if (result == null || result == DBNull.Value)
                    {
                        throw new Exception(
                            "هیچ Prompt فعالی از نوع " +
                            promptType + " در دیتابیس وجود ندارد.");
                    }

                    var conversations = _storage.GetConversations().Select(x => x.Title);
                    var conversationsStr = string.Join(",", conversations);
                    result = Convert.ToString(result).Replace("{0}", conversationsStr);

                    return Convert.ToString(result);
                }
            }
        }


        private bool TryResolveNumberedReference(
            string question,
            out string resolvedQuestion)
        {
            resolvedQuestion = null;

            if (_currentChat == null ||
                _currentChat.Messages == null)
                return false;

            // تشخیص سؤال‌هایی مثل:
            // 2 رو توضیح بده
            // مورد 2 را شرح بده
            // گزینه ۲ رو بیشتر توضیح بده

            Match questionMatch = Regex.Match(
                question ?? "",
                @"^\s*(?:(?:مورد|گزینه)\s*)?([0-9۰-۹]+)\s*(?:(?:رو|را)\s*)?(?:توضیح|شرح|بیشتر|کامل)",
                RegexOptions.IgnoreCase);

            if (!questionMatch.Success)
                return false;

            int requestedNumber;

            if (!int.TryParse(
                NormalizeDigits(questionMatch.Groups[1].Value),
                out requestedNumber))
                return false;

            // پیدا کردن آخرین پاسخ دستیار که لیست شماره‌دار دارد
            for (int i = _currentChat.Messages.Count - 2;
                 i >= 0;
                 i--)
            {
                ChatMessage message = _currentChat.Messages[i];

                if (message == null ||
                    message.role != "assistant" ||
                    string.IsNullOrWhiteSpace(message.content))
                    continue;

                string[] lines = message.content.Split(
                    new[] { "\r\n", "\n" },
                    StringSplitOptions.None);

                foreach (string line in lines)
                {
                    Match itemMatch = Regex.Match(
                        line,
                        @"^\s*([0-9۰-۹]+)\s*[-.)ـ:]\s*(.+?)\s*$");

                    if (!itemMatch.Success)
                        continue;

                    int itemNumber;

                    if (!int.TryParse(
                        NormalizeDigits(itemMatch.Groups[1].Value),
                        out itemNumber))
                        continue;

                    if (itemNumber == requestedNumber)
                    {
                        string itemTitle = itemMatch.Groups[2].Value.Trim();

                        resolvedQuestion =
                            "توضیح کامل درباره «" +
                            itemTitle +
                            "» در ارتباط با موضوع قبلی گفتگو.";

                        System.Diagnostics.Debug.WriteLine(
                            "[MEMORY REFERENCE] " +
                            question + " => " + resolvedQuestion);

                        return true;
                    }
                }
            }

            return false;
        }

        private string NormalizeDigits(string value)
        {
            if (string.IsNullOrEmpty(value))
                return value;

            return value
                .Replace('۰', '0')
                .Replace('۱', '1')
                .Replace('۲', '2')
                .Replace('۳', '3')
                .Replace('۴', '4')
                .Replace('۵', '5')
                .Replace('۶', '6')
                .Replace('۷', '7')
                .Replace('۸', '8')
                .Replace('۹', '9');
        }

        private void btnLlmSettings_Click(object sender, EventArgs e)
        {
            DialogResult settingsResult;

            using (var f = new frmLlmSettings())
                settingsResult = f.ShowDialog(this);

            LoadModelSwitcher();

            if (settingsResult == DialogResult.OK)
            {
                bool dark = LlmSettings.Load().DarkTheme;

                if (dark != ThemeIsDark)
                {
                    ApplyTheme(dark);

                    // Rebuild the open chat so its bubbles use the new colours (only when idle).
                    if (_currentChat != null && btnSend.Enabled)
                        OpenChat(_currentChat.Id);
                }
            }
        }
    }
}