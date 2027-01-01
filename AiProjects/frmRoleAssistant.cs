using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace AiProjects
{
    /// <summary>
    /// General chat (no documents) in which the bot plays a role. Based on frmAiChatbot,
    /// with the look of frmMyDocumentChatbot_New. The roles come from the SystemPrompts table.
    /// </summary>
    public partial class frmRoleAssistant : Form
    {
        private const string OllamaUrl = "http://127.0.0.1:11434/api/chat";

        private const string Model = "llama3.1:8b";

        // Only the latest messages are sent, so a long chat does not push the role out of the context.
        private const int MaxHistoryMessages = 30;

        private readonly HttpClient _httpClient = new HttpClient { Timeout = TimeSpan.FromMinutes(10) };

        private readonly ChatStorage _storage = new ChatStorage("aiRoleChat");

        private ChatConversation _currentChat;

        private ChatWheelMessageFilter _chatWheelFilter;

        private bool _loadingRoles;

        private bool _busy;

        // While an old question is sent again, the chat stays on its new answer instead of the end.
        private Control _scrollTarget;

        public frmRoleAssistant()
        {
            InitializeComponent();
            ApplyVisualPolish();
            ApplyTheme(LlmSettings.Load().DarkTheme);
            LoadModelSwitcher();
            LoadRoles(null);

            _chatWheelFilter = new ChatWheelMessageFilter(flowLayoutPanel1);
            Application.AddMessageFilter(_chatWheelFilter);
            FormClosed += (s, e) =>
            {
                Application.RemoveMessageFilter(_chatWheelFilter);
                _httpClient.Dispose();
            };
            flowLayoutPanel1.ClientSizeChanged += (s, e) => ResizeCards();

            ControlHelper.AttachContextMenuToAllTextBoxes(this);

            LoadConversations();

            if (lstChats.Items.Count == 0)
                CreateNewChat();
            else
                lstChats.SelectedIndex = 0;
        }

        // =========================================
        // ROLES
        // =========================================

        private RolePrompt SelectedRole
        {
            get { return cmbRole.SelectedItem as RolePrompt; }
        }

        private void LoadRoles(string selectName)
        {
            _loadingRoles = true;

            try
            {
                cmbRole.Items.Clear();

                PromptStore.EnsureSchema();

                foreach (RolePrompt role in PromptStore.LoadRoles())
                    cmbRole.Items.Add(role);

                SelectRole(selectName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطا در خواندن نقش‌ها:\r\n" + ex.Message, "نقش ربات",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _loadingRoles = false;
            }

            ShowRole();
        }

        // Selects the named role; when it is unknown, the default role (first in the list).
        private void SelectRole(string name)
        {
            if (cmbRole.Items.Count == 0) return;

            int index = 0;

            for (int i = 0; i < cmbRole.Items.Count; i++)
            {
                var role = (RolePrompt)cmbRole.Items[i];

                if (name != null ? role.Name == name : role.IsDefault)
                {
                    index = i;
                    break;
                }
            }

            cmbRole.SelectedIndex = index;
        }

        private void ShowRole()
        {
            RolePrompt role = SelectedRole;

            if (role == null)
            {
                lblRoleHint.Text = "نقشی تعریف نشده است.";
                lblTitle.Text = "دستیار نقش‌آفرین";
                return;
            }

            lblRoleHint.Text = role.Text.Replace("\r", " ").Replace("\n", " ");
            lblTitle.Text = role.Icon + "  دستیار نقش‌آفرین — " + role.Name;
            btnSend.Text = "ارسال " + role.Icon;
        }

        private void CmbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loadingRoles) return;

            ShowRole();

            RolePrompt role = SelectedRole;

            if (role == null || _currentChat == null) return;

            _currentChat.RoleName = role.Name;
            _storage.SaveConversation(_currentChat);

            if (_currentChat.Messages.Count == 0)
                ShowChat();

            txtMessage.Focus();
        }

        private void BtnManageRoles_Click(object sender, EventArgs e)
        {
            using (var editor = new frmSystemPromptEditor())
            {
                editor.StartPosition = FormStartPosition.CenterParent;
                editor.ShowDialog(this);
            }

            LoadRoles(_currentChat == null ? null : _currentChat.RoleName);

            if (_currentChat != null && _currentChat.Messages.Count == 0)
                ShowChat();
        }

        // =========================================
        // CONVERSATIONS
        // =========================================

        private void LoadConversations()
        {
            lstChats.Items.Clear();

            foreach (ConversationInfo chat in _storage.GetConversations())
                lstChats.Items.Add(chat);
        }

        private void SelectChat(string id)
        {
            for (int i = 0; i < lstChats.Items.Count; i++)
            {
                var info = lstChats.Items[i] as ConversationInfo;

                if (info != null && info.Id == id)
                {
                    lstChats.SelectedIndex = i;
                    return;
                }
            }
        }

        private void BtnNewChat_Click(object sender, EventArgs e)
        {
            CreateNewChat();
        }

        private void CreateNewChat()
        {
            ChatConversation chat = _storage.CreateConversation("گفتگوی جدید");

            // A new chat keeps the role that is selected now.
            if (SelectedRole != null)
            {
                chat.RoleName = SelectedRole.Name;
                _storage.SaveConversation(chat);
            }

            LoadConversations();
            SelectChat(chat.Id);
            txtMessage.Clear();
            txtMessage.Focus();
        }

        private void LstChats_SelectedIndexChanged(object sender, EventArgs e)
        {
            var info = lstChats.SelectedItem as ConversationInfo;

            if (info == null || _busy) return;

            ChatConversation chat = _storage.LoadConversation(info.Id);

            if (chat == null) return;

            _currentChat = chat;

            _loadingRoles = true;
            SelectRole(chat.RoleName);
            _loadingRoles = false;

            ShowRole();
            ShowChat();
        }

        private void BtnDeleteChat_Click(object sender, EventArgs e)
        {
            if (_currentChat == null) return;

            if (MessageBox.Show("این گفتگو حذف شود؟", "حذف گفتگو",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            _storage.DeleteConversation(_currentChat.Id);
            _currentChat = null;

            LoadConversations();

            if (lstChats.Items.Count > 0)
                lstChats.SelectedIndex = 0;
            else
                CreateNewChat();
        }

        private void LstChats_DoubleClick(object sender, EventArgs e)
        {
            if (_currentChat == null || _busy) return;

            string title = ShowInputDialog("تغییر نام گفتگو", "نام جدید گفتگو:", _currentChat.Title);

            if (string.IsNullOrWhiteSpace(title)) return;

            _currentChat.Title = title.Trim();
            _storage.SaveConversation(_currentChat);

            string id = _currentChat.Id;
            LoadConversations();
            SelectChat(id);
        }

        // Read again from the database, so a prompt edited meanwhile is used as it is now.
        private RolePrompt ReadSelectedRole()
        {
            try
            {
                string selected = SelectedRole == null ? null : SelectedRole.Name;
                RolePrompt role = PromptStore.LoadRoles().FirstOrDefault(r => r.Name == selected);

                if (role == null)
                {
                    MessageBox.Show("ابتدا نقش ربات را انتخاب کنید.", "نقش ربات",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                return role;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "نقش ربات", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        // =========================================
        // SEND
        // =========================================

        private async void BtnSend_Click(object sender, EventArgs e)
        {
            await SendMessageAsync();
        }

        private void TxtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            // Shift+Enter keeps the normal new line of the text box.
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                btnSend.PerformClick();
            }
        }

        private async Task SendMessageAsync()
        {
            if (_currentChat == null || _busy) return;

            string text = txtMessage.Text.Trim();

            if (text.Length == 0) return;

            RolePrompt role = ReadSelectedRole();

            if (role == null) return;

            ChatConversation chat = _currentChat;

            txtMessage.Clear();

            if (chat.Messages.Count == 0)
            {
                while (flowLayoutPanel1.Controls.Count > 0) // remove the welcome card
                    flowLayoutPanel1.Controls[0].Dispose();
                chat.Title = text.Length <= 30 ? text : text.Substring(0, 30) + "...";
            }

            chat.RoleName = role.Name;
            var question = new ChatMessage { role = "user", content = text, date = DateTime.Now };
            chat.Messages.Add(question);
            _storage.SaveConversation(chat);
            AddUserCard(question);

            SetBusy(true);
            lblStatus.Text = "● در حال پاسخ در نقش «" + role.Name + "»...";
            lblStatus.ForeColor = Color.Gold;

            Panel card = AddCard(role.Icon + " " + role.Name, "...", false);

            try
            {
                string answer = await AskModelAsync(chat.Messages, role, card);

                if (IsDisposed) return;

                chat.Messages.Add(new ChatMessage
                {
                    role = "assistant",
                    content = answer,
                    date = DateTime.Now,
                    RoleName = role.Name
                });
                _storage.SaveConversation(chat);

                SetCardText(card, role.Icon + " " + role.Name, answer);
                AddCopyButton(card, answer);

                lblStatus.Text = "● آماده";
                lblStatus.ForeColor = Color.LightGreen;
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;

                SetCardText(card, "خطا", "❌ خطا در ارتباط با مدل:\r\n\r\n" + ex.Message);
                lblStatus.Text = "● خطا";
                lblStatus.ForeColor = Color.Red;
            }
            finally
            {
                if (!IsDisposed)
                {
                    LoadConversations();
                    SelectChat(chat.Id); // still busy: the chat on screen is not rebuilt
                    SetBusy(false);
                    ScrollChatToBottom();
                    txtMessage.Focus();
                }
            }
        }

        // The answer of this question is made again and replaces the old one
        // (like "send again" in frmMyDocumentChatbot_New). The selected role is used.
        private async Task RegenerateAnswerAsync(ChatMessage question, Panel questionCard)
        {
            if (_currentChat == null || _busy) return;

            ChatConversation chat = _currentChat;
            int messageIndex = chat.Messages.IndexOf(question);
            int cardIndex = flowLayoutPanel1.Controls.IndexOf(questionCard);

            if (messageIndex < 0 || cardIndex < 0) return;

            RolePrompt role = ReadSelectedRole();

            if (role == null) return;

            // The old answer leaves the screen but is kept until the new one is ready.
            // Only question cards carry their message in Tag.
            var oldCards = flowLayoutPanel1.Controls.Cast<Control>()
                .Skip(cardIndex + 1)
                .TakeWhile(c => !(c.Tag is ChatMessage))
                .ToList();

            SetBusy(true);
            lblStatus.Text = "● در حال دریافت پاسخ جدید در نقش «" + role.Name + "»...";
            lblStatus.ForeColor = Color.Gold;

            foreach (Control c in oldCards)
                flowLayoutPanel1.Controls.Remove(c);

            Panel card = AddCard(role.Icon + " " + role.Name, "...", false);
            flowLayoutPanel1.Controls.SetChildIndex(card, cardIndex + 1);
            _scrollTarget = card;
            ScrollChatToBottom();

            try
            {
                // The model sees the history only up to this question.
                string answer = await AskModelAsync(
                    chat.Messages.GetRange(0, messageIndex + 1), role, card);

                if (IsDisposed) return;

                var reply = new ChatMessage
                {
                    role = "assistant",
                    content = answer,
                    date = DateTime.Now,
                    RoleName = role.Name
                };

                if (messageIndex + 1 < chat.Messages.Count &&
                    chat.Messages[messageIndex + 1].role == "assistant")
                    chat.Messages[messageIndex + 1] = reply;
                else
                    chat.Messages.Insert(messageIndex + 1, reply);

                chat.RoleName = role.Name;
                _storage.SaveConversation(chat);

                foreach (Control c in oldCards)
                    c.Dispose();

                SetCardText(card, role.Icon + " " + role.Name, answer);
                AddCopyButton(card, answer);

                lblStatus.Text = "● آماده";
                lblStatus.ForeColor = Color.LightGreen;
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;

                // The old answer comes back; the error is shown after it.
                card.Dispose();
                int index = cardIndex + 1;

                foreach (Control c in oldCards)
                {
                    flowLayoutPanel1.Controls.Add(c);
                    flowLayoutPanel1.Controls.SetChildIndex(c, index++);
                }

                Panel error = AddCard("خطا", "❌ خطا در دریافت پاسخ جدید:\r\n\r\n" + ex.Message, false);
                flowLayoutPanel1.Controls.SetChildIndex(error, index);
                _scrollTarget = error;

                lblStatus.Text = "● خطا";
                lblStatus.ForeColor = Color.Red;
            }
            finally
            {
                if (!IsDisposed)
                {
                    LoadConversations();
                    SelectChat(chat.Id); // still busy: the chat on screen is not rebuilt
                    SetBusy(false);
                    ScrollChatToBottom();
                    _scrollTarget = null;
                    txtMessage.Focus();
                }
            }
        }

        private void SetBusy(bool busy)
        {
            _busy = busy;

            foreach (Control c in new Control[]
                     { btnSend, txtMessage, cmbRole, lstChats, btnNewChat, btnDeleteChat,
                       btnManageRoles, btnLlmSettings })
                c.Enabled = !busy;
        }

        // =========================================
        // MODEL
        // =========================================

        private async Task<string> AskModelAsync(List<ChatMessage> conversation, RolePrompt role, Panel card)
        {
            var messages = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("system", role.Text)
            };

            var history = conversation
                .Where(m => m != null && !string.IsNullOrWhiteSpace(m.content))
                .ToList();

            messages.AddRange(history
                .Skip(Math.Max(0, history.Count - MaxHistoryMessages))
                .Select(m => new KeyValuePair<string, string>(m.role, m.content)));

            LlmSettings settings = LlmSettings.Load();
            LlmModelEntry model = settings.GetActive();

            if (model == null)
                return await AskOllamaAsync(messages);

            if (!settings.StreamAnswer)
                return await LlmChatClient.ChatAsync(model, messages, 300);

            var live = new StringBuilder();
            DateTime lastShown = DateTime.MinValue;

            LlmStreamResult result = await LlmChatClient.ChatStreamAsync(
                model, messages, 600, false,
                delta =>
                {
                    live.Append(delta);

                    // A few screen updates per second keep the form smooth.
                    if (IsDisposed || (DateTime.UtcNow - lastShown).TotalMilliseconds < 100) return;

                    lastShown = DateTime.UtcNow;
                    SetCardText(card, role.Icon + " " + role.Name, live.ToString());
                    ScrollChatToBottom();
                });

            return string.IsNullOrWhiteSpace(result.Text) ? "پاسخی دریافت نشد." : result.Text;
        }

        // Used when no model is set in the model settings form (same as frmAiChatbot).
        private async Task<string> AskOllamaAsync(List<KeyValuePair<string, string>> messages)
        {
            var request = new OllamaRequest
            {
                model = Model,
                stream = false,
                messages = messages
                    .Select(m => new OllamaMessage { role = m.Key, content = m.Value })
                    .ToList()
            };

            var serializer = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };

            using (var content = new StringContent(
                serializer.Serialize(request), Encoding.UTF8, "application/json"))
            using (HttpResponseMessage response = await _httpClient.PostAsync(OllamaUrl, content))
            {
                string json = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                    throw new Exception(response.StatusCode + "\r\n" + json);

                OllamaResponse result = serializer.Deserialize<OllamaResponse>(json);

                return result == null || result.message == null
                    ? "پاسخی دریافت نشد."
                    : result.message.content;
            }
        }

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

                cmbActiveModel.Enabled = cmbActiveModel.Items.Count > 0;

                if (cmbActiveModel.Items.Count == 0)
                    cmbActiveModel.Items.Add("Ollama (پیش‌فرض)");

                cmbActiveModel.SelectedIndex = Math.Max(0,
                    active == null ? 0 : saved.Models.FindIndex(m => m.Id == active.Id));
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
            var chosen = cmbActiveModel.SelectedItem as LlmModelEntry;

            if (_loadingModels || chosen == null) return;

            try
            {
                LlmSettings.SaveActiveId(chosen.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "تغییر مدل", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLlmSettings_Click(object sender, EventArgs e)
        {
            using (var form = new frmLlmSettings())
                form.ShowDialog(this);

            LoadModelSwitcher();

            bool dark = LlmSettings.Load().DarkTheme;

            if (dark != ThemeIsDark)
            {
                ApplyTheme(dark);
                ShowChat();
            }
        }

        // =========================================
        // MESSAGE CARDS
        // =========================================

        private void ShowChat()
        {
            flowLayoutPanel1.SuspendLayout();

            try
            {
                while (flowLayoutPanel1.Controls.Count > 0)
                    flowLayoutPanel1.Controls[0].Dispose();

                if (_currentChat == null) return;

                if (_currentChat.Messages.Count == 0 && SelectedRole != null)
                {
                    AddCard(SelectedRole.Icon + " " + SelectedRole.Name,
                        "سلام! من در این گفتگو در نقش «" + SelectedRole.Name + "» پاسخ می‌دهم.\r\n" +
                        "برای تغییر نقش، از فهرست «نقش ربات» پایین صفحه استفاده کنید.", false);
                }

                foreach (ChatMessage message in _currentChat.Messages)
                {
                    if (message.role == "user")
                    {
                        AddUserCard(message);
                    }
                    else if (message.role == "assistant")
                    {
                        string name = message.RoleName ?? "AI";
                        AddCopyButton(
                            AddCard(RolePrompt.IconFor(message.RoleName) + " " + name, message.content, false),
                            message.content);
                    }
                }
            }
            finally
            {
                flowLayoutPanel1.ResumeLayout(true);
                ScrollChatToBottom();
            }
        }

        private Panel AddCard(string header, string text, bool isUser)
        {
            var card = new Panel
            {
                BackColor = isUser ? ThemeUserBubble : ThemeBotBubble,
                Margin = new Padding(5, 5, 5, 10)
            };
            StyleCard(card, isUser ? ThemeUserBar : ThemeBotBar);

            var box = new RichTextBox
            {
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                DetectUrls = true,
                ScrollBars = RichTextBoxScrollBars.None,
                BackColor = card.BackColor,
                RightToLeft = RightToLeft.Yes,
                Font = new Font("Tahoma", 10),
                Location = new Point(10, 10),
                Tag = isUser
            };

            // The box reports the real height of its wrapped text.
            box.ContentsResized += (s, e) =>
            {
                //box.Height = Math.Max(30, e.NewRectangle.Height + 6);
                card.Height = box.Height + 52;
            };

            card.Controls.Add(box);
            flowLayoutPanel1.Controls.Add(card);

            LayoutCard(card);
            SetCardText(card, header, text);
            ScrollChatToBottom();

            return card;
        }

        private void SetCardText(Panel card, string header, string text)
        {
            if (card.IsDisposed) return;

            var box = card.Controls.OfType<RichTextBox>().First();

            box.Clear();
            box.SelectionColor = (bool)box.Tag ? ThemeAccentText : ThemeBotAccent;
            box.SelectionFont = new Font("Tahoma", 10, FontStyle.Bold);
            box.AppendText(header + ":\r\n");
            box.SelectionColor = ThemeText;
            box.SelectionFont = new Font("Tahoma", 10);
            box.AppendText(text ?? string.Empty);

            LayoutCard(card);
        }

        private void LayoutCard(Panel card)
        {
            var box = card.Controls.OfType<RichTextBox>().First();

            // Room for the vertical scroll bar is always kept, so no horizontal bar appears with it.
            card.Width = Math.Max(200,
                flowLayoutPanel1.Width - SystemInformation.VerticalScrollBarWidth - 30);
            box.Width = card.Width - 20;

            // First estimate; ContentsResized corrects it once the box has a handle.
            box.Height = Math.Max(30, TextRenderer.MeasureText(
                box.Text + " ", box.Font, new Size(box.Width, 100000),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl).Height + 10);
            card.Height = box.Height + 52;

            if (box.IsHandleCreated && box.TextLength > 0)
            {
                Point end = box.GetPositionFromCharIndex(box.TextLength - 1);
                box.Height = Math.Max(30, end.Y + box.Font.Height + 8);
                card.Height = box.Height + 52;
            }
        }

        // A question card: copy + send again.
        private void AddUserCard(ChatMessage question)
        {
            Panel card = AddCard("شما", question.content, true);
            card.Tag = question;
            AddCopyButton(card, question.content);

            var button = new Button
            {
                Text = "🔃",
                Width = 35,
                Height = 30,
                BackColor = ThemeSurface,
                ForeColor = ThemeMuted,
                Font = new Font("Segoe UI Emoji", 11),
                TabStop = false,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            StyleActionButton(button, "ارسال دوباره و جایگزینی پاسخ");
            button.Location = new Point(10 + button.Width + 4, card.Height - button.Height - 5);
            button.Click += async (s, e) => await RegenerateAnswerAsync(question, card);

            card.Controls.Add(button);
            button.BringToFront();
        }

        private void AddCopyButton(Panel card, string text)
        {
            var button = new Button
            {
                Text = "📋",
                Width = 35,
                Height = 30,
                BackColor = ThemeSurface,
                ForeColor = ThemeMuted,
                Font = new Font("Segoe UI Emoji", 11),
                TabStop = false,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            StyleActionButton(button, "کپی متن");
            button.Location = new Point(10, card.Height - button.Height - 5);
            button.Click += (s, e) =>
            {
                try
                {
                    if (!string.IsNullOrEmpty(text)) Clipboard.SetText(text);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("خطا در کپی متن:\r\n" + ex.Message);
                }
            };

            card.Controls.Add(button);
            button.BringToFront();
        }

        private void ResizeCards()
        {
            flowLayoutPanel1.SuspendLayout();

            foreach (Panel card in flowLayoutPanel1.Controls.OfType<Panel>())
            {
                LayoutCard(card);
                card.Invalidate();
            }

            flowLayoutPanel1.ResumeLayout(true);
        }

        private void ScrollChatToBottom()
        {
            if (flowLayoutPanel1.IsDisposed || !flowLayoutPanel1.IsHandleCreated) return;

            Control target = _scrollTarget; // read now: the field is cleared before this runs

            flowLayoutPanel1.BeginInvoke(new Action(() =>
            {
                if (flowLayoutPanel1.IsDisposed) return;

                int count = flowLayoutPanel1.Controls.Count;

                if (count == 0) return;

                flowLayoutPanel1.PerformLayout();

                if (target != null && !target.IsDisposed)
                {
                    flowLayoutPanel1.ScrollControlIntoView(target);
                    return;
                }

                int max = flowLayoutPanel1.VerticalScroll.Maximum
                        - flowLayoutPanel1.VerticalScroll.LargeChange + 1;

                flowLayoutPanel1.VerticalScroll.Value =
                    Math.Max(flowLayoutPanel1.VerticalScroll.Minimum, max);

                flowLayoutPanel1.PerformLayout();
            }));
        }

        // =========================================
        // CHAT LIST
        // =========================================

        private void LstChats_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            var info = lstChats.Items[e.Index] as ConversationInfo;

            if (info == null) return;

            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            using (var background = new SolidBrush(selected ? ThemeSelected : ThemeSidebar))
                e.Graphics.FillRectangle(background, e.Bounds);

            if (selected)
            {
                using (var bar = new SolidBrush(ThemeAccentText))
                    e.Graphics.FillRectangle(bar, e.Bounds.Right - 4, e.Bounds.Y, 4, e.Bounds.Height);
            }

            using (var line = new Pen(ThemeSideLine))
                e.Graphics.DrawLine(line, e.Bounds.X + 12, e.Bounds.Bottom - 1,
                    e.Bounds.Right - 12, e.Bounds.Bottom - 1);

            const TextFormatFlags flags =
                TextFormatFlags.Right | TextFormatFlags.RightToLeft |
                TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine;

            using (var titleFont = new Font("Tahoma", 9.75F, FontStyle.Bold))
                TextRenderer.DrawText(e.Graphics, info.Title ?? "گفتگوی جدید", titleFont,
                    new Rectangle(e.Bounds.X + 18, e.Bounds.Y + 8, e.Bounds.Width - 36, 24),
                    ThemeSideText, flags);

            using (var subFont = new Font("Tahoma", 8.25F))
                TextRenderer.DrawText(e.Graphics,
                    info.UpdatedAt.ToString("yyyy-MM-dd   HH:mm", System.Globalization.CultureInfo.InvariantCulture),
                    subFont,
                    new Rectangle(e.Bounds.X + 18, e.Bounds.Y + 32, e.Bounds.Width - 36, 18),
                    ThemeSideSub, flags);
        }

        private string ShowInputDialog(string title, string message, string defaultValue)
        {
            using (var form = new Form
            {
                Text = title,
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                ClientSize = new Size(400, 150),
                MinimizeBox = false,
                MaximizeBox = false,
                ShowInTaskbar = false
            })
            {
                var label = new Label { Text = message, AutoSize = true, Location = new Point(20, 20) };
                var textBox = new TextBox
                {
                    Text = defaultValue,
                    Location = new Point(20, 50),
                    Width = 350,
                    RightToLeft = RightToLeft.Yes
                };
                var ok = new Button
                {
                    Text = "ذخیره",
                    DialogResult = DialogResult.OK,
                    Location = new Point(210, 95),
                    Width = 75
                };
                var cancel = new Button
                {
                    Text = "انصراف",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(295, 95),
                    Width = 75
                };

                form.Controls.AddRange(new Control[] { label, textBox, ok, cancel });
                form.AcceptButton = ok;
                form.CancelButton = cancel;

                return form.ShowDialog(this) == DialogResult.OK ? textBox.Text : null;
            }
        }
    }
}
