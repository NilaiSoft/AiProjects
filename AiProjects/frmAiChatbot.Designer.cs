using System.Drawing;
using System.Windows.Forms;

namespace AiProjects
{
    partial class frmAiChatbot
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlHeader;
        private Label lblTitle;
        private Label lblStatus;

        private Panel pnlSidebar;
        private Label lblChats;
        private Button btnNewChat;
        private Button btnDeleteChat;
        private ListBox lstChats;

        private Panel pnlChat;
        private RichTextBox rtbChat;

        private Panel pnlBottom;
        private TextBox txtMessage;
        private Button btnSend;


        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }


        private void InitializeComponent()
        {
            this.components =
                new System.ComponentModel.Container();


            // ==========================================
            // FORM
            // ==========================================

            this.SuspendLayout();

            this.Text =
                "AI ChatBot";

            this.StartPosition =
                FormStartPosition.CenterScreen;

            this.ClientSize =
                new Size(1100, 700);

            this.MinimumSize =
                new Size(850, 550);

            this.BackColor =
                Color.White;

            this.Font =
                new Font(
                    "Tahoma",
                    9F);


            // ==========================================
            // HEADER
            // ==========================================

            this.pnlHeader =
                new Panel();

            this.pnlHeader.Dock =
                DockStyle.Top;

            this.pnlHeader.Height =
                65;

            this.pnlHeader.BackColor =
                Color.FromArgb(
                    32,
                    33,
                    36);


            // TITLE

            this.lblTitle =
                new Label();

            this.lblTitle.AutoSize =
                true;

            this.lblTitle.Text =
                "🤖  AI ChatBot";

            this.lblTitle.ForeColor =
                Color.White;

            this.lblTitle.Font =
                new Font(
                    "Tahoma",
                    14F,
                    FontStyle.Bold);

            this.lblTitle.Location =
                new Point(
                    20,
                    10);


            // STATUS

            this.lblStatus =
                new Label();

            this.lblStatus.AutoSize =
                true;

            this.lblStatus.Text =
                "● آماده";

            this.lblStatus.ForeColor =
                Color.LightGreen;

            this.lblStatus.Font =
                new Font(
                    "Tahoma",
                    9F);

            this.lblStatus.Location =
                new Point(
                    22,
                    40);


            this.pnlHeader.Controls.Add(
                this.lblTitle);

            this.pnlHeader.Controls.Add(
                this.lblStatus);


            // ==========================================
            // SIDEBAR
            // ==========================================

            this.pnlSidebar =
                new Panel();

            this.pnlSidebar.Dock =
                DockStyle.Left;

            this.pnlSidebar.Width =
                250;

            this.pnlSidebar.BackColor =
                Color.FromArgb(
                    245,
                    246,
                    248);


            // LABEL

            this.lblChats =
                new Label();

            this.lblChats.AutoSize =
                true;

            this.lblChats.Text =
                "گفتگوها";

            this.lblChats.Font =
                new Font(
                    "Tahoma",
                    11F,
                    FontStyle.Bold);

            this.lblChats.Location =
                new Point(
                    15,
                    15);


            // NEW CHAT

            this.btnNewChat =
                new Button();

            this.btnNewChat.Text =
                "+ گفتگوی جدید";

            this.btnNewChat.Location =
                new Point(
                    15,
                    45);

            this.btnNewChat.Size =
                new Size(
                    220,
                    40);

            this.btnNewChat.BackColor =
                Color.FromArgb(
                    0,
                    120,
                    215);

            this.btnNewChat.ForeColor =
                Color.White;

            this.btnNewChat.FlatStyle =
                FlatStyle.Flat;

            this.btnNewChat.FlatAppearance
                .BorderSize = 0;

            this.btnNewChat.Cursor =
                Cursors.Hand;


            // CHAT LIST

            this.lstChats =
                new ListBox();

            this.lstChats.Location =
                new Point(
                    15,
                    100);

            this.lstChats.Size =
                new Size(
                    220,
                    450);

            this.lstChats.BorderStyle =
                BorderStyle.None;

            this.lstChats.BackColor =
                Color.White;

            this.lstChats.Font =
                new Font(
                    "Tahoma",
                    9F);

            this.lstChats.DisplayMember =
                "Title";


            // DELETE

            this.btnDeleteChat =
                new Button();

            this.btnDeleteChat.Text =
                "حذف گفتگو";

            this.btnDeleteChat.Location =
                new Point(
                    15,
                    565);

            this.btnDeleteChat.Size =
                new Size(
                    220,
                    35);

            this.btnDeleteChat.BackColor =
                Color.FromArgb(
                    220,
                    53,
                    69);

            this.btnDeleteChat.ForeColor =
                Color.White;

            this.btnDeleteChat.FlatStyle =
                FlatStyle.Flat;

            this.btnDeleteChat.FlatAppearance
                .BorderSize = 0;

            this.btnDeleteChat.Cursor =
                Cursors.Hand;


            this.pnlSidebar.Controls.Add(
                this.lblChats);

            this.pnlSidebar.Controls.Add(
                this.btnNewChat);

            this.pnlSidebar.Controls.Add(
                this.lstChats);

            this.pnlSidebar.Controls.Add(
                this.btnDeleteChat);


            // ==========================================
            // CHAT PANEL
            // ==========================================

            this.pnlChat =
                new Panel();

            this.pnlChat.Dock =
                DockStyle.Fill;

            this.pnlChat.BackColor =
                Color.White;


            // ==========================================
            // CHAT BOX
            // ==========================================

            this.rtbChat =
                new RichTextBox();

            this.rtbChat.Dock =
                DockStyle.Fill;

            this.rtbChat.ReadOnly =
                true;

            this.rtbChat.BorderStyle =
                BorderStyle.None;

            this.rtbChat.BackColor =
                Color.FromArgb(
                    248,
                    249,
                    250);

            this.rtbChat.Font =
                new Font(
                    "Tahoma",
                    10F);

            this.rtbChat.RightToLeft =
                RightToLeft.Yes;


            // ==========================================
            // BOTTOM
            // ==========================================

            this.pnlBottom =
                new Panel();

            this.pnlBottom.Dock =
                DockStyle.Bottom;

            this.pnlBottom.Height =
                75;

            this.pnlBottom.Padding =
                new Padding(
                    10);

            this.pnlBottom.BackColor =
                Color.White;


            // ==========================================
            // MESSAGE BOX
            // ==========================================

            this.txtMessage =
                new TextBox();

            this.txtMessage.Dock =
                DockStyle.Fill;

            this.txtMessage.Multiline =
                true;

            this.txtMessage.Font =
                new Font(
                    "Tahoma",
                    10F);

            this.txtMessage.BorderStyle =
                BorderStyle.FixedSingle;

            this.txtMessage.RightToLeft =
                RightToLeft.Yes;


            // ==========================================
            // SEND
            // ==========================================

            this.btnSend =
                new Button();

            this.btnSend.Dock =
                DockStyle.Right;

            this.btnSend.Width =
                100;

            this.btnSend.Text =
                "ارسال";

            this.btnSend.BackColor =
                Color.FromArgb(
                    0,
                    120,
                    215);

            this.btnSend.ForeColor =
                Color.White;

            this.btnSend.FlatStyle =
                FlatStyle.Flat;

            this.btnSend.FlatAppearance
                .BorderSize = 0;

            this.btnSend.Font =
                new Font(
                    "Tahoma",
                    10F,
                    FontStyle.Bold);

            this.btnSend.Cursor =
                Cursors.Hand;


            // ==========================================
            // ADD BOTTOM CONTROLS
            // ==========================================

            this.pnlBottom.Controls.Add(
                this.txtMessage);

            this.pnlBottom.Controls.Add(
                this.btnSend);


            // ==========================================
            // ADD CHAT CONTROLS
            // ==========================================

            this.pnlChat.Controls.Add(
                this.rtbChat);

            this.pnlChat.Controls.Add(
                this.pnlBottom);


            // ==========================================
            // ADD FORM CONTROLS
            // ==========================================

            this.Controls.Add(
                this.pnlChat);

            this.Controls.Add(
                this.pnlSidebar);

            this.Controls.Add(
                this.pnlHeader);


            // ==========================================
            // EVENTS
            // ==========================================

            this.btnSend.Click +=
                new System.EventHandler(
                    this.BtnSend_Click);

            this.btnNewChat.Click +=
                new System.EventHandler(
                    this.BtnNewChat_Click);

            this.btnDeleteChat.Click +=
                new System.EventHandler(
                    this.BtnDeleteChat_Click);

            this.lstChats.SelectedIndexChanged +=
                new System.EventHandler(
                    this.LstChats_SelectedIndexChanged);

            this.txtMessage.KeyDown +=
                new KeyEventHandler(
                    this.TxtMessage_KeyDown);


            this.ResumeLayout(false);
        }
    }
}
