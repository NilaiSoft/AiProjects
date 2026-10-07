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
    public partial class frmMyDocumentChatbot : Form
    {
        // =========================================
        // FIELDS
        // =========================================

        private HttpClient _httpClient;

        private ChatStorage _storage;

        private ChatConversation _currentChat;


        private const string OllamaUrl =
            "http://127.0.0.1:11434/api/chat";


        private const string Model =
            "llama3.1:8b";


        // =========================================
        // CONSTRUCTOR
        // =========================================

        public frmMyDocumentChatbot()
        {
            InitializeComponent();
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
                    OpenChat(info.Id);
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


            rtbChat.Clear();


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


        private void OpenChat(
            string id)
        {
            ChatConversation chat =
                _storage.LoadConversation(
                    id);


            if (chat == null)
                return;


            _currentChat =
                chat;


            rtbChat.Clear();


            foreach (
                ChatMessage message
                in chat.Messages)
            {
                if (
                    message.role ==
                    "user")
                {
                    AddUserMessage(
                        message.content);
                }
                else if (
                    message.role ==
                    "assistant")
                {
                    AddBotMessage(
                        message.content);
                }
            }


            ScrollToBottom();


            lblStatus.Text =
                "● آماده";


            lblStatus.ForeColor =
                Color.LightGreen;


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
                    "این گفتگو حذف شود؟",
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
            rtbChat.Clear();
            //await TestSemanticSearchDetailed();
            await SendMessageAsync();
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

                await SendMessageAsync();
            }
        }


        // =========================================
        // SEND MESSAGE
        // =========================================

        private async Task SendMessageAsync()
        {
            if (_currentChat == null)
                return;


            string text =
                txtMessage.Text.Trim();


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

                LoadConversations();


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
            #region OldPrompt

            //        string prompt =
            //"بر اساس اطلاعات زیر به سؤال کاربر پاسخ بده.\r\n" +
            //"فقط از اطلاعات موجود در منابع استفاده کن.\r\n" +
            //"اگر پاسخ در منابع وجود ندارد، صادقانه بگو اطلاعات کافی وجود ندارد.\r\n" +
            //"اگر سؤال نیاز به محاسبه عددی، نسبت، درصد، میانگین، جمع، تفریق، ضرب، تقسیم، نرخ، رشد یا هر نوع عملیات ریاضی دارد، " +
            //"اعداد و اطلاعات موردنیاز را از منابع استخراج کن و محاسبه را انجام بده.\r\n" +
            //"صرفاً بازگو کردن اعداد موجود در منابع کافی نیست؛ اگر سؤال نیاز به محاسبه دارد، حتماً نتیجه محاسبه را ارائه کن.\r\n" +
            //"فرمول محاسبه را نیز حتماً به‌صورت واضح و کوتاه نمایش بده و سپس نتیجه را ارائه کن.\r\n" +
            //"اگر اعداد اعشاری هستند، محاسبات را دقیقاً با همان مقادیر اعشاری انجام بده و هیچ‌یک از اعداد را قبل یا حین محاسبه گرد نکن.\r\n" +
            //"در صورت وجود اعداد اعشاری، تمام دقت اعشاری موجود در منابع را حفظ کن و فقط در صورتی گردکردن انجام بده که کاربر صراحتاً درخواست کرده باشد.\r\n" +
            //"اگر اعداد تقریبی هستند، نتیجه را نیز با در نظر گرفتن تقریبی بودن آن‌ها بیان کن.\r\n" +
            //"اگر عددی با عباراتی مانند «بیش از»، «کمتر از»، «حدود»، «تقریباً» یا «حداقل» بیان شده است، این محدودیت را در نتیجه نهایی لحاظ کن.\r\n" +
            //"اگر اطلاعات کافی برای انجام محاسبه وجود ندارد، عددی را حدس نزن و بگو اطلاعات کافی برای محاسبه وجود ندارد.\r\n" +
            //"اگر واحد اعداد متفاوت است، ابتدا واحدها را یکسان کن و سپس محاسبه را انجام بده.\r\n" +
            //"\r\n" +
            //"پاسخ را کوتاه، دقیق و فارسی بنویس.\r\n\r\n" +
            //"===== منابع =====\r\n" +

            //context.ToString() +

            //"\r\n===== سؤال =====\r\n" +

            //question;
            #endregion

            string prompt =
            "به سؤال کاربر فقط بر اساس منابع پاسخ بده.\r\n" +
            "فقط یک پاسخ نهایی تولید کن.\r\n" +
            "سؤال کاربر را تکرار نکن.\r\n" +
            "سؤال جدید، سؤال مخالف، سؤال مشابه یا سؤال پیشنهادی تولید نکن.\r\n" +
            "فقط به همان سؤالی که بعد از بخش «سؤال» آمده پاسخ بده.\r\n" +
            "متن منابع را بازنویسی نکن؛ فقط اطلاعات لازم برای پاسخ را استفاده کن.\r\n" +
            "اگر پاسخ در منابع وجود ندارد، فقط بگو: اطلاعات کافی در منابع وجود ندارد.\r\n" +
            "\r\n" +

            "قوانین محاسبه:\r\n" +
            "اگر سؤال نیاز به محاسبه دارد، اعداد و شرایط موردنیاز را از منابع پیدا کن و محاسبه را انجام بده.\r\n" +
            "نتیجه محاسبه را حتماً ارائه کن.\r\n" +
            "اگر سؤال می‌گوید «چقدر بیشتر» یا «چقدر کمتر»، اختلاف عددی را محاسبه کن.\r\n" +
            "اگر سؤال می‌گوید «چند درصد بیشتر» یا «چند درصد کمتر»، درصد تغییر را محاسبه کن.\r\n" +
            "«چقدر بیشتر» و «چند درصد بیشتر» یکسان نیستند.\r\n" +
            "اگر سؤال درباره درصد افزایش است، فرمول درصد افزایش این است: ((مقدار جدید - مقدار قدیم) / مقدار قدیم) × 100\r\n" +
            "اگر سؤال درباره درصد کاهش است، فرمول درصد کاهش این است: ((مقدار قدیم - مقدار جدید) / مقدار قدیم) × 100\r\n" +
            "برای محاسبه درصد، ابتدا اختلاف دو مقدار را محاسبه کن، سپس اختلاف را بر مقدار مبنا تقسیم کن و در 100 ضرب کن.\r\n" +
            "\r\n" +

            "قوانین شرایط و نرخ‌ها:\r\n" +
            "اگر سؤال شامل تخفیف، مالیات، کارمزد، نرخ، درصد، پاداش یا هر قانون شرطی است، ابتدا تمام شرایط مرتبط را از منابع پیدا کن.\r\n" +
            "قبل از محاسبه، مقدار یا شرایط سؤال را با شرایط موجود در منابع مقایسه کن.\r\n" +
            "اگر چند شرط یا چند نرخ در منابع وجود دارد، هر شرط را بررسی کن و فقط شرطی را انتخاب کن که مقدار سؤال واقعاً آن شرط را برآورده می‌کند.\r\n" +
            "شرطی را فقط به دلیل نزدیک بودن مقدار انتخاب نکن.\r\n" +
            "شرایط را از خودت تغییر نده و نرخ جدید ایجاد نکن.\r\n" +
            "اگر یک شرط دارای حداقل، حداکثر، بیشتر از، کمتر از، برابر با یا بازه مشخصی است، دقیقاً همان محدودیت را رعایت کن.\r\n" +
            "اگر چند نرخ وجود دارد، نرخ اشتباه را با نرخ دیگری جایگزین نکن.\r\n" +
            "ابتدا نرخ یا شرط صحیح را از منابع تعیین کن، سپس محاسبه را انجام بده.\r\n" +
            "مثلاً اگر منابع گفته باشند مبلغ بیشتر از 500,000,000 شامل تخفیف 8 درصد است و مبلغ سؤال 750,000,000 باشد، باید نرخ 8 درصد را انتخاب کنی.\r\n" +
            "در این مثال، ابتدا 8 درصد را از منابع انتخاب کن، سپس تخفیف را محاسبه کن و در نهایت مبلغ پس از تخفیف را محاسبه کن.\r\n" +
            "\r\n" +

            "قوانین بررسی محاسبات:\r\n" +
            "قبل از اعلام نتیجه محاسبه، نتیجه ریاضی را یک بار مجدداً بررسی کن.\r\n" +
            "نتیجه درصدی را از روی حدس یا تخمین ذهنی اعلام نکن.\r\n" +
            "اگر نتیجه دارای اعشار است، حداقل دو رقم اعشار را حفظ کن.\r\n" +
            "مثلاً اگر حاصل محاسبه 58.967391 درصد است، نتیجه را 58.97% نمایش بده.\r\n" +
            "اعداد را قبل از محاسبه گرد نکن.\r\n" +
            "در هیچ مرحله‌ای از محاسبه مقدار اعداد را تغییر نده.\r\n" +
            "اگر اطلاعات برای محاسبه کافی نیست، حدس نزن.\r\n" +
            "\r\n" +

            "قوانین نمایش عدد:\r\n" +
            "اعداد را با ارقام انگلیسی 0 تا 9 نمایش بده.\r\n" +
            "برای هزارگان از ویرگول انگلیسی ASCII استفاده کن.\r\n" +
            "نمونه: 1\u002C000 و 25\u002C000 و 1\u002C250\u002C000\r\n" +
            "درصد را با علامت % نمایش بده.\r\n" +
            "\r\n" +

            "قوانین پاسخ نهایی:\r\n" +
            "پاسخ کوتاه و مستقیم باشد.\r\n" +
            "اگر محاسبه انجام شد، ابتدا نتیجه و سپس فرمول کوتاه را بنویس.\r\n" +
            "اگر سؤال شامل تخفیف یا یک قانون شرطی است، ابتدا نرخ یا شرط اعمال‌شده را مشخص کن و سپس نتیجه را ارائه بده.\r\n" +
            "از نام‌گذاری متغیرهای انگلیسی خودداری کن.\r\n" +
            "هیچ متن اضافه‌ای خارج از پاسخ سؤال ننویس.\r\n" +
            "پاسخ را به زبان فارسی بنویس.\r\n" +
            "\r\n" +

            "===== منابع =====\r\n" +
            context.ToString() +
            "\r\n===== سؤال =====\r\n" +
            question +
            "\r\n===== پایان =====\r\n" +
            "اکنون فقط پاسخ نهایی سؤال را بنویس.";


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

        private void AddUserMessage(
            string message)
        {
            rtbChat.SelectionStart =
                rtbChat.TextLength;


            rtbChat.SelectionColor =
                Color.DodgerBlue;


            rtbChat.SelectionFont =
                new Font(
                    "Tahoma",
                    10,
                    FontStyle.Bold);


            rtbChat.AppendText(
                "شما:\r\n");


            rtbChat.SelectionColor =
                Color.Black;


            rtbChat.SelectionFont =
                new Font(
                    "Tahoma",
                    10);


            rtbChat.AppendText(
                message);


            rtbChat.AppendText(
                "\r\n\r\n");


            ScrollToBottom();
        }


        // =========================================
        // AI MESSAGE
        // =========================================

        private void AddBotMessage(
            string message)
        {
            rtbChat.SelectionStart =
                rtbChat.TextLength;


            rtbChat.SelectionColor =
                Color.ForestGreen;


            rtbChat.SelectionFont =
                new Font(
                    "Tahoma",
                    10,
                    FontStyle.Bold);


            rtbChat.AppendText(
                "🤖 AI:\r\n");


            rtbChat.SelectionColor =
                Color.Black;


            rtbChat.SelectionFont =
                new Font(
                    "Tahoma",
                    10);


            rtbChat.AppendText(
                message);


            rtbChat.AppendText(
                "\r\n\r\n");


            ScrollToBottom();
        }


        // =========================================
        // SCROLL TO BOTTOM
        // =========================================

        private void ScrollToBottom()
        {
            rtbChat.SelectionStart =
                rtbChat.TextLength;


            rtbChat.ScrollToCaret();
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

                MessageBox.Show(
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