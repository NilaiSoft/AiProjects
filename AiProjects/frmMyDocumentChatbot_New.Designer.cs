using System.Drawing;

namespace AiProjects
{
    partial class frmMyDocumentChatbot_New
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMyDocumentChatbot_New));
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnLlmSettings = new System.Windows.Forms.Button();
            this.lstChats = new System.Windows.Forms.ListBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblChats = new System.Windows.Forms.Label();
            this.btnNewChat = new System.Windows.Forms.Button();
            this.BtnRebuildVectors = new System.Windows.Forms.Button();
            this.btnDeleteChat = new System.Windows.Forms.Button();
            this.pnlChat = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.txtMessage = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.panel1.SuspendLayout();
            this.pnlChat.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(33)))), ((int)(((byte)(36)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblStatus);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(4);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1467, 80);
            this.pnlHeader.TabIndex = 2;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(27, 12);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(144, 29);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "AI ChatBot";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.ForeColor = System.Drawing.Color.LightGreen;
            this.lblStatus.Location = new System.Drawing.Point(29, 49);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(28, 17);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "آماده";
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.pnlSidebar.Controls.Add(this.lstChats);
            this.pnlSidebar.Controls.Add(this.btnLlmSettings);
            this.pnlSidebar.Controls.Add(this.panel1);
            this.pnlSidebar.Controls.Add(this.BtnRebuildVectors);
            this.pnlSidebar.Controls.Add(this.btnDeleteChat);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 80);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(4);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(333, 782);
            this.pnlSidebar.TabIndex = 1;
            // 
            // btnLlmSettings
            // 
            this.btnLlmSettings.BackColor = System.Drawing.Color.SteelBlue;
            this.btnLlmSettings.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLlmSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLlmSettings.ForeColor = System.Drawing.Color.White;
            this.btnLlmSettings.Location = new System.Drawing.Point(0, 653);
            this.btnLlmSettings.Margin = new System.Windows.Forms.Padding(4);
            this.btnLlmSettings.Name = "btnLlmSettings";
            this.btnLlmSettings.Size = new System.Drawing.Size(333, 43);
            this.btnLlmSettings.TabIndex = 5;
            this.btnLlmSettings.Text = "تنظیم مدل زبانی";
            this.btnLlmSettings.UseVisualStyleBackColor = false;
            this.btnLlmSettings.Click += new System.EventHandler(this.btnLlmSettings_Click);
            // 
            // lstChats
            // 
            this.lstChats.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.lstChats.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstChats.DisplayMember = "Title";
            this.lstChats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstChats.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstChats.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.lstChats.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.lstChats.IntegralHeight = false;
            this.lstChats.ItemHeight = 52;
            this.lstChats.Location = new System.Drawing.Point(0, 82);
            this.lstChats.Margin = new System.Windows.Forms.Padding(4);
            this.lstChats.Name = "lstChats";
            this.lstChats.Size = new System.Drawing.Size(333, 571);
            this.lstChats.TabIndex = 2;
            this.lstChats.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.LstChats_DrawItem);
            this.lstChats.SelectedIndexChanged += new System.EventHandler(this.LstChats_SelectedIndexChanged);
            this.lstChats.DoubleClick += new System.EventHandler(this.LstChats_DoubleClick);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblChats);
            this.panel1.Controls.Add(this.btnNewChat);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(333, 82);
            this.panel1.TabIndex = 2;
            // 
            // lblChats
            // 
            this.lblChats.AutoSize = true;
            this.lblChats.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChats.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.lblChats.Location = new System.Drawing.Point(0, 0);
            this.lblChats.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblChats.Name = "lblChats";
            this.lblChats.Size = new System.Drawing.Size(82, 23);
            this.lblChats.TabIndex = 0;
            this.lblChats.Text = "گفتگوها";
            // 
            // btnNewChat
            // 
            this.btnNewChat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnNewChat.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnNewChat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewChat.ForeColor = System.Drawing.Color.White;
            this.btnNewChat.Location = new System.Drawing.Point(0, 33);
            this.btnNewChat.Margin = new System.Windows.Forms.Padding(4);
            this.btnNewChat.Name = "btnNewChat";
            this.btnNewChat.Size = new System.Drawing.Size(333, 49);
            this.btnNewChat.TabIndex = 1;
            this.btnNewChat.Text = "+ گفتگوی جدید";
            this.btnNewChat.UseVisualStyleBackColor = false;
            this.btnNewChat.Click += new System.EventHandler(this.BtnNewChat_Click);
            // 
            // BtnRebuildVectors
            // 
            this.BtnRebuildVectors.BackColor = System.Drawing.Color.DarkGreen;
            this.BtnRebuildVectors.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.BtnRebuildVectors.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnRebuildVectors.ForeColor = System.Drawing.Color.White;
            this.BtnRebuildVectors.Location = new System.Drawing.Point(0, 696);
            this.BtnRebuildVectors.Margin = new System.Windows.Forms.Padding(4);
            this.BtnRebuildVectors.Name = "BtnRebuildVectors";
            this.BtnRebuildVectors.Size = new System.Drawing.Size(333, 43);
            this.BtnRebuildVectors.TabIndex = 4;
            this.BtnRebuildVectors.Text = "بازسازی";
            this.BtnRebuildVectors.UseVisualStyleBackColor = false;
            this.BtnRebuildVectors.Click += new System.EventHandler(this.BtnRebuildVectors_Click);
            // 
            // btnDeleteChat
            // 
            this.btnDeleteChat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnDeleteChat.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnDeleteChat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteChat.ForeColor = System.Drawing.Color.White;
            this.btnDeleteChat.Location = new System.Drawing.Point(0, 739);
            this.btnDeleteChat.Margin = new System.Windows.Forms.Padding(4);
            this.btnDeleteChat.Name = "btnDeleteChat";
            this.btnDeleteChat.Size = new System.Drawing.Size(333, 43);
            this.btnDeleteChat.TabIndex = 3;
            this.btnDeleteChat.Text = "حذف گفتگو";
            this.btnDeleteChat.UseVisualStyleBackColor = false;
            this.btnDeleteChat.Click += new System.EventHandler(this.BtnDeleteChat_Click);
            // 
            // pnlChat
            // 
            this.pnlChat.BackColor = System.Drawing.Color.White;
            this.pnlChat.Controls.Add(this.flowLayoutPanel1);
            this.pnlChat.Controls.Add(this.pnlBottom);
            this.pnlChat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChat.Location = new System.Drawing.Point(333, 80);
            this.pnlChat.Margin = new System.Windows.Forms.Padding(4);
            this.pnlChat.Name = "pnlChat";
            this.pnlChat.Size = new System.Drawing.Size(1134, 782);
            this.pnlChat.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.DarkGray;
            this.flowLayoutPanel1.BackgroundImage = global::AiProjects.Properties.Resources._01_scaled;
            this.flowLayoutPanel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(4);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(1134, 690);
            this.flowLayoutPanel1.TabIndex = 2;
            this.flowLayoutPanel1.WrapContents = false;
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.White;
            this.pnlBottom.Controls.Add(this.txtMessage);
            this.pnlBottom.Controls.Add(this.btnSend);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 690);
            this.pnlBottom.Margin = new System.Windows.Forms.Padding(4);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1134, 92);
            this.pnlBottom.TabIndex = 1;
            // 
            // txtMessage
            // 
            this.txtMessage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMessage.Font = new System.Drawing.Font("Tahoma", 10F);
            this.txtMessage.Location = new System.Drawing.Point(0, 0);
            this.txtMessage.Margin = new System.Windows.Forms.Padding(4);
            this.txtMessage.Multiline = true;
            this.txtMessage.Name = "txtMessage";
            this.txtMessage.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMessage.Size = new System.Drawing.Size(1001, 92);
            this.txtMessage.TabIndex = 0;
            this.txtMessage.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtMessage_KeyDown);
            // 
            // btnSend
            // 
            this.btnSend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(215)))));
            this.btnSend.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSend.ForeColor = System.Drawing.Color.White;
            this.btnSend.Location = new System.Drawing.Point(1001, 0);
            this.btnSend.Margin = new System.Windows.Forms.Padding(4);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(133, 92);
            this.btnSend.TabIndex = 1;
            this.btnSend.Text = "ارسال";
            this.btnSend.UseVisualStyleBackColor = false;
            this.btnSend.Click += new System.EventHandler(this.BtnSend_Click);
            // 
            // frmMyDocumentChatbot_New
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1467, 862);
            this.Controls.Add(this.pnlChat);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1126, 664);
            this.Name = "frmMyDocumentChatbot_New";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AI ChatBot";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlChat.ResumeLayout(false);
            this.pnlBottom.ResumeLayout(false);
            this.pnlBottom.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Button BtnRebuildVectors;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btnLlmSettings;
    }
}