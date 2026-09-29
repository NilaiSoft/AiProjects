namespace AiProjects
{
    partial class frmAiChatbot
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblStatus;

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblChats;
        private System.Windows.Forms.Button btnNewChat;
        private System.Windows.Forms.Button btnDeleteChat;
        private System.Windows.Forms.ListBox lstChats;

        private System.Windows.Forms.Panel pnlChat;
        private System.Windows.Forms.RichTextBox rtbChat;

        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.TextBox txtMessage;
        private System.Windows.Forms.Button btnSend;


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


            // =========================================
            // HEADER
            // =========================================

            this.pnlHeader =
                new System.Windows.Forms.Panel();

            this.lblTitle =
                new System.Windows.Forms.Label();

            this.lblStatus =
                new System.Windows.Forms.Label();


            // =========================================
            // SIDEBAR
            // =========================================

            this.pnlSidebar =
                new System.Windows.Forms.Panel();

            this.lblChats =
                new System.Windows.Forms.Label();

            this.btnNewChat =
                new System.Windows.Forms.Button();

            this.btnDeleteChat =
                new System.Windows.Forms.Button();

            this.lstChats =
                new System.Windows.Forms.ListBox();


            // =========================================
            // CHAT
            // =========================================

            this.pnlChat =
                new System.Windows.Forms.Panel();

            this.rtbChat =
                new System.Windows.Forms.RichTextBox();


            // =========================================
            // BOTTOM
            // =========================================

            this.pnlBottom =
                new System.Windows.Forms.Panel();

            this.txtMessage =
                new System.Windows.Forms.TextBox();

            this.btnSend =
                new System.Windows.Forms.Button();


            this.SuspendLayout();


            // =========================================
            // FORM
            // =========================================

            this.AutoScaleDimensions =
                new System.Drawing.SizeF(
                    6F,
                    13F);

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;

            this.ClientSize =
                new System.Drawing.Size(
                    1100,
                    700);

            this.MinimumSize =
                new System.Drawing.Size(
                    850,
                    550);

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Text =
                "AI ChatBot";


            // =========================================
            // HEADER
            // =========================================

            this.pnlHeader.Dock =
                System.Windows.Forms.DockStyle.Top;

            this.pnlHeader.Height =
                65;

            this.pnlHeader.BackColor =
                System.Drawing.Color.FromArgb(
                    32,
                    33,
                    36);


            // TITLE

            this.lblTitle.AutoSize =
                true;

            this.lblTitle.Location =
                new System.Drawing.Point(
                    20,
                    10);

            this.lblTitle.Text =
                "AI ChatBot";

            this.lblTitle.ForeColor =
                System.Drawing.Color.White;

            this.lblTitle.Font =
                new System.Drawing.Font(
                    "Tahoma",
                    14F,
                    System.Drawing.FontStyle.Bold);


            // STATUS

            this.lblStatus.AutoSize =
                true;

            this.lblStatus.Location =
                new System.Drawing.Point(
                    22,
                    40);

            this.lblStatus.Text =
                "آماده";

            this.lblStatus.ForeColor =
                System.Drawing.Color.LightGreen;


            this.pnlHeader.Controls.Add(
                this.lblTitle);

            this.pnlHeader.Controls.Add(
                this.lblStatus);


            // =========================================
            // SIDEBAR
            // =========================================

            this.pnlSidebar.Dock =
                System.Windows.Forms.DockStyle.Left;

            this.pnlSidebar.Width =
                250;

            this.pnlSidebar.BackColor =
                System.Drawing.Color.FromArgb(
                    245,
                    246,
                    248);


            // LABEL

            this.lblChats.AutoSize =
                true;

            this.lblChats.Location =
                new System.Drawing.Point(
                    15,
                    15);

            this.lblChats.Text =
                "گفتگوها";

            this.lblChats.Font =
                new System.Drawing.Font(
                    "Tahoma",
                    11F,
                    System.Drawing.FontStyle.Bold);


            // NEW CHAT

            this.btnNewChat.Location =
                new System.Drawing.Point(
                    15,
                    45);

            this.btnNewChat.Size =
                new System.Drawing.Size(
                    220,
                    40);

            this.btnNewChat.Text =
                "+ گفتگوی جدید";

            this.btnNewChat.BackColor =
                System.Drawing.Color.FromArgb(
                    0,
                    120,
                    215);

            this.btnNewChat.ForeColor =
                System.Drawing.Color.White;

            this.btnNewChat.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;


            // LIST

            this.lstChats.Location =
                new System.Drawing.Point(
                    15,
                    100);

            this.lstChats.Size =
                new System.Drawing.Size(
                    220,
                    450);

            this.lstChats.BorderStyle =
                System.Windows.Forms.BorderStyle.None;

            this.lstChats.DisplayMember =
                "Title";


            // DELETE

            this.btnDeleteChat.Location =
                new System.Drawing.Point(
                    15,
                    565);

            this.btnDeleteChat.Size =
                new System.Drawing.Size(
                    220,
                    35);

            this.btnDeleteChat.Text =
                "حذف گفتگو";

            this.btnDeleteChat.BackColor =
                System.Drawing.Color.FromArgb(
                    220,
                    53,
                    69);

            this.btnDeleteChat.ForeColor =
                System.Drawing.Color.White;

            this.btnDeleteChat.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;


            this.pnlSidebar.Controls.Add(
                this.lblChats);

            this.pnlSidebar.Controls.Add(
                this.btnNewChat);

            this.pnlSidebar.Controls.Add(
                this.lstChats);

            this.pnlSidebar.Controls.Add(
                this.btnDeleteChat);


            // =========================================
            // CHAT PANEL
            // =========================================

            this.pnlChat.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.pnlChat.BackColor =
                System.Drawing.Color.White;


            // =========================================
            // CHAT BOX
            // =========================================

            this.rtbChat.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.rtbChat.ReadOnly =
                true;

            this.rtbChat.BorderStyle =
                System.Windows.Forms.BorderStyle.None;

            this.rtbChat.BackColor =
                System.Drawing.Color.FromArgb(
                    248,
                    249,
                    250);

            this.rtbChat.Font =
                new System.Drawing.Font(
                    "Tahoma",
                    10F);


            // =========================================
            // BOTTOM
            // =========================================

            this.pnlBottom.Dock =
                System.Windows.Forms.DockStyle.Bottom;

            this.pnlBottom.Height =
                75;

            this.pnlBottom.BackColor =
                System.Drawing.Color.White;


            // TEXTBOX

            this.txtMessage.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.txtMessage.Multiline =
                true;

            this.txtMessage.Font =
                new System.Drawing.Font(
                    "Tahoma",
                    10F);


            // SEND

            this.btnSend.Dock =
                System.Windows.Forms.DockStyle.Right;

            this.btnSend.Width =
                100;

            this.btnSend.Text =
                "ارسال";

            this.btnSend.BackColor =
                System.Drawing.Color.FromArgb(
                    0,
                    120,
                    215);

            this.btnSend.ForeColor =
                System.Drawing.Color.White;

            this.btnSend.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;


            this.pnlBottom.Controls.Add(
                this.txtMessage);

            this.pnlBottom.Controls.Add(
                this.btnSend);


            this.pnlChat.Controls.Add(
                this.rtbChat);

            this.pnlChat.Controls.Add(
                this.pnlBottom);


            // =========================================
            // FORM CONTROLS
            // =========================================

            this.Controls.Add(
                this.pnlChat);

            this.Controls.Add(
                this.pnlSidebar);

            this.Controls.Add(
                this.pnlHeader);


            // =========================================
            // EVENTS
            // =========================================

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
                new System.Windows.Forms.KeyEventHandler(
                    this.TxtMessage_KeyDown);


            this.ResumeLayout(false);
        }
    }
}