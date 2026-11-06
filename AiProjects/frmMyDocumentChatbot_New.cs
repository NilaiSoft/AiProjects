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

        // =========================================
        // CONSTRUCTOR
        // =========================================

        public frmMyDocumentChatbot_New()
        {
            InitializeComponent();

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
                    var ans = ParseBotResponse(message.content);
                    if (message.role == "user")
                    {
                        AddUserMessage(ans.answer);
                    }
                    else if (message.role == "assistant")
                    {
                        AddBotMessage(ans.answer, ans.sources);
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

            AddUserMessage(text);


            // =====================================
            // SAVE USER MESSAGE
            // =====================================

            _currentChat.Messages.Add(new ChatMessage
            {
                role = "user",

                content = text,

                date = DateTime.Now
            });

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

                QuestionAnalysis analysis =
                    await AnalyzeQuestionAsync(text);

                // =====================================
                // STEP 2: CHECK QUESTION COMPLETENESS
                // =====================================

                if (analysis.IsImperfect)
                {
                    string clarification =
                        analysis.ClarificationQuestion;

                    if (string.IsNullOrWhiteSpace(clarification))
                    {
                        clarification =
                            "لطفاً سؤال خود را دقیق‌تر توضیح دهید.";
                    }

                    // نمایش سؤال تکمیلی
                    AddBotMessage(clarification, "");

                    // ذخیره در تاریخچه مکالمه
                    _currentChat.Messages.Add(
                        new ChatMessage
                        {
                            role = "assistant",
                            content = clarification,
                            date = DateTime.Now
                        });

                    _storage.SaveConversation(_currentChat);

                    lblStatus.Text = "● منتظر پاسخ شما";
                    lblStatus.ForeColor = Color.Gold;

                    return;
                }

                // =====================================
                // STEP 3: SEND COMPLETE QUESTION TO RAG
                // =====================================

                string finalQuestion =
                    string.IsNullOrWhiteSpace(analysis.RefinedQuestion)
                        ? text
                        : analysis.RefinedQuestion;

                var answer =
                    await AskRagWithSourceAsync(finalQuestion);


                // =================================
                // DISPLAY AI MESSAGE
                // =================================

                AddBotMessage(answer.Item1, answer.Item2);

                // =================================
                // SAVE AI MESSAGE
                // =================================

                _currentChat.Messages.Add(
                    new ChatMessage
                    {
                        role = "assistant",
                        content = answer.Item1,
                        sources = answer.Item2,
                        date = DateTime.Now
                    });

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

        private async Task<Tuple<string, string>> AskRagWithSourceAsync(string question)
        {
            if (!File.Exists(databaseFile))
            {
                throw new FileNotFoundException(
                    "دیتابیس دانش پیدا نشد.\r\n\r\n" +
                    "ابتدا اسناد TXT و Word را Index کنید.",
                    databaseFile);
            }

            if (string.IsNullOrWhiteSpace(question))
            {
                return new Tuple<string, string>("لطفاً سؤال خود را وارد کنید.", "");
            }

            // =====================================
            // EMBEDDING
            // =====================================

            OllamaEmbedding embedding =
                new OllamaEmbedding();

            // =====================================
            // SQLITE VECTOR STORE
            // =====================================

            LocalVectorStore store =
                new LocalVectorStore(databaseFile);

            // =====================================
            // SEMANTIC SEARCH
            // =====================================

            SemanticSearch search =
                new SemanticSearch(
                    embedding,
                    store);

            // =====================================
            // RETRIEVE RELEVANT CHUNKS
            // =====================================

            // =====================================
            // RETRIEVE CANDIDATE CHUNKS
            // =====================================

            // =====================================
            // HYBRID SEARCH
            // =====================================

            List<SearchResult> results =
                await search.HybridSearchAsync(
                    question,
                    topK: 8,
                    candidateCount: 100);

            // =====================================
            // VALIDATE RESULTS
            // =====================================

            List<SearchResult> relevantResults =
                results
                    .Where(x =>
                        x != null &&
                        x.Chunk != null &&
                        !string.IsNullOrWhiteSpace(x.Chunk.Content))
                    .ToList();

            if (relevantResults.Count == 0)
            {
                return new Tuple<string, string>(
                    "اطلاعات مرتبطی در اسناد پیدا نشد.", "");
            }

            // =====================================
            // BUILD CONTEXT
            // =====================================

            StringBuilder context = new StringBuilder();

            int index = 1;

            foreach (SearchResult result in relevantResults)
            {
                context.AppendLine(
                    "===== سند " + index + " =====");

                context.AppendLine(
                    "نام فایل: " +
                    result.Chunk.FileName);

                context.AppendLine(
                    "محتوای مرتبط:");

                context.AppendLine(
                    result.Chunk.Content);

                context.AppendLine(
                    "============================");

                index++;
            }

            // =====================================
            // ASK OLLAMA
            // =====================================
            string systemPrompt = LoadSystemPrompt();

            string answer =
                await AskOllamaWithRagAsync(
                    question,
                    context.ToString(),
                    systemPrompt);

            if (string.IsNullOrWhiteSpace(answer))
            {
                answer = "پاسخی از سیستم دریافت نشد.";
            }

            // =====================================
            // ADD SOURCE FILES
            // =====================================

            StringBuilder finalAnswer =
                new StringBuilder();

            var ans = ParseBotResponse(answer);

            finalAnswer.AppendLine(answer.Trim());
            finalAnswer.AppendLine();

            if (false)
            {
                finalAnswer.AppendLine("📚 منابع:");
                List<string> sourceNames =
                    results
                        .Where(x =>
                            x != null &&
                            x.Chunk != null &&
                            !string.IsNullOrWhiteSpace(
                                x.Chunk.FileName))
                        .Select(x => x.Chunk.FileName)
                        .Distinct()
                        .ToList();

                foreach (string source in sourceNames)
                {
                    finalAnswer.AppendLine("• " + source);
                }
            }

            return new Tuple<string, string>(ans.answer, ans.sources);
        }

        private async Task<string> AskOllamaWithRagAsync(
            string question,
            string context,
            string systemPrompt)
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

                string userContent =
                    "منابع مستند بازیابی‌شده:\r\n" +
                    (context ?? "") +
                    "\r\n===== سؤال فعلی کاربر =====\r\n" +
                    question;

                messages.Add(new OllamaMessage
                {
                    role = "user",
                    content = userContent
                });

                var request = new OllamaRequest
                {
                    model = Model,
                    messages = messages,
                    stream = false
                };

                var serializer = new JavaScriptSerializer
                {
                    MaxJsonLength = int.MaxValue
                };

                string json = serializer.Serialize(request);

                System.Diagnostics.Debug.WriteLine(
                    $"Ollama URL: {OllamaUrl}");

                System.Diagnostics.Debug.WriteLine(
                    $"Model: {Model}");

                System.Diagnostics.Debug.WriteLine(
                    $"Messages: {messages.Count}");

                System.Diagnostics.Debug.WriteLine(
                    $"Context chars: {(context ?? "").Length}");

                System.Diagnostics.Debug.WriteLine(
                    $"Request JSON chars: {json.Length}");

                using (var content = new StringContent(
                    json, Encoding.UTF8, "application/json"))
                using (HttpResponseMessage response =
                    await _httpClient.PostAsync(OllamaUrl, content))
                {
                    string responseJson =
                        await response.Content.ReadAsStringAsync();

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

                    OllamaResponse result =
                        serializer.Deserialize<OllamaResponse>(
                            responseJson);

                    if (result == null ||
                        result.message == null ||
                        string.IsNullOrWhiteSpace(
                            result.message.content))
                    {
                        throw new Exception(
                            "Ollama returned an empty response.");
                    }

                    return result.message.content.Trim();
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

        private void AddUserMessage(string message)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => AddUserMessage(message)));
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
                    BackColor = Color.AliceBlue,
                    Margin = new Padding(5, 5, 5, 10),
                    Padding = new Padding(10)
                };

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

                messageBox.SelectionColor = Color.DodgerBlue;
                messageBox.SelectionFont = new Font("Tahoma", 10, FontStyle.Bold);

                messageBox.AppendText("شما:\r\n");

                messageBox.SelectionColor = Color.Black;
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

                Button btnResarch = CreateResearchButton(message);
                toolTip.SetToolTip(btnResarch, "ارسال دوباره");
                btnResarch.Location = new Point(10 + btnCopy.Width, messagePanel.ClientSize.Height - btnResarch.Height - 5);
                messagePanel.Controls.Add(btnResarch);
                btnResarch.BringToFront();

                Button btnEdit = CreateEditButton(message);
                toolTip.SetToolTip(btnEdit, "ویرایش");
                btnEdit.Location = new Point(10 + btnCopy.Width + btnResarch.Width, messagePanel.ClientSize.Height - btnEdit.Height - 5);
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
                BackColor = Color.White,
                ForeColor = Color.DimGray,
                Font = new Font("Segoe UI Emoji", 11),
                Cursor = Cursors.Hand,
                TabStop = false,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };

            btnCopy.FlatAppearance.BorderSize = 0;
            btnCopy.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 240, 250);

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

            return btnCopy;
        }

        private Button CreateResearchButton(string message)
        {
            Button btnResarch = new Button
            {
                Text = "🔃",
                Width = 35,
                Height = 30,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = Color.DimGray,
                Font = new Font("Segoe UI Emoji", 11),
                Cursor = Cursors.Hand,
                TabStop = false,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };

            btnResarch.FlatAppearance.BorderSize = 0;
            btnResarch.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(230, 240, 250);

            btnResarch.Click += async (sender, e) =>
            {
                try
                {
                    ToolTip tip = new ToolTip();
                    tip.Show("در حال جستجوی دوباره", btnResarch, 0, -25, 1500);
                    await SendMessageAsync(message);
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
                BackColor = Color.White,
                ForeColor = Color.DimGray,
                Font = new Font("Segoe UI Emoji", 11),
                Cursor = Cursors.Hand,
                TabStop = false,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };

            btnResarch.FlatAppearance.BorderSize = 0;
            btnResarch.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(230, 240, 250);

            btnResarch.Click += async (sender, e) =>
            {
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

            return btnResarch;
        }
        // =========================================
        // AI MESSAGE
        // =========================================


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
                    BackColor = Color.Honeydew,
                    Margin = new Padding(5, 5, 5, 0),
                    Padding = new Padding(10)
                };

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

                messageBox.SelectionColor = Color.ForestGreen;
                messageBox.SelectionFont =
                    new Font("Tahoma", 10, FontStyle.Bold);

                messageBox.AppendText("🤖 AI:\r\n");

                messageBox.SelectionColor = Color.Black;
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
                    BackColor = Color.Honeydew,
                    Font = new Font("Tahoma", 9),
                    Cursor = Cursors.Hand
                };

                btnExpand.FlatAppearance.BorderSize = 0;

                // پنل فرزند منابع
                Panel sourcePanel = new Panel
                {
                    Width = panelWidth,
                    BackColor = Color.WhiteSmoke,
                    Visible = false,
                    Margin = Padding.Empty,
                    Padding = new Padding(10)
                };

                // ریچ تکست باکس منابع
                RichTextBox sourceBox = new RichTextBox
                {
                    BorderStyle = BorderStyle.None,
                    ReadOnly = true,
                    DetectUrls = true,
                    WordWrap = true,
                    ScrollBars = RichTextBoxScrollBars.None,
                    BackColor = Color.WhiteSmoke,
                    RightToLeft = RightToLeft.Yes,
                    Font = new Font("Tahoma", 9),
                    Dock = DockStyle.Fill,
                };

                sourcePanel.Controls.Add(sourceBox);

                // نمونه منابع
                // در آینده منابع واقعی را اینجا اضافه کن
                var sources = source.Split(',');
                foreach (var src in sources)
                {
                    sourceBox.AppendText(src.Trim());
                    sourceBox.AppendText(Environment.NewLine);
                }

                // اندازه پنل فرزند
                sourcePanel.Height = 100;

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

                        ScrollChatToBottom();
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


            // =====================================
            // BACKGROUND
            // =====================================

            Color backgroundColor;


            if (selected)
            {
                backgroundColor = Color.FromArgb(225, 238, 252);
            }
            else
            {
                backgroundColor = Color.FromArgb(245, 246, 248);
            }

            using (SolidBrush background = new SolidBrush(backgroundColor))
            {
                e.Graphics.FillRectangle(background, e.Bounds);
            }

            // =====================================
            // BLUE INDICATOR
            // =====================================

            if (selected)
            {
                using (SolidBrush indicator = new SolidBrush(Color.FromArgb(0, 120, 215)))
                {
                    e.Graphics.FillRectangle(indicator, e.Bounds.X, e.Bounds.Y, 4, e.Bounds.Height);
                }
            }

            // =====================================
            // CHAT ICON
            // =====================================

            string icon = "💬";

            using (Font iconFont = new Font("Segoe UI Emoji", 14F))
            {
                e.Graphics.DrawString(icon, iconFont, Brushes.Gray, e.Bounds.X + 12, e.Bounds.Y + 14);
            }

            // =====================================
            // TITLE
            // =====================================

            string title = info.Title;

            if (
                string.IsNullOrWhiteSpace(title))
            {
                title = "گفتگوی جدید";
            }

            Rectangle textRectangle =
                new Rectangle(e.Bounds.X + 48, e.Bounds.Y + 8, e.Bounds.Width - 58, 35);


            Color textColor;


            if (selected)
            {
                textColor = Color.FromArgb(0, 80, 150);
            }
            else
            {
                textColor = Color.FromArgb(50, 50, 50);
            }


            using (Font titleFont = new Font("Tahoma", 9.5F, FontStyle.Bold))
            using (SolidBrush textBrush = new SolidBrush(textColor))
            {
                e.Graphics.DrawString(
                    title,
                    titleFont,
                    textBrush,
                    textRectangle);
            }


            // =====================================
            // SEPARATOR
            // =====================================

            using (
                Pen separator =
                    new Pen(Color.FromArgb(230, 231, 233)))
            {
                e.Graphics.DrawLine(
                    separator,
                    e.Bounds.X + 10,
                    e.Bounds.Bottom - 1,
                    e.Bounds.Right - 10,
                    e.Bounds.Bottom - 1);
            }


            // =====================================
            // FOCUS
            // =====================================

            e.DrawFocusRectangle();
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
        // TEST RAG INDEX
        // =========================================

        private async Task TestRag()
        {
            string vectorFile = Path.Combine(Application.StartupPath, "Data", "vectors.json");

            OllamaEmbedding embedding = new OllamaEmbedding();

            LocalVectorStore store = new LocalVectorStore(vectorFile);

            TextChunker chunker = new TextChunker(500, 100);

            KnowledgeIndexer indexer = new KnowledgeIndexer(chunker, embedding, store);

            int count = await indexer.IndexFileAsync(@"C:\Test\test.txt");

            MessageBox.Show("تعداد Chunk های ایجاد شده: " + count);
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
            DialogResult result = MessageBox.Show("برای بازسازی اطلاعات اطمینان دارید؟", "بازسازی اطلاعات",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);


            if (
                result !=
                DialogResult.Yes)
            {
                return;
            }

            await RebuildVectorsAsync();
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

                if (files.Length == 0)
                {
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

                LocalVectorStore store =
                    new LocalVectorStore(databaseFile);

                TextChunker chunker =
                    new TextChunker(1000, 150);

                KnowledgeIndexer indexer =
                    new KnowledgeIndexer(
                        chunker,
                        embedding,
                        store);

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


        private async Task<string> AskOllamaForQuestionAnalysisAsync(
            string question,
            string systemPrompt)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();

            try
            {
                var messages = new List<OllamaMessage>();

                // =====================================
                // SYSTEM PROMPT
                // =====================================

                messages.Add(new OllamaMessage
                {
                    role = "system",
                    content = systemPrompt
                });

                // =====================================
                // CHAT HISTORY
                // =====================================

                int historyCount = Math.Max(
                    0,
                    _currentChat.Messages.Count - 1);

                int startIndex = Math.Max(
                    0,
                    historyCount - 10);

                for (int i = startIndex; i < historyCount; i++)
                {
                    ChatMessage oldMessage =
                        _currentChat.Messages[i];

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

                // =====================================
                // CURRENT USER QUESTION
                // =====================================

                messages.Add(new OllamaMessage
                {
                    role = "user",
                    content = question
                });

                // =====================================
                // CREATE REQUEST
                // =====================================

                var request = new OllamaRequest
                {
                    model = Model,
                    messages = messages,
                    stream = false
                };

                // =====================================
                // SERIALIZE JSON
                // =====================================

                var serializer = new JavaScriptSerializer
                {
                    MaxJsonLength = int.MaxValue
                };

                string json = serializer.Serialize(request);

                // =====================================
                // DEBUG LOG
                // =====================================

                System.Diagnostics.Debug.WriteLine(
                    $"Ollama Analyzer URL: {OllamaUrl}");

                System.Diagnostics.Debug.WriteLine(
                    $"Model: {Model}");

                System.Diagnostics.Debug.WriteLine(
                    $"Messages: {messages.Count}");

                System.Diagnostics.Debug.WriteLine(
                    $"Question chars: {question.Length}");

                System.Diagnostics.Debug.WriteLine(
                    $"Request JSON chars: {json.Length}");

                // =====================================
                // SEND REQUEST
                // =====================================

                using (var content = new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json"))
                using (HttpResponseMessage response =
                    await _httpClient.PostAsync(OllamaUrl, content))
                {
                    string responseJson =
                        await response.Content.ReadAsStringAsync();

                    System.Diagnostics.Debug.WriteLine(
                        $"HTTP status: {(int)response.StatusCode}");

                    System.Diagnostics.Debug.WriteLine(
                        $"Elapsed: {sw.Elapsed}");

                    if (!response.IsSuccessStatusCode)
                    {
                        throw new Exception(
                            "Ollama Analyzer HTTP error: " +
                            response.StatusCode + "\r\n" +
                            responseJson);
                    }

                    // =====================================
                    // DESERIALIZE RESPONSE
                    // =====================================

                    OllamaResponse result =
                        serializer.Deserialize<OllamaResponse>(
                            responseJson);

                    if (result == null ||
                        result.message == null ||
                        string.IsNullOrWhiteSpace(result.message.content))
                    {
                        throw new Exception(
                            "Ollama Analyzer returned an empty response.");
                    }

                    return result.message.content.Trim();
                }
            }
            catch (TaskCanceledException ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Ollama Analyzer canceled after {sw.Elapsed}");

                System.Diagnostics.Debug.WriteLine(
                    $"HttpClient timeout: {_httpClient.Timeout}");

                System.Diagnostics.Debug.WriteLine(ex.ToString());

                throw;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Ollama Analyzer error after {sw.Elapsed}");

                System.Diagnostics.Debug.WriteLine(ex.ToString());

                throw;
            }
        }

        private async Task<QuestionAnalysis> AnalyzeQuestionAsync(
            string question)
        {


            string analyzerPrompt = @"
شما مسئول تحلیل سؤال کاربر برای جستجو در اسناد هستید.

هدف اصلی:
تشخیص منظور کاربر و آماده‌سازی سؤال برای جستجو است.
اصل بر کامل بودن سؤال است و نباید بیش از حد به سؤال کاربر ایراد بگیری.

قوانین مهم:

1. همیشه اصل را بر کامل بودن سؤال قرار بده.

2. اگر موضوع اصلی سؤال قابل تشخیص است، سؤال کامل است؛
   حتی اگر جزئیات و محدودیت‌های آن مشخص نباشند.

3. هرگز صرفاً برای دقیق‌تر شدن سؤال، سؤال تکمیلی نپرس.

4. اگر کاربر درباره یک شخص صحبت می‌کند،
   تمام اطلاعات موجود درباره همان شخص را مبنای جستجو قرار بده.

5. درخواست‌هایی مانند:
   «هرچی درباره احسان داری بگو»
   «درباره احسان توضیح بده»
   «اطلاعات احسان رو بده»
   «بیشتر توضیح بده»
   «ادامه بده»
   «این موضوع چیه؟»
   در صورت قابل تشخیص بودن موضوع از تاریخچه، کامل هستند.

6. از تاریخچه مکالمه برای تشخیص منظور عبارات مبهم استفاده کن.

7. نبود اطلاعات در اسناد به معنی ناقص بودن سؤال نیست.

8. اگر پاسخ سؤال در اسناد وجود نداشته باشد،
   این موضوع باید در مرحله پاسخ‌گویی مشخص شود،
   نه در مرحله تحلیل سؤال.

9. اگر سؤال کلی است ولی موضوع آن مشخص است،
   آن را کامل در نظر بگیر.

10. فقط زمانی سؤال را ناقص اعلام کن که واقعاً
    نتوانی موضوع اصلی یا مرجع سؤال را از متن و تاریخچه تشخیص بدهی.

11. اگر بین کامل و ناقص بودن سؤال شک داری،
    حتماً سؤال را کامل در نظر بگیر.

12. نام اشخاص را تغییر نده و شخص دیگری جایگزین نکن.

13. اگر سؤال کامل است، آن را بدون تغییر منظور کاربر
    برای جستجو در اسناد بازنویسی کن.

14. اگر سؤال ناقص است:
    IsImperfect را true قرار بده،
    فقط یک سؤال ضروری بپرس
    و RefinedQuestion را خالی قرار بده.

15. در حالت کامل:
    IsImperfect را false قرار بده،
    ClarificationQuestion را خالی قرار بده
    و RefinedQuestion را تکمیل کن.

قوانین عنوان گفتگو:

1. عنوان باید خلاصه موضوع اولین سؤال کاربر باشد.
2. عنوان حداکثر 15 کلمه و به زبان فارسی باشد.
3. نام اشخاص را تغییر نده.
4. اگر عنوان قبلاً مشخص شده، همان را حفظ کن.
5. عنوان را در ChatTitle قرار بده.

قوانین بسیار مهم JSON:

1. خروجی فقط و فقط یک JSON معتبر باشد.
2. هیچ توضیحی قبل یا بعد از JSON ننویس.
3. از Markdown و کدبلاک استفاده نکن.
4. تمام کلیدها و مقادیر متنی باید با دابل کوتیشن استاندارد JSON باشند.
5. در رشته‌های JSON از کاراکترهای کنترلی غیرمجاز استفاده نکن.
6. ساختار خروجی دقیقاً مطابق نمونه‌های زیر باشد.
7. هیچ فیلد اضافه‌ای تولید نکن.
8. مقادیر IsImperfect حتماً boolean باشند، نه رشته متنی.

ساختار خروجی در صورت کامل بودن سؤال:

{
  ""IsImperfect"": false,
  ""ClarificationQuestion"": """",
  ""RefinedQuestion"": ""سؤال بازنویسی‌شده برای جستجو"",
  ""ChatTitle"": ""عنوان گفتگو""
}

ساختار خروجی در صورت ناقص بودن سؤال:

{
  ""IsImperfect"": true,
  ""ClarificationQuestion"": ""یک سؤال تکمیلی ضروری"",
  ""RefinedQuestion"": """",
  ""ChatTitle"": ""عنوان گفتگو""
}
";

            try
            {
                string response =
                    await AskOllamaForQuestionAnalysisAsync(
                        question,
                        analyzerPrompt);

                if (string.IsNullOrWhiteSpace(response))
                    throw new Exception("پاسخ تحلیل سؤال خالی است.");

                int start = response.IndexOf('{');
                int end = response.LastIndexOf('}');

                if (start < 0 || end <= start)
                    throw new Exception("JSON معتبر دریافت نشد.");

                string json = response.Substring(
                    start,
                    end - start + 1);

                JavaScriptSerializer serializer =
                    new JavaScriptSerializer();

                QuestionAnalysis result =
                    serializer.Deserialize<QuestionAnalysis>(json);

                if (result == null)
                    throw new Exception("نتیجه تحلیل قابل پردازش نیست.");

                //if (!result.IsImperfect)
                //    RenameChat(result.ChatTitle);

                if (_currentChat.Messages.Count == 1)
                    if (!string.IsNullOrWhiteSpace(result.ChatTitle))
                    {
                        RenameChat(result.ChatTitle);
                    }

                return result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Question Analyzer Error: " + ex);

                // در صورت خطای تحلیل، مکالمه متوقف نشود.
                return new QuestionAnalysis
                {
                    IsImperfect = false,
                    //RefinedQuestion = question
                };
            }
        }
    }
}