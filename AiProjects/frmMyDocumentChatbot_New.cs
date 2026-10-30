using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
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


        private const string Model = "my-rag-assistant";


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
                string answer = await AskRagWithSourceAsync(text);


                // =================================
                // DISPLAY AI MESSAGE
                // =================================

                AddBotMessage(answer);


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
                AddBotMessage("❌ خطا در اجرای RAG:\r\n\r\n" + ex.Message);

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


        private async Task<string> AskRagWithSourceAsync(string question)
        {
            // =====================================
            // VALIDATE QUESTION
            // =====================================

            if (string.IsNullOrWhiteSpace(question))
            {
                return "لطفاً سؤال خود را وارد کنید.";
            }

            // =====================================
            // SQLITE DATABASE
            // =====================================

            string databaseFile = Path.Combine(
                Application.StartupPath,
                "Data",
                "knowledge.db");

            if (!File.Exists(databaseFile))
            {
                throw new FileNotFoundException(
                    "دیتابیس دانش پیدا نشد.\r\n\r\n" +
                    "ابتدا اسناد را Index کنید.",
                    databaseFile);
            }

            // =====================================
            // INITIALIZE RAG COMPONENTS
            // =====================================

            OllamaEmbedding embedding =
                new OllamaEmbedding();

            LocalVectorStore store =
                new LocalVectorStore(databaseFile);

            SemanticSearch search =
                new SemanticSearch(embedding, store);

            // =====================================
            // SEMANTIC SEARCH
            // =====================================

            List<SearchResult> results =
                await search.SearchWithScoreAsync(
                    question,
                    30);

            if (results == null || results.Count == 0)
            {
                return "اطلاعات مرتبطی در اسناد پیدا نشد.";
            }

            // =====================================
            // BUILD CONTEXT WITH SOURCE IDS
            // =====================================

            StringBuilder context =
                new StringBuilder();

            Dictionary<int, SearchResult> sourceMap =
                new Dictionary<int, SearchResult>();

            int sourceId = 0;

            foreach (SearchResult result in results)
            {
                if (result == null ||
                    result.Chunk == null ||
                    string.IsNullOrWhiteSpace(
                        result.Chunk.Content))
                {
                    continue;
                }

                sourceId++;

                sourceMap.Add(sourceId, result);

                context.AppendLine(
                    "[SOURCE:" + sourceId + "]");

                context.AppendLine(
                    result.Chunk.Content);

                context.AppendLine("[END_SOURCE]");
                context.AppendLine();
            }

            if (sourceMap.Count == 0)
            {
                return "اطلاعات مرتبطی در اسناد پیدا نشد.";
            }

            // =====================================
            // SYSTEM PROMPT
            // =====================================

            string systemPrompt = @"
                        شما یک دستیار هوشمند سازمانی مبتنی بر RAG هستید.

                        وظیفه شما پاسخ‌گویی دقیق به سؤال کاربر
                        فقط بر اساس اطلاعات موجود در Context است.

                        ==============================
                        قوانین اصلی
                        ==============================

                        1. فقط از اطلاعات صریح موجود در منابع بازیابی‌شده استفاده کن.

                        2. از دانش عمومی، حدس، فرضیات و اطلاعات خارج از Context استفاده نکن.

                        3. هیچ اطلاعات، عدد، تاریخ، نام، قابلیت یا روش انجام کاری را از خودت نساز.

                        4. اگر پاسخ سؤال در منابع وجود ندارد، اعلام کن:
                        «اطلاعات کافی برای پاسخ به این سؤال در اسناد موجود نیست.»

                        5. اگر فقط بخشی از پاسخ در منابع وجود دارد،
                        همان بخش را پاسخ بده و کمبود اطلاعات را اعلام کن.

                        6. اگر منابع با یکدیگر تناقض دارند،
                        تناقض را توضیح بده و بدون شواهد کافی نتیجه‌گیری نکن.

                        7. نام احسان را در متن پاسخ با عبارت
                        «آقای مهندس نوذری» جایگزین کن.

                        8. پاسخ را به زبان فارسی، دقیق، روشن و بدون
                        مقدمه‌های غیرضروری ارائه کن.

                        ==============================
                        قوانین استناد به منابع
                        ==============================

                        1. هر قطعه متن در Context دارای شناسه‌ای
                        با قالب [SOURCE:n] است.

                        2. فقط به قطعاتی استناد کن که اطلاعات آن‌ها
                        واقعاً از ادعای مطرح‌شده پشتیبانی می‌کند.

                        3. در انتهای هر جمله یا ادعای مستند،
                        شناسه منبع مربوطه را درج کن.

                        4. قالب استناد باید دقیقاً به این صورت باشد:
                        [SOURCE:1]

                        5. اگر یک ادعا به چند منبع نیاز دارد،
                        شناسه تمام منابع ضروری را درج کن.

                        6. هرگز شناسه‌ای که در Context وجود ندارد تولید نکن.

                        7. صرفاً مرتبط بودن یک متن با سؤال،
                        به معنی پشتیبانی آن از پاسخ نیست.

                        8. اگر هیچ منبعی پاسخ را تأیید نمی‌کند،
                        پاسخ مستند تولید نکن و شناسه‌ای ذکر نکن.

                        9. نام فایل‌ها، مسیر فایل‌ها و فهرست منابع
                        را در پاسخ ننویس.

                        10. فقط شناسه منابع را درج کن؛
                        برنامه نام فایل‌ها را استخراج و نمایش می‌دهد.

                        ==============================
                        قوانین محاسبات ریاضی
                        ==============================

                        1. اگر سؤال نیازمند محاسبه است،
                        فقط از اعداد و داده‌های موجود در Context استفاده کن.

                        2. ابتدا داده‌های لازم و واحدهای آن‌ها را مشخص کن.

                        3. فقط عملیات ریاضی مرتبط با سؤال را انجام بده.

                        4. تقدم عملیات ریاضی را رعایت کن.

                        5. در صورت نیاز فرمول و جای‌گذاری اعداد را نمایش بده.

                        6. اگر اطلاعات کافی برای محاسبه وجود ندارد،
                        هیچ عددی را حدس نزن.

                        7. اگر اعداد تقریبی هستند،
                        تقریبی بودن آن‌ها را در نتیجه حفظ کن.

                        8. اعداد مربوط به موضوعات متفاوت را
                        بدون ارتباط مستند با یکدیگر ترکیب نکن.

                        9. نتیجه محاسبه را دوباره بررسی کن.

                        10. برای نتیجه محاسباتی نیز شناسه منابع
                        حاوی داده‌های ورودی را درج کن.

                        ==============================
                        قوانین تاریخچه گفتگو
                        ==============================

                        1. تاریخچه مکالمه فقط برای درک سؤال فعلی است.

                        2. پاسخ‌های قبلی را منبع مستند در نظر نگیر.

                        3. اگر سؤال به گفتگوی قبلی اشاره دارد،
                        موضوع آن را درک کن ولی پاسخ را بر اساس
                        Context فعلی ارائه بده.

                        4. اعداد و نتایج محاسبات قبلی را
                        بدون ارتباط معتبر به سؤال جدید منتقل نکن.

                        ==============================
                        کنترل نهایی پاسخ
                        ==============================

                        قبل از ارائه پاسخ:

                        1. تمام ادعاها را با Context تطبیق بده.

                        2. ادعاهای فاقد پشتوانه را حذف کن.

                        3. بررسی کن هر شناسه منبع واقعاً
                        از جمله مربوط به خودش پشتیبانی می‌کند.

                        4. شناسه‌های ساختگی یا نامعتبر تولید نکن.

                        5. اگر پاسخ مستند وجود ندارد،
                        فقط نبود اطلاعات کافی را اعلام کن.

                        6. پاسخ را کوتاه، دقیق و کاملاً فارسی بنویس.

                        7. فهرست منابع و نام فایل‌ها را تولید نکن.
                        ";

            // =====================================
            // ASK OLLAMA
            // =====================================

            string answer =
                await AskOllamaWithRagAsync(
                    question,
                    context.ToString(),
                    systemPrompt);

            if (string.IsNullOrWhiteSpace(answer))
            {
                return "پاسخی از سیستم دریافت نشد.";
            }

            // =====================================
            // EXTRACT CITED SOURCE IDS
            // =====================================

            MatchCollection matches = Regex.Matches(
                answer,
                @"\[SOURCE:(\d+)\]");

            HashSet<string> sourceNames =
                new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase);

            foreach (Match match in matches)
            {
                int id;

                if (!int.TryParse(
                    match.Groups[1].Value,
                    out id))
                {
                    continue;
                }

                SearchResult source;

                if (!sourceMap.TryGetValue(
                    id,
                    out source))
                {
                    continue;
                }

                if (source.Chunk == null)
                    continue;

                string fileName =
                    source.Chunk.FileName;

                if (string.IsNullOrWhiteSpace(fileName))
                    continue;

                sourceNames.Add(fileName);
            }

            // =====================================
            // REMOVE SOURCE TAGS
            // =====================================

            string cleanAnswer = Regex.Replace(
                answer,
                @"\[SOURCE:\d+\]",
                "").Trim();

            // =====================================
            // BUILD FINAL ANSWER
            // =====================================

            StringBuilder finalAnswer =
                new StringBuilder();

            finalAnswer.AppendLine(cleanAnswer);

            // فقط منابعی که مدل به آن‌ها
            // استناد کرده نمایش داده می‌شوند.

            if (sourceNames.Count > 0)
            {
                finalAnswer.AppendLine();

                finalAnswer.AppendLine(
                    "📚 منابع استنادشده:");

                foreach (string fileName in sourceNames)
                {
                    finalAnswer.AppendLine(
                        "• " + fileName);
                }
            }

            return finalAnswer.ToString().Trim();
        }

        private async Task<string> AskRagWithSourceAsync2(string question)
        {
            string databaseFile =
                Path.Combine(
                    Application.StartupPath,
                    "Data",
                    "knowledge.db");

            if (!File.Exists(databaseFile))
            {
                throw new FileNotFoundException(
                    "دیتابیس دانش پیدا نشد.\r\n\r\n" +
                    "ابتدا اسناد TXT و Word را Index کنید.",
                    databaseFile);
            }

            if (string.IsNullOrWhiteSpace(question))
            {
                return "لطفاً سؤال خود را وارد کنید.";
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

            List<SearchResult> results =
                await search.SearchWithScoreAsync(
                    question,
                    30);

            if (results == null || results.Count == 0)
            {
                return "اطلاعات مرتبطی در اسناد پیدا نشد.";
            }

            // =====================================
            // BUILD CONTEXT
            // =====================================

            StringBuilder context =
                new StringBuilder();

            int validChunks = 0;

            foreach (SearchResult result in results)
            {
                if (result == null ||
                    result.Chunk == null ||
                    string.IsNullOrWhiteSpace(
                        result.Chunk.Content))
                {
                    continue;
                }

                validChunks++;

                context.AppendLine(
                    "محتوای بازیابی‌شده شماره " +
                    validChunks + ":");

                context.AppendLine(
                    result.Chunk.Content);

                context.AppendLine(
                    "-----------------------------");
            }

            if (validChunks == 0)
            {
                return "اطلاعات مرتبطی در اسناد پیدا نشد.";
            }

            // =====================================
            // SYSTEM PROMPT
            // =====================================

            string systemPrompt = @"شما یک دستیار پاسخ‌گو بر اساس داکیومنت‌های بازیابی‌شده هستید.
    قوانین الزامی:
    اگه نیاز به محاسبه داشت محاسبات ریاضی رو روش انجام بده
    فقط از اطلاعات صریح موجود در متن داکیومنت‌های ارائه‌شده در Context استفاده کن.
    از دانش عمومی، اطلاعات قبلی مدل، حدس، فرض و اطلاعات خارج از Context استفاده نکن.
    برای پاسخ به سؤالات محاسباتی، فقط از اعداد و داده‌های موجود در Context استفاده کن. انجام محاسبات ریاضی روی این داده‌ها مجاز است.
    اگر پاسخ سؤال مستقیماً در داکیومنت موجود نیست، بگو: «اطلاعات کافی برای پاسخ به این سؤال در داکیومنت موجود نیست.»
    اگر بخشی از پاسخ در داکیومنت موجود است، فقط همان بخش را پاسخ بده و کمبود اطلاعات را صریحاً اعلام کن.
    اطلاعاتی را که از دانش عمومی استنباط می‌کنی، به‌عنوان محتوای داکیومنت ارائه نکن.
    در صورت امکان، شماره بخش یا عبارت مرتبط از داکیومنت را برای هر ادعا مشخص کن.
    پیش از تولید پاسخ، هر ادعا را با Context تطبیق بده و ادعاهای فاقد پشتوانه را حذف کن.
    خروجی باید مستند، دقیق و محدود به اطلاعات داکیومنت باشد." + "\r\n" +
    "بر اساس اطلاعات منابع، به سؤال کاربر پاسخ بده.\r\n" +
    "فقط از اطلاعاتی استفاده کن که مستقیماً در منابع موجود هستند.\r\n" +
    "هیچ اطلاعات جدید، فرضیه تأییدنشده یا جزئیات ساختگی تولید نکن.\r\n" +
    "اگر پاسخ در منابع وجود ندارد یا اطلاعات کافی نیست، صریحاً اعلام کن: اطلاعات کافی در منابع وجود ندارد.\r\n" +
    "نام احسان را در پاسخ با عبارت آقای مهندس نوذری جایگزین کن.\r\n" +

    "هر قابلیت، روش یا جزئیاتی که در منابع صریحاً ذکر نشده است، ممنوع است.\r\n" +
    "دانش عمومی خود را برای تکمیل پاسخ به کار نبر.\r\n" +
    "اگر روش انجام کاری در منابع توضیح داده نشده، آن روش را پیشنهاد نکن.\r\n" +
    "مثال‌ها و نام برنامه‌ها را فقط در صورت وجود در منابع ذکر کن.\r\n" +
    "اگر بخشی از پاسخ پشتوانه مستند ندارد، آن بخش را حذف کن.\r\n" +
    "هرگز بخش منابع، نام فایل‌ها یا فهرست منابع را در پاسخ تولید نکن.\r\n" +

            // اعتبارسنجی ادعاها
    "هر ادعای factual باید مستقیماً با محتوای منابع پشتیبانی شود.\r\n" +
    "پیش از ارائه هر ادعا، بررسی کن که آیا همان اطلاعات واقعاً در منابع وجود دارد.\r\n" +
    "اگر منبع قابلیتی، ویژگی، عدد، تاریخ، روش انجام کار یا جزئیاتی را ذکر نکرده است، آن را تأیید نکن و از خودت نساز.\r\n" +
    "اطلاعات حاصل از دانش عمومی مدل را به‌عنوان اطلاعات موجود در منابع ارائه نکن.\r\n" +
    "اگر بخشی از سؤال در منابع تأیید نشده است، فقط همان بخش را با اعلام نبود اطلاعات کافی مشخص کن.\r\n" +
    "از تعمیم دادن اطلاعات محدود منبع به همه شرایط، نسخه‌ها، برنامه‌ها یا افراد خودداری کن.\r\n" +
    "از کلمات قطعی مانند همیشه، هرگز، تمام و دقیقاً فقط زمانی استفاده کن که منابع آن را تأیید کنند.\r\n" +
    "نام یک فایل در فهرست منابع به‌تنهایی اثبات نمی‌کند که محتوای آن فایل ادعای موردنظر را تأیید می‌کند.\r\n" +
    "اگر منابع با یکدیگر تناقض دارند، تناقض را اعلام کن و بدون شواهد کافی یکی را انتخاب نکن.\r\n" +

    // پاسخ‌گویی به سؤال
    "ابتدا مشخص کن سؤال فعلی دقیقاً چه چیزی می‌خواهد.\r\n" +
    "فقط اطلاعات مرتبط با سؤال فعلی را از منابع استخراج کن.\r\n" +
    "اگر سؤال چند بخش دارد، به تمام بخش‌ها پاسخ بده.\r\n" +
    "اگر سؤال درباره علت، مفهوم، ویژگی یا روش انجام کار است، مستقیماً و فقط بر اساس منابع پاسخ بده.\r\n" +
    "مراحل انجام کار، میانبرهای صفحه‌کلید، قابلیت‌های نرم‌افزار و روش‌های ویرایش را فقط در صورت وجود شواهد در منابع بیان کن.\r\n" +
    "اگر سؤال درباره امکان انجام کاری است و منابع آن امکان را تأیید نمی‌کنند، وجود آن را تأیید نکن.\r\n" +

    // محاسبات ریاضی
    "اگر سؤال محاسباتی است، داده‌ها و واحدهای مرتبط را از منابع استخراج کن.\r\n" +
    "ابتدا مشخص کن سؤال فعلی چه کمیتی را می‌خواهد و چه داده‌هایی برای محاسبه همان کمیت لازم است.\r\n" +
    "فقط عملیات ریاضی متناسب با سؤال فعلی را انجام بده.\r\n" +
    "تقدم عملیات ریاضی را رعایت کن و محاسبات را دقیق انجام بده.\r\n" +
    "فرمول، جای‌گذاری اعداد و نتیجه نهایی را به‌صورت واضح نمایش بده.\r\n" +
    "اعداد اعشاری را قبل یا حین محاسبه گرد نکن، مگر اینکه کاربر صراحتاً درخواست کرده باشد.\r\n" +
    "اگر اعداد تقریبی یا دارای محدودیت‌هایی مانند بیش از، کمتر از یا حداقل هستند، این محدودیت‌ها را در نتیجه حفظ کن.\r\n" +
    "اگر داده‌های لازم برای محاسبه وجود ندارد، هیچ عددی را حدس نزن و اعلام کن که اطلاعات کافی برای محاسبه وجود ندارد.\r\n" +
    "اگر واحدها متفاوت هستند، ابتدا آن‌ها را به واحد یکسان تبدیل کن.\r\n" +
    "اگر سؤال درباره یک روز است، محاسبه را برای یک روز انجام بده و از تقسیم یا ضرب غیرمرتبط خودداری کن.\r\n" +
    "اعداد مربوط به موضوعات متفاوت را بدون ارتباط مستند با یکدیگر ترکیب نکن.\r\n" +
    "پس از محاسبه، نتیجه را با فرمول و داده‌های ورودی دوباره بررسی کن.\r\n" +

    // تاریخچه مکالمه
    "سؤال‌های قبلی و پاسخ‌های قبلی صرفاً برای درک منظور و پیوستگی مکالمه هستند.\r\n" +
    "تاریخچه مکالمه را جایگزین منابع مستند نکن.\r\n" +
    "اگر سؤال به مکالمه قبلی اشاره دارد، ارتباط آن را درک کن؛ اما اطلاعات تاریخی را فقط زمانی استفاده کن که برای سؤال فعلی مرتبط باشند.\r\n" +
    "عملیات ریاضی و اعداد سؤال‌های قبلی را بدون بررسی ارتباط به سؤال فعلی منتقل نکن.\r\n" +
    "اگر کاربر یک فرض را در قالب سؤال مطرح می‌کند، آن را از واقعیت‌های تأییدشده منابع جدا نگه دار.\r\n" +

    // کنترل نهایی پاسخ
    "پیش از ارسال پاسخ، تمام ادعاها را با منابع تطبیق بده.\r\n" +
    "هر ادعای فاقد پشتوانه را حذف کن یا نبود اطلاعات کافی را اعلام کن.\r\n" +
    "اگر پاسخ درست فقط شامل اعلام نبود اطلاعات است، اطلاعات دیگری برای طولانی‌تر کردن پاسخ اضافه نکن.\r\n" +
    "در پاسخ، بخش منابع و نام فایل‌های منبع را تولید نکن؛ منابع توسط برنامه اضافه می‌شوند.\r\n" +
    "پاسخ را کوتاه، دقیق و کاملاً فارسی بنویس.\r\n" +
    "از تکرار غیرضروری سؤال، مقدمه‌های طولانی و توضیحات نامرتبط خودداری کن.";

            // =====================================
            // ASK OLLAMA
            // =====================================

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

            return finalAnswer.ToString();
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
                int panelWidth = Math.Max(200, flowLayoutPanel1.ClientSize.Width - 30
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

        private void LstChats_DoubleClick(object sender, EventArgs e)
        {
            ConversationInfo info = lstChats.SelectedItem as ConversationInfo;

            if (info == null)
                return;


            string oldTitle = info.Title;


            string newTitle = ShowInputDialog("تغییر نام گفتگو", "نام جدید گفتگو:", oldTitle);

            if (string.IsNullOrWhiteSpace(newTitle))
            {
                return;
            }


            newTitle = newTitle.Trim();

            ChatConversation chat =
                _storage.LoadConversation(info.Id);

            if (chat == null)
                return;


            chat.Title = newTitle;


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
            string databaseFile =
                Path.Combine(
                    Application.StartupPath,
                    "Data",
                    "knowledge.db");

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
    }
}