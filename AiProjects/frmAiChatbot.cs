using System;
using System.Collections.Generic;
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
        // ==============================
        // Controls
        // ==============================

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblStatus;

        private RichTextBox rtbChat;

        private Panel pnlBottom;
        private TextBox txtMessage;
        private Button btnSend;

        // ==============================
        // Ollama
        // ==============================

        private readonly HttpClient _httpClient;

        private const string OllamaUrl =
            "http://127.0.0.1:11434/api/chat";

        private const string Model =
            "llama3.1:8b";

        // Chat History
        private readonly List<OllamaMessage> _messages =
            new List<OllamaMessage>();


        // ==============================
        // Constructor
        // ==============================

        public frmAiChatbot()
        {
            InitializeComponent();

            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromMinutes(10);

            CreateDesign();
        }

        // ==============================
        // Design
        // ==============================

        private void CreateDesign()
        {
            // ------------------------------
            // Form
            // ------------------------------

            this.Text = "Ollama ChatBot";

            this.StartPosition =
                FormStartPosition.CenterScreen;

            this.Size =
                new Size(900, 650);

            this.MinimumSize =
                new Size(700, 500);

            this.BackColor =
                Color.White;

            this.Font =
                new Font("Tahoma", 10);


            // ------------------------------
            // Header
            // ------------------------------

            pnlHeader = new Panel();

            pnlHeader.Dock =
                DockStyle.Top;

            pnlHeader.Height =
                65;

            pnlHeader.BackColor =
                Color.FromArgb(32, 33, 36);


            // ------------------------------
            // Title
            // ------------------------------

            lblTitle = new Label();

            lblTitle.Text =
                "🤖  Ollama ChatBot";

            lblTitle.ForeColor =
                Color.White;

            lblTitle.Font =
                new Font(
                    "Tahoma",
                    14,
                    FontStyle.Bold);

            lblTitle.AutoSize =
                true;

            lblTitle.Location =
                new Point(20, 12);


            // ------------------------------
            // Status
            // ------------------------------

            lblStatus = new Label();

            lblStatus.Text =
                "● آماده";

            lblStatus.ForeColor =
                Color.LightGreen;

            lblStatus.Font =
                new Font(
                    "Tahoma",
                    9);

            lblStatus.AutoSize =
                true;

            lblStatus.Location =
                new Point(22, 39);


            pnlHeader.Controls.Add(
                lblTitle);

            pnlHeader.Controls.Add(
                lblStatus);


            // ------------------------------
            // Chat
            // ------------------------------

            rtbChat = new RichTextBox();

            rtbChat.Dock =
                DockStyle.Fill;

            rtbChat.ReadOnly =
                true;

            rtbChat.BorderStyle =
                BorderStyle.None;

            rtbChat.BackColor =
                Color.FromArgb(
                    248,
                    249,
                    250);

            rtbChat.Font =
                new Font(
                    "Tahoma",
                    10);

            rtbChat.Padding =
                new Padding(20);


            // ------------------------------
            // Bottom Panel
            // ------------------------------

            pnlBottom = new Panel();

            pnlBottom.Dock =
                DockStyle.Bottom;

            pnlBottom.Height =
                75;

            pnlBottom.BackColor =
                Color.White;

            pnlBottom.Padding =
                new Padding(
                    15,
                    12,
                    15,
                    12);


            // ------------------------------
            // Message TextBox
            // ------------------------------

            txtMessage = new TextBox();

            txtMessage.Multiline =
                true;

            txtMessage.Font =
                new Font(
                    "Tahoma",
                    10);

            txtMessage.BorderStyle =
                BorderStyle.FixedSingle;

            txtMessage.Dock =
                DockStyle.Fill;

            txtMessage.Height =
                45;


            // ------------------------------
            // Send Button
            // ------------------------------

            btnSend = new Button();

            btnSend.Text =
                "ارسال";

            btnSend.Font =
                new Font(
                    "Tahoma",
                    10,
                    FontStyle.Bold);

            btnSend.ForeColor =
                Color.White;

            btnSend.BackColor =
                Color.FromArgb(
                    0,
                    120,
                    215);

            btnSend.FlatStyle =
                FlatStyle.Flat;

            btnSend.FlatAppearance.BorderSize =
                0;

            btnSend.Width =
                100;

            btnSend.Dock =
                DockStyle.Right;

            btnSend.Cursor =
                Cursors.Hand;


            // ------------------------------
            // Add Controls
            // ------------------------------

            pnlBottom.Controls.Add(
                txtMessage);

            pnlBottom.Controls.Add(
                btnSend);


            this.Controls.Add(
                rtbChat);

            this.Controls.Add(
                pnlBottom);

            this.Controls.Add(
                pnlHeader);


            // ------------------------------
            // Events
            // ------------------------------

            btnSend.Click +=
                BtnSend_Click;

            txtMessage.KeyDown +=
                TxtMessage_KeyDown;

            this.Load +=
                Form1_Load;
        }

        // ==============================
        // Form Load
        // ==============================

        private void Form1_Load(
            object sender,
            EventArgs e)
        {
            AddBotMessage(
                "سلام 👋\r\n" +
                "من دستیار هوش مصنوعی شما هستم.\r\n" +
                "چه کمکی از دستم برمیاد؟");

            txtMessage.Focus();
        }


        // ==============================
        // Send Button
        // ==============================

        private async void BtnSend_Click(
            object sender,
            EventArgs e)
        {
            await SendMessageAsync();
        }


        // ==============================
        // Enter Key
        // ==============================

        private async void TxtMessage_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                await SendMessageAsync();
            }
        }


        // ==============================
        // Send Message
        // ==============================

        private async Task SendMessageAsync()
        {
            string message =
                txtMessage.Text.Trim();

            if (string.IsNullOrWhiteSpace(message))
                return;


            // User message
            AddUserMessage(message);

            txtMessage.Clear();


            // Add history
            _messages.Add(
                new OllamaMessage
                {
                    role = "user",
                    content = message
                });


            // Disable UI
            btnSend.Enabled = false;

            txtMessage.Enabled = false;


            lblStatus.Text =
                "● در حال پاسخ...";

            lblStatus.ForeColor =
                Color.Gold;


            try
            {
                string answer =
                    await AskOllamaAsync();


                AddBotMessage(answer);


                // Save answer
                _messages.Add(
                    new OllamaMessage
                    {
                        role = "assistant",
                        content = answer
                    });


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
                btnSend.Enabled = true;

                txtMessage.Enabled = true;

                txtMessage.Focus();
            }
        }


        // ==============================
        // Ask Ollama
        // ==============================

        private async Task<string> AskOllamaAsync()
        {
            var request =
                new OllamaRequest
                {
                    model = Model,

                    messages = _messages,

                    stream = false
                };


            JavaScriptSerializer serializer =
                new JavaScriptSerializer();


            string json =
                serializer.Serialize(request);


            using (var content =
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


                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception(
                        response.StatusCode +
                        "\r\n" +
                        responseJson);
                }


                var result =
                    serializer.Deserialize<OllamaResponse>(
                        responseJson);


                if (result == null ||
                    result.message == null)
                {
                    return "پاسخی دریافت نشد.";
                }


                return result.message.content;
            }
        }


        // ==============================
        // User Message UI
        // ==============================

        private void AddUserMessage(
            string message)
        {
            rtbChat.SelectionStart =
                rtbChat.TextLength;


            rtbChat.SelectionColor =
                Color.FromArgb(
                    0,
                    100,
                    200);


            rtbChat.SelectionFont =
                new Font(
                    "Tahoma",
                    10,
                    FontStyle.Bold);


            rtbChat.AppendText(
                "شما\r\n");


            rtbChat.SelectionColor =
                Color.FromArgb(
                    40,
                    40,
                    40);


            rtbChat.SelectionFont =
                new Font(
                    "Tahoma",
                    10,
                    FontStyle.Regular);


            rtbChat.AppendText(
                message);


            rtbChat.AppendText(
                "\r\n\r\n");


            ScrollToBottom();
        }


        // ==============================
        // Bot Message UI
        // ==============================

        private void AddBotMessage(
            string message)
        {
            rtbChat.SelectionStart =
                rtbChat.TextLength;


            rtbChat.SelectionColor =
                Color.FromArgb(
                    20,
                    140,
                    80);


            rtbChat.SelectionFont =
                new Font(
                    "Tahoma",
                    10,
                    FontStyle.Bold);


            rtbChat.AppendText(
                "🤖 Ollama\r\n");


            rtbChat.SelectionColor =
                Color.FromArgb(
                    40,
                    40,
                    40);


            rtbChat.SelectionFont =
                new Font(
                    "Tahoma",
                    10,
                    FontStyle.Regular);


            rtbChat.AppendText(
                message);


            rtbChat.AppendText(
                "\r\n\r\n");


            ScrollToBottom();
        }


        // ==============================
        // Scroll
        // ==============================

        private void ScrollToBottom()
        {
            rtbChat.SelectionStart =
                rtbChat.TextLength;

            rtbChat.ScrollToCaret();
        }
    }


    // ==========================================
    // Ollama Request
    // ==========================================

    public class OllamaRequest
    {
        public string model { get; set; }

        public List<OllamaMessage> messages { get; set; }

        public bool stream { get; set; }
    }


    // ==========================================
    // Message
    // ==========================================

    public class OllamaMessage
    {
        public string role { get; set; }

        public string content { get; set; }
    }


    // ==========================================
    // Ollama Response
    // ==========================================

    public class OllamaResponse
    {
        public string model { get; set; }

        public OllamaMessage message { get; set; }

        public bool done { get; set; }
    }
}