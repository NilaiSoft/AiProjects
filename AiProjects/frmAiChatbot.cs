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
        // Ollama
        // ==============================

        private readonly HttpClient _httpClient;
        private ChatMemory _chatMemory;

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

            _httpClient.Timeout =
                TimeSpan.FromMinutes(10);

            _chatMemory =
                new ChatMemory();

            LoadChatHistory();
        }

        private void LoadChatHistory()
        {
            List<OllamaMessage> savedMessages =
                _chatMemory.Load();

            _messages.Clear();

            foreach (OllamaMessage message in savedMessages)
            {
                _messages.Add(message);

                if (message.role == "user")
                {
                    AddUserMessage(message.content);
                }
                else if (message.role == "assistant")
                {
                    AddBotMessage(message.content);
                }
            }

            ScrollToBottom();
        }


        // ==============================
        // Form Load
        // ==============================

        private void frmAiChatbot_Load(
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

            txtMessage.Clear();

            // نمایش پیام کاربر
            AddUserMessage(message);

            // ذخیره در حافظه
            _messages.Add(
                new OllamaMessage
                {
                    role = "user",
                    content = message
                });

            _chatMemory.Save(_messages);

            btnSend.Enabled = false;
            txtMessage.Enabled = false;

            lblStatus.Text =
                "● در حال پاسخ...";

            try
            {
                string answer =
                    await AskOllamaAsync();

                // نمایش پاسخ
                AddBotMessage(answer);

                // ذخیره پاسخ
                _messages.Add(
                    new OllamaMessage
                    {
                        role = "assistant",
                        content = answer
                    });

                _chatMemory.Save(_messages);

                lblStatus.Text =
                    "● آماده";
            }
            catch (Exception ex)
            {
                AddBotMessage(
                    "خطا:\r\n" + ex.Message);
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
                "🤖 Ai\r\n");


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