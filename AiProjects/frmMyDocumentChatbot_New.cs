using System;
using System.Collections.Generic;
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


        private const string OllamaUrl =
            "http://127.0.0.1:11500/api/chat";


        private const string Model =
            "llama3.1:8b";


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

            _httpClient =
                new HttpClient();

            _httpClient.Timeout =
                TimeSpan.FromMinutes(10);


            // =====================================
            // CHAT STORAGE
            // =====================================

            _storage =
                new ChatStorage("aiChatDocument");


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
                ConversationInfo info =
                    lstChats.Items[0]
                    as ConversationInfo;


                if (info != null)
                {
                    //OpenChat(info.Id);
                }
            }
        }

        // =========================================
        // LOAD CONVERSATIONS
        // =========================================

        private void LoadConversations()
        {
            lstChats.Items.Clear();


            List<ConversationInfo>
                conversations =
                _storage.GetConversations();


            foreach (
                ConversationInfo chat
                in conversations)
            {
                lstChats.Items.Add(chat);
            }
        }


        // =========================================
        // NEW CHAT
        // =========================================

        private void BtnNewChat_Click(
            object sender,
            EventArgs e)
        {
            CreateNewChat();
        }


        private void CreateNewChat()
        {
            ChatConversation chat =
                _storage.CreateConversation(
                    "گفتگوی جدید");


            _currentChat =
                chat;


            LoadConversations();


            SelectChat(
                chat.Id);


            txtMessage.Clear();


            lblStatus.Text =
                "● آماده";


            lblStatus.ForeColor =
                Color.LightGreen;


            txtMessage.Focus();
        }


        // =========================================
        // SELECT CHAT
        // =========================================

        private void SelectChat(
            string id)
        {
            for (
                int i = 0;
                i < lstChats.Items.Count;
                i++)
            {
                ConversationInfo info =
                    lstChats.Items[i]
                    as ConversationInfo;


                if (
                    info != null &&
                    info.Id == id)
                {
                    lstChats.SelectedIndex =
                        i;

                    return;
                }
            }
        }


        // =========================================
        // OPEN CHAT
        // =========================================

        private void LstChats_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            ConversationInfo info =
                lstChats.SelectedItem
                as ConversationInfo;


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
                        AddUserMessage(message.content);
                    }
                    else if (message.role == "assistant")
                    {
                        AddBotMessage(message.content);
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

        private void BtnDeleteChat_Click(
            object sender,
            EventArgs e)
        {
            if (_currentChat == null)
                return;


            DialogResult result =
                MessageBox.Show(
                    $"{_currentChat.Title}\n\n\nاین گفتگو حذف شود؟",
                    "حذف گفتگو",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);


            if (
                result !=
                DialogResult.Yes)
            {
                return;
            }


            string id =
                _currentChat.Id;


            _storage.DeleteConversation(
                id);


            _currentChat =
                null;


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

        private async void BtnSend_Click(
            object sender,
            EventArgs e)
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

        private async void TxtMessage_KeyDown(
            object sender,
            KeyEventArgs e)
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


            if (
                string.IsNullOrWhiteSpace(
                    text))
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

            AddUserMessage(
                text);


            // =====================================
            // SAVE USER MESSAGE
            // =====================================

            _currentChat.Messages.Add(
                new ChatMessage
                {
                    role = "user",

                    content = text,

                    date = DateTime.Now
                });


            // =====================================
            // CREATE CHAT TITLE
            // =====================================

            if (
                _currentChat.Messages.Count ==
                1)
            {
                _currentChat.Title =
                    CreateTitle(text);
            }


            _storage.SaveConversation(
                _currentChat);


            // =====================================
            // DISABLE UI
            // =====================================

            btnSend.Enabled =
                false;

            txtMessage.Enabled =
                false;


            //lblStatus.Text =
            //    "● در حال جستجو در اسناد...";


            lblStatus.Text = "● در حال آماده‌سازی پاسخ...";

            lblStatus.ForeColor =
                Color.Gold;

            try
            {
                // =================================
                // RAG
                // =================================

                //string answer = await AskRagAsync(text);
                string answer = await AskRagWithSourceAsync(text);


                // =================================
                // DISPLAY AI MESSAGE
                // =================================

                AddBotMessage(
                    answer);


                // =================================
                // SAVE AI MESSAGE
                // =================================

                _currentChat.Messages.Add(
                    new ChatMessage
                    {
                        role = "assistant",

                        content = answer,

                        date = DateTime.Now
                    });


                _storage.SaveConversation(
                    _currentChat);


                // =================================
                // REFRESH CHAT LIST
                // =================================

                //LoadConversations();


                SelectChat(
                    _currentChat.Id);


                lblStatus.Text =
                    "● آماده";


                lblStatus.ForeColor =
                    Color.LightGreen;
            }
            catch (Exception ex)
            {
                AddBotMessage(
                    "❌ خطا در اجرای RAG:\r\n\r\n" +
                    ex.Message);


                lblStatus.Text =
                    "● خطا";


                lblStatus.ForeColor =
                    Color.Red;
            }
            finally
            {
                // =================================
                // ENABLE UI
                // =================================

                btnSend.Enabled =
                    true;


                txtMessage.Enabled =
                    true;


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


            return text.Substring(
                0,
                30) + "...";
        }


        // =========================================
        // RAG
        // =========================================

        private async Task<string>
            AskRagAsync(
                string question)
        {
            // =====================================
            // VECTOR FILE
            // =====================================

            string vectorFile =
                Path.Combine(
                    Application.StartupPath,
                    "Data",
                    "vectors.json");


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

            OllamaEmbedding embedding =
                new OllamaEmbedding();


            // =====================================
            // VECTOR STORE
            // =====================================

            LocalVectorStore store =
                new LocalVectorStore(
                    vectorFile);


            // =====================================
            // SEMANTIC SEARCH
            // =====================================

            SemanticSearch search =
                new SemanticSearch(
                    embedding,
                    store);


            // =====================================
            // OLLAMA CHAT
            // =====================================

            OllamaChat chat =
                new OllamaChat();


            // =====================================
            // RAG SERVICE
            // =====================================

            RagService rag =
                new RagService(
                    search,
                    chat);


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

            output.AppendLine(
                result.Answer);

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

        private async Task<string> AskRagWithSourceAsync(string question)
        {
            string vectorFile =
                Path.Combine(
                    Application.StartupPath,
                    "Data",
                    "vectors.json");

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

            OllamaEmbedding embedding =
                new OllamaEmbedding();

            // =====================================
            // VECTOR STORE
            // =====================================

            LocalVectorStore store =
                new LocalVectorStore(
                    vectorFile);

            // =====================================
            // SEMANTIC SEARCH
            // =====================================

            SemanticSearch search =
                new SemanticSearch(
                    embedding,
                    store);

            // =====================================
            // اول منابع مرتبط را پیدا کن
            // =====================================

            List<SearchResult> results =
                await search.SearchWithScoreAsync(
                    question,
                    8);

            if (results == null ||
                results.Count == 0)
            {
                return
                    "اطلاعات مرتبطی در اسناد پیدا نشد.";
            }

            // =====================================
            // OLLAMA CHAT
            // =====================================

            OllamaChat chat =
                new OllamaChat();

            // =====================================
            // ساخت Context
            // =====================================

            StringBuilder context =
                new StringBuilder();

            foreach (SearchResult result in results)
            {
                if (result == null ||
                    result.Chunk == null)
                {
                    continue;
                }

                context.AppendLine(
                    "منبع: " +
                    result.Chunk.FileName);

                context.AppendLine(
                    "محتوا:");

                context.AppendLine(
                    result.Chunk.Content);

                context.AppendLine(
                    "-----------------------------");
            }

            // =====================================
            // PROMPT
            // =====================================

            string prompt =
    "بر اساس اطلاعات زیر به سؤال کاربر پاسخ بده.\r\n" +
    "هروقت اسم احسان اومد به جاش بگو آقای مهندس نوذری.\r\n" +
    "فقط بر اساس داکیومنت موجود جواب بده.\r\n" +
    "اگر پاسخ در منابع وجود ندارد، صادقانه بگو اطلاعات کافی وجود ندارد.\r\n" +
    "اگر سؤال نیاز به محاسبه عددی، نسبت، درصد، میانگین، جمع، تفریق، ضرب، تقسیم، نرخ، رشد یا هر نوع عملیات ریاضی دارد، " +
    "عملیات و محاسبات ریاضی را از چپ به راست محاسبه و نمایش بده.\r\n" +
    "محاسبات رو بعد از بدنه اصلی جواب یک خط بعد از بدنه جواب اصلی محاسبه و نمایش بده.\r\n" +
    "اعداد و اطلاعات موردنیاز را از منابع استخراج کن و محاسبه را انجام بده.\r\n" +
    "صرفاً بازگو کردن اعداد موجود در منابع کافی نیست؛ اگر سؤال نیاز به محاسبه دارد، حتماً نتیجه محاسبه را ارائه کن.\r\n" +
    "فرمول محاسبه را نیز حتماً به‌صورت واضح و کوتاه نمایش بده و سپس نتیجه را ارائه کن.\r\n" +
    "اگر اعداد اعشاری هستند، محاسبات را دقیقاً با همان مقادیر اعشاری انجام بده و هیچ‌یک از اعداد را قبل یا حین محاسبه گرد نکن.\r\n" +
    "در صورت وجود اعداد اعشاری، تمام دقت اعشاری موجود در منابع را حفظ کن و فقط در صورتی گردکردن انجام بده که کاربر صراحتاً درخواست کرده باشد.\r\n" +
    "اگر اعداد تقریبی هستند، نتیجه را نیز با در نظر گرفتن تقریبی بودن آن‌ها بیان کن.\r\n" +
    "اگر عددی با عباراتی مانند «بیش از»، «کمتر از»، «حدود»، «تقریباً» یا «حداقل» بیان شده است، این محدودیت را در نتیجه نهایی لحاظ کن.\r\n" +
    "اگر اطلاعات کافی برای انجام محاسبه وجود ندارد، عددی را حدس نزن و بگو اطلاعات کافی برای محاسبه وجود ندارد.\r\n" +
    "اگر واحد اعداد متفاوت است، ابتدا واحدها را یکسان کن و سپس محاسبه را انجام بده.\r\n" +
    "\r\n" +
    "پاسخ را کوتاه، دقیق و فارسی بنویس.\r\n\r\n" +
    "===== منابع =====\r\n" +

    context.ToString() +

    "\r\n===== سؤال =====\r\n" +

    question;

            //string prompt =
            //    "Answer the user's question based on the provided information below.\r\n" +
            //    "Whenever the name 'Ehsaan' appears, replace it with 'Mr. Engineer Nozari'.\r\n" +
            //    "Only use information found in the provided sources.\r\n" +
            //    "If the answer cannot be found in the sources, honestly state that there is not enough information.\r\n" +
            //    "If the question requires numerical operations (such as ratios, percentages, averages, sums, subtractions, multiplications, divisions, rates, or growth), extract the necessary figures from the sources and perform the calculation.\r\n" +
            //    "Simply repeating the figures from the sources is not sufficient; if the question requires a calculation, you must provide the calculated result.\r\n" +
            //    "Clearly and briefly show the calculation formula used, then provide the result.\r\n" +
            //    "If numbers are decimals, perform calculations using the exact decimal values; do not round any numbers before or during the process.\r\n" +
            //    "Maintain the full decimal precision provided in the sources, and only round if the user explicitly requests it.\r\n" +
            //    "If the numbers are approximate, reflect this nature in your response.\r\n" +
            //    "If a number is qualified with terms such as 'more than', 'less than', 'about', 'approximately', or 'at least', include this constraint in the final result.\r\n" +
            //    "If there is insufficient information to perform the calculation, do not guess; state that there is not enough information.\r\n" +
            //    "If the units of the numbers differ, convert them to a common unit before performing the calculation.\r\n" +
            //    "\r\n" +
            //    "Write the answer concisely, accurately, and in Persian.\r\n\r\n" +
            //    "===== Sources =====\r\n" +
            //    context.ToString() +
            //    "\r\n===== Question =====\r\n" +
            //    question;



            // =====================================
            // ASK OLLAMA
            // =====================================

            string answer =
                await chat.GenerateAsync(prompt);

            if (string.IsNullOrWhiteSpace(answer))
            {
                answer =
                    "پاسخی از سیستم دریافت نشد.";
            }

            // =====================================
            // ADD SOURCES
            // =====================================

            StringBuilder finalAnswer =
                new StringBuilder();

            finalAnswer.AppendLine(
                answer.Trim());

            finalAnswer.AppendLine();

            finalAnswer.AppendLine(
                "📚 منابع:");

            // جلوگیری از تکرار نام فایل
            List<string> sourceNames =
                results
                    .Where(x =>
                        x != null &&
                        x.Chunk != null &&
                        !string.IsNullOrWhiteSpace(
                            x.Chunk.FileName))
                    .Select(x =>
                        x.Chunk.FileName)
                    .Distinct()
                    .ToList();

            foreach (string source in sourceNames)
            {
                finalAnswer.AppendLine(
                    "• " + source);
            }

            return finalAnswer.ToString();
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
            List<OllamaMessage>
                messages =
                new List<OllamaMessage>();


            foreach (
                ChatMessage message
                in _currentChat.Messages)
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


            JavaScriptSerializer serializer =
                new JavaScriptSerializer();


            string json =
                serializer.Serialize(
                    request);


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


                string responseJson =
                    await response.Content
                        .ReadAsStringAsync();


                if (
                    !response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        response.StatusCode +
                        "\r\n" +
                        responseJson);
                }


                OllamaResponse result =
                    serializer.Deserialize<
                        OllamaResponse>(
                            responseJson);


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
                int panelWidth = Math.Max(
                    200,
                    flowLayoutPanel1.ClientSize.Width - 30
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
                messageBox.SelectionFont =
                    new Font("Tahoma", 10, FontStyle.Bold);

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

                Button btnCopy = CreateCopyButton(message);
                btnCopy.Location = new Point(10, messagePanel.ClientSize.Height - btnCopy.Height - 5);
                messagePanel.Controls.Add(btnCopy);
                btnCopy.BringToFront();

                Button btnResarch = CreateResearchButton(message);
                btnResarch.Location = new Point(10 + btnCopy.Width, messagePanel.ClientSize.Height - btnResarch.Height - 5);
                messagePanel.Controls.Add(btnResarch);
                btnResarch.BringToFront();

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
            btnCopy.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(230, 240, 250);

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
        // =========================================
        // AI MESSAGE
        // =========================================


        private void AddBotMessage(string message)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => AddBotMessage(message)));
                return;
            }

            flowLayoutPanel1.SuspendLayout();

            try
            {
                int panelWidth = Math.Max(
                    200,
                    flowLayoutPanel1.ClientSize.Width - 30
                );

                Panel messagePanel = new Panel
                {
                    Width = panelWidth,
                    AutoSize = false,
                    BackColor = Color.Honeydew,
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

                // تنظیم ارتفاع پنل متناسب با متن
                messagePanel.Height = messageBox.Height + 20;

                Button btnCopy = CreateCopyButton(message);
                btnCopy.Location = new Point(10, messagePanel.ClientSize.Height - btnCopy.Height - 5);
                messagePanel.Controls.Add(btnCopy);
                btnCopy.BringToFront();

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

        private void LstChats_DoubleClick(
            object sender,
            EventArgs e)
        {
            ConversationInfo info =
                lstChats.SelectedItem
                as ConversationInfo;


            if (info == null)
                return;


            string oldTitle =
                info.Title;


            string newTitle =
                ShowInputDialog(
                    "تغییر نام گفتگو",
                    "نام جدید گفتگو:",
                    oldTitle);


            if (
                string.IsNullOrWhiteSpace(
                    newTitle))
            {
                return;
            }


            newTitle =
                newTitle.Trim();


            ChatConversation chat =
                _storage.LoadConversation(
                    info.Id);


            if (chat == null)
                return;


            chat.Title =
                newTitle;


            _storage.SaveConversation(
                chat);


            if (
                _currentChat != null &&
                _currentChat.Id == chat.Id)
            {
                _currentChat.Title =
                    newTitle;
            }


            LoadConversations();


            SelectChat(
                chat.Id);
        }


        // =========================================
        // INPUT DIALOG
        // =========================================

        private string ShowInputDialog(
            string title,
            string message,
            string defaultValue)
        {
            Form form =
                new Form();


            Label label =
                new Label();


            TextBox textBox =
                new TextBox();


            Button buttonOk =
                new Button();


            Button buttonCancel =
                new Button();


            // =====================================
            // FORM
            // =====================================

            form.Text =
                title;


            form.StartPosition =
                FormStartPosition.CenterParent;


            form.FormBorderStyle =
                FormBorderStyle.FixedDialog;


            form.ClientSize =
                new Size(
                    400,
                    150);


            form.MinimizeBox =
                false;


            form.MaximizeBox =
                false;


            form.ShowInTaskbar =
                false;


            // =====================================
            // LABEL
            // =====================================

            label.Text =
                message;


            label.AutoSize =
                true;


            label.Location =
                new Point(
                    20,
                    20);


            // =====================================
            // TEXTBOX
            // =====================================

            textBox.Text =
                defaultValue;


            textBox.Location =
                new Point(
                    20,
                    50);


            textBox.Width =
                350;


            textBox.RightToLeft =
                RightToLeft.Yes;


            // =====================================
            // OK
            // =====================================

            buttonOk.Text =
                "ذخیره";


            buttonOk.DialogResult =
                DialogResult.OK;


            buttonOk.Location =
                new Point(
                    210,
                    95);


            buttonOk.Width =
                75;


            // =====================================
            // CANCEL
            // =====================================

            buttonCancel.Text =
                "انصراف";


            buttonCancel.DialogResult =
                DialogResult.Cancel;


            buttonCancel.Location =
                new Point(
                    295,
                    95);


            buttonCancel.Width =
                75;


            // =====================================
            // ADD CONTROLS
            // =====================================

            form.Controls.Add(label);

            form.Controls.Add(textBox);

            form.Controls.Add(buttonOk);

            form.Controls.Add(buttonCancel);


            form.AcceptButton =
                buttonOk;


            form.CancelButton =
                buttonCancel;


            textBox.SelectAll();

            textBox.Focus();


            if (
                form.ShowDialog(this) ==
                DialogResult.OK)
            {
                return textBox.Text;
            }


            return null;
        }


        // =========================================
        // PROFESSIONAL CHAT LIST
        // =========================================

        private void LstChats_DrawItem(
            object sender,
            DrawItemEventArgs e)
        {
            if (e.Index < 0)
                return;


            ConversationInfo info =
                lstChats.Items[e.Index]
                as ConversationInfo;


            if (info == null)
                return;


            bool selected =
                (e.State &
                 DrawItemState.Selected)
                == DrawItemState.Selected;


            // =====================================
            // BACKGROUND
            // =====================================

            Color backgroundColor;


            if (selected)
            {
                backgroundColor =
                    Color.FromArgb(
                        225,
                        238,
                        252);
            }
            else
            {
                backgroundColor =
                    Color.FromArgb(
                        245,
                        246,
                        248);
            }


            using (
                SolidBrush background =
                    new SolidBrush(
                        backgroundColor))
            {
                e.Graphics.FillRectangle(
                    background,
                    e.Bounds);
            }


            // =====================================
            // BLUE INDICATOR
            // =====================================

            if (selected)
            {
                using (
                    SolidBrush indicator =
                        new SolidBrush(
                            Color.FromArgb(
                                0,
                                120,
                                215)))
                {
                    e.Graphics.FillRectangle(
                        indicator,
                        e.Bounds.X,
                        e.Bounds.Y,
                        4,
                        e.Bounds.Height);
                }
            }


            // =====================================
            // CHAT ICON
            // =====================================

            string icon =
                "💬";


            using (
                Font iconFont =
                    new Font(
                        "Segoe UI Emoji",
                        14F))
            {
                e.Graphics.DrawString(
                    icon,
                    iconFont,
                    Brushes.Gray,
                    e.Bounds.X + 12,
                    e.Bounds.Y + 14);
            }


            // =====================================
            // TITLE
            // =====================================

            string title =
                info.Title;


            if (
                string.IsNullOrWhiteSpace(
                    title))
            {
                title =
                    "گفتگوی جدید";
            }


            Rectangle textRectangle =
                new Rectangle(
                    e.Bounds.X + 48,
                    e.Bounds.Y + 8,
                    e.Bounds.Width - 58,
                    35);


            Color textColor;


            if (selected)
            {
                textColor =
                    Color.FromArgb(
                        0,
                        80,
                        150);
            }
            else
            {
                textColor =
                    Color.FromArgb(
                        50,
                        50,
                        50);
            }


            using (
                Font titleFont =
                    new Font(
                        "Tahoma",
                        9.5F,
                        FontStyle.Bold))
            using (
                SolidBrush textBrush =
                    new SolidBrush(
                        textColor))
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
                    new Pen(
                        Color.FromArgb(
                            230,
                            231,
                            233)))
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
            OllamaEmbedding embedding =
                new OllamaEmbedding();


            float[] vector =
                await embedding.CreateEmbeddingAsync(
                    "شرکت ما در سال 1395 تأسیس شد.");


            MessageBox.Show(
                "تعداد اعداد Vector: " +
                vector.Length);
        }

        private async Task TestSemanticSearchDetailed()
        {
            string vectorFile =
                Path.Combine(
                    Application.StartupPath,
                    "Data",
                    "vectors.json");

            OllamaEmbedding embedding =
                new OllamaEmbedding();

            LocalVectorStore store =
                new LocalVectorStore(
                    vectorFile);

            SemanticSearch search =
                new SemanticSearch(
                    embedding,
                    store);

            string question =
                "مهرکام پارس چه محصولاتی تولید می کند؟";

            List<SearchResult> results =
                await search.SearchWithScoreAsync(
                    question,
                    100);

            StringBuilder sb =
                new StringBuilder();

            sb.AppendLine(
                "QUESTION:");
            sb.AppendLine(question);
            sb.AppendLine();
            sb.AppendLine(
                "RESULT COUNT: " +
                results.Count);
            sb.AppendLine();

            int index = 1;

            foreach (SearchResult result in results)
            {
                sb.AppendLine(
                    "RESULT #" +
                    index);

                sb.AppendLine(
                    "Score: " +
                    result.Score.ToString("0.000000"));

                sb.AppendLine(
                    "File: " +
                    result.Chunk.FileName);

                sb.AppendLine(
                    "ChunkIndex: " +
                    result.Chunk.ChunkIndex);

                sb.AppendLine();

                sb.AppendLine(
                    result.Chunk.Content);

                sb.AppendLine();
                sb.AppendLine(
                    "================================");

                sb.AppendLine();

                index++;
            }

            MessageBox.Show(
                sb.ToString(),
                "Detailed Semantic Search");
        }


        // =========================================
        // TEST RAG INDEX
        // =========================================

        private async Task TestRag()
        {
            string vectorFile =
                Path.Combine(
                    Application.StartupPath,
                    "Data",
                    "vectors.json");


            OllamaEmbedding embedding =
                new OllamaEmbedding();


            LocalVectorStore store =
                new LocalVectorStore(
                    vectorFile);


            TextChunker chunker =
                new TextChunker(
                    500,
                    100);


            KnowledgeIndexer indexer =
                new KnowledgeIndexer(
                    chunker,
                    embedding,
                    store);


            int count =
                await indexer.IndexFileAsync(
                    @"C:\Test\test.txt");


            MessageBox.Show(
                "تعداد Chunk های ایجاد شده: " +
                count);
        }


        // =========================================
        // TEST SEMANTIC SEARCH
        // =========================================

        private async Task TestSemanticSearch()
        {
            string vectorFile =
                Path.Combine(
                    Application.StartupPath,
                    "Data",
                    "vectors.json");


            OllamaEmbedding embedding =
                new OllamaEmbedding();


            LocalVectorStore store =
                new LocalVectorStore(
                    vectorFile);


            SemanticSearch search =
                new SemanticSearch(
                    embedding,
                    store);


            List<SearchResult> results =
                await search.SearchWithScoreAsync(
                    "زبان برنامه نویسی پروژه چیست؟",
                    3);


            StringBuilder sb =
                new StringBuilder();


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
            string vectorFile =
                Path.Combine(
                    Application.StartupPath,
                    "Data",
                    "vectors.json");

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

                lblStatus.ForeColor =
                    Color.Gold;

                // =========================================
                // FIND ALL TXT FILES
                // =========================================

                string[] files =
                    Directory.GetFiles(
                        sourceDirectory,
                        "*.txt",
                        SearchOption.TopDirectoryOnly);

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
                // DELETE OLD VECTOR FILE
                // =========================================

                if (File.Exists(vectorFile))
                {
                    File.Delete(vectorFile);
                }

                // =========================================
                // CREATE COMPONENTS
                // =========================================

                OllamaEmbedding embedding =
                    new OllamaEmbedding();

                LocalVectorStore store =
                    new LocalVectorStore(
                        vectorFile);

                TextChunker chunker =
                    new TextChunker(
                        1000,
                        150);

                KnowledgeIndexer indexer =
                    new KnowledgeIndexer(
                        chunker,
                        embedding,
                        store);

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

                    // =====================================
                    // INDEX FILE
                    // =====================================

                    int count =
                        await indexer.IndexFileAsync(
                            file);

                    totalChunks += count;
                }

                // =========================================
                // SUCCESS
                // =========================================

                lblStatus.Text =
                    "● آماده";

                lblStatus.ForeColor =
                    Color.LightGreen;

                MessageBox.Show(Owner == null ? this : Owner,
                    "Index کردن با موفقیت انجام شد.\r\n\r\n" +

                    "تعداد فایل‌ها: " +
                    processedFiles +
                    "\r\n" +

                    "تعداد Chunkها: " +
                    totalChunks,

                    "RAG",

                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblStatus.Text =
                    "● خطا";

                lblStatus.ForeColor =
                    Color.Red;

                MessageBox.Show(
                    "خطا در Index کردن فایل‌ها:\r\n\r\n" +
                    ex.Message,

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
    }
}