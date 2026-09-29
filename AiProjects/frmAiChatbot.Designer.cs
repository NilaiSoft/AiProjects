
using System.Drawing;
using System.Windows.Forms;

namespace AiProjects
{
    partial class frmAiChatbot
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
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
        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Text = "AiChatBot";

            // ------------------------------
            // Form
            // ------------------------------

            this.Text = "Ai ChatBot";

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
                "🤖  Ai ChatBot";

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
                frmAiChatbot_Load;
        }

        #endregion
    }
}