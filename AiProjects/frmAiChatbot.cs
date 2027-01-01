using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace AiProjects
{
    public partial class frmAiChatbot : Form
    {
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

        public frmAiChatbot()
        {
            InitializeComponent();


            _httpClient =
                new HttpClient();

            _httpClient.Timeout =
                TimeSpan.FromMinutes(10);


            _storage =
                new ChatStorage("aiChat");


            LoadConversations();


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


            SelectChat(chat.Id);


            rtbChat.Clear();


            txtMessage.Clear();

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
            ChatConversation chat =
                _storage.LoadConversation(id);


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

            txtMessage.Focus();
        }


        // =========================================
        // DELETE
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
                lstChats.SelectedIndex = 0;
            }
            else
            {
                CreateNewChat();
            }
        }


        // =========================================
        // SEND
        // =========================================

        private async void BtnSend_Click(
            object sender,
            EventArgs e)
        {
            await SendMessageAsync();
        }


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


            txtMessage.Clear();


            AddUserMessage(text);


            // ==========================
            // Save User Message
            // ==========================

            _currentChat.Messages.Add(
                new ChatMessage
                {
                    role = "user",

                    content = text,

                    date = DateTime.Now
                });


            // اولین پیام = عنوان چت

            if (
                _currentChat.Messages.Count ==
                1)
            {
                _currentChat.Title =
                    CreateTitle(text);
            }


            _storage.SaveConversation(
                _currentChat);


            btnSend.Enabled =
                false;

            txtMessage.Enabled =
                false;


            lblStatus.Text =
                "● در حال پاسخ...";

            lblStatus.ForeColor =
                Color.Gold;


            try
            {
                string answer =
                    await AskOllamaAsync();


                AddBotMessage(answer);


                // ==========================
                // Save AI Message
                // ==========================

                _currentChat.Messages.Add(
                    new ChatMessage
                    {
                        role = "assistant",

                        content = answer,

                        date = DateTime.Now
                    });


                _storage.SaveConversation(
                    _currentChat);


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
                    "❌ خطا در ارتباط با Ollama:\r\n\r\n" +
                    ex.Message);


                lblStatus.Text =
                    "● خطا";

                lblStatus.ForeColor =
                    Color.Red;
            }
            finally
            {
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
        // OLLAMA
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
                "🤖 Ai:\r\n");
            //"🤖 Ollama:\r\n");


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
        // SCROLL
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


            if (string.IsNullOrWhiteSpace(newTitle))
                return;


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
        // INPUT BOX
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


            label.Text =
                message;


            label.AutoSize =
                true;


            label.Location =
                new Point(
                    20,
                    20);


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
            // LEFT BLUE INDICATOR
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

            string icon = "💬";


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


            if (string.IsNullOrWhiteSpace(title))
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
    }
}
