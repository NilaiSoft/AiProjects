using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace AiProjects
{
    partial class frmRoleAssistant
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
        private System.Windows.Forms.Panel pnlComposer;
        private System.Windows.Forms.ComboBox cmbActiveModel;
        private System.Windows.Forms.Panel pnlRole;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblRoleHint;

        // ---- Theme palette (visual only; used by the Designer and bubble creation) ----
        internal static Color ThemePage;
        internal static Color ThemeSurface;
        internal static Color ThemeSidebar;
        internal static Color ThemeSelected;
        internal static Color ThemeSelectedText;
        internal static Color ThemeHover;
        internal static Color ThemeBorder;
        internal static Color ThemeAccent;
        internal static Color ThemeAccentHover;
        internal static Color ThemeAccentText;
        internal static Color ThemeUserBubble;
        internal static Color ThemeBotBubble;
        internal static Color ThemeSources;
        internal static Color ThemeBotAccent;
        internal static Color ThemeText;
        internal static Color ThemeSideText;
        internal static Color ThemeSideSub;
        internal static Color ThemeSideLine;
        internal static Color ThemeSideButton;
        internal static Color ThemeSideButtonBorder;
        internal static Color ThemeSideButtonHover;
        internal static Color ThemeUserBar;
        internal static Color ThemeBotBar;
        internal static Color ThemeMuted;
        internal static bool ThemeIsDark;
        internal const string ThemeFontName = "Segoe UI";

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRoleAssistant));
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.btnLlmSettings = new System.Windows.Forms.Button();
            this.lstChats = new System.Windows.Forms.ListBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblChats = new System.Windows.Forms.Label();
            this.btnNewChat = new System.Windows.Forms.Button();
            this.btnManageRoles = new System.Windows.Forms.Button();
            this.btnDeleteChat = new System.Windows.Forms.Button();
            this.pnlChat = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.pnlComposer = new System.Windows.Forms.Panel();
            this.cmbActiveModel = new System.Windows.Forms.ComboBox();
            this.txtMessage = new System.Windows.Forms.TextBox();
            this.btnSend = new System.Windows.Forms.Button();
            this.pnlRole = new System.Windows.Forms.Panel();
            this.lblRole = new System.Windows.Forms.Label();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.lblRoleHint = new System.Windows.Forms.Label();
            this.pnlRole.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.panel1.SuspendLayout();
            this.pnlChat.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.pnlComposer.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(33)))), ((int)(((byte)(36)))));
            this.pnlHeader.Controls.Add(this.cmbActiveModel);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblStatus);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Margin = new System.Windows.Forms.Padding(4);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.pnlHeader.Size = new System.Drawing.Size(1467, 80);
            this.pnlHeader.TabIndex = 2;
            // 
            // cmbActiveModel
            // 
            this.cmbActiveModel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbActiveModel.BackColor = System.Drawing.Color.FromArgb(48, 51, 58);
            this.cmbActiveModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbActiveModel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbActiveModel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbActiveModel.ForeColor = System.Drawing.Color.White;
            this.cmbActiveModel.FormattingEnabled = true;
            this.cmbActiveModel.Location = new System.Drawing.Point(1120, 22);
            this.cmbActiveModel.Name = "cmbActiveModel";
            this.cmbActiveModel.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cmbActiveModel.Size = new System.Drawing.Size(320, 25);
            this.cmbActiveModel.TabIndex = 5;
            this.cmbActiveModel.SelectedIndexChanged += new System.EventHandler(this.CmbActiveModel_SelectedIndexChanged);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(27, 12);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(144, 29);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "دستیار نقش‌آفرین";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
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
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(20, 29, 53);
            this.pnlSidebar.Controls.Add(this.lstChats);
            this.pnlSidebar.Controls.Add(this.btnLlmSettings);
            this.pnlSidebar.Controls.Add(this.panel1);
            this.pnlSidebar.Controls.Add(this.btnManageRoles);
            this.pnlSidebar.Controls.Add(this.btnDeleteChat);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 80);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(4);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Padding = new System.Windows.Forms.Padding(10, 0, 10, 10);
            this.pnlSidebar.Size = new System.Drawing.Size(333, 782);
            this.pnlSidebar.TabIndex = 1;
            // 
            // btnLlmSettings
            // 
            this.btnLlmSettings.BackColor = System.Drawing.Color.FromArgb(28, 39, 68);
            this.btnLlmSettings.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLlmSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLlmSettings.ForeColor = System.Drawing.Color.FromArgb(226, 232, 245);
            this.btnLlmSettings.FlatAppearance.BorderSize = 1;
            this.btnLlmSettings.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(45, 58, 95);
            this.btnLlmSettings.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(38, 54, 98);
            this.btnLlmSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLlmSettings.Font = new System.Drawing.Font("Segoe UI", 9.5F);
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
            this.lstChats.BackColor = System.Drawing.Color.FromArgb(20, 29, 53);
            this.lstChats.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstChats.DisplayMember = "Title";
            this.lstChats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstChats.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstChats.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lstChats.ForeColor = System.Drawing.Color.White;
            this.lstChats.IntegralHeight = false;
            this.lstChats.ItemHeight = 56;
            this.lstChats.Location = new System.Drawing.Point(0, 112);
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
            this.panel1.Padding = new System.Windows.Forms.Padding(0, 16, 0, 14);
            this.panel1.Size = new System.Drawing.Size(333, 112);
            this.panel1.TabIndex = 2;
            // 
            // lblChats
            // 
            this.lblChats.AutoSize = true;
            this.lblChats.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChats.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblChats.ForeColor = System.Drawing.Color.White;
            this.lblChats.Padding = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblChats.Location = new System.Drawing.Point(0, 0);
            this.lblChats.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblChats.Name = "lblChats";
            this.lblChats.Size = new System.Drawing.Size(82, 23);
            this.lblChats.TabIndex = 0;
            this.lblChats.Text = "گفتگوها";
            // 
            // btnNewChat
            // 
            this.btnNewChat.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnNewChat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNewChat.FlatAppearance.BorderSize = 0;
            this.btnNewChat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 99, 177);
            this.btnNewChat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnNewChat.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnNewChat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNewChat.ForeColor = System.Drawing.Color.White;
            this.btnNewChat.Location = new System.Drawing.Point(0, 33);
            this.btnNewChat.Margin = new System.Windows.Forms.Padding(4);
            this.btnNewChat.Name = "btnNewChat";
            this.btnNewChat.Size = new System.Drawing.Size(333, 39);
            this.btnNewChat.TabIndex = 1;
            this.btnNewChat.Text = "+ گفتگوی جدید";
            this.btnNewChat.UseVisualStyleBackColor = false;
            this.btnNewChat.Click += new System.EventHandler(this.BtnNewChat_Click);
            // 
            // btnManageRoles
            // 
            this.btnManageRoles.BackColor = System.Drawing.Color.FromArgb(28, 39, 68);
            this.btnManageRoles.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnManageRoles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManageRoles.ForeColor = System.Drawing.Color.FromArgb(74, 222, 128);
            this.btnManageRoles.FlatAppearance.BorderSize = 1;
            this.btnManageRoles.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(45, 58, 95);
            this.btnManageRoles.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(38, 54, 98);
            this.btnManageRoles.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnManageRoles.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnManageRoles.Location = new System.Drawing.Point(0, 696);
            this.btnManageRoles.Margin = new System.Windows.Forms.Padding(4);
            this.btnManageRoles.Name = "btnManageRoles";
            this.btnManageRoles.Size = new System.Drawing.Size(333, 43);
            this.btnManageRoles.TabIndex = 4;
            this.btnManageRoles.Text = "مدیریت نقش‌ها";
            this.btnManageRoles.UseVisualStyleBackColor = false;
            this.btnManageRoles.Click += new System.EventHandler(this.BtnManageRoles_Click);
            // 
            // btnDeleteChat
            // 
            this.btnDeleteChat.BackColor = System.Drawing.Color.FromArgb(28, 39, 68);
            this.btnDeleteChat.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnDeleteChat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteChat.ForeColor = System.Drawing.Color.FromArgb(251, 113, 133);
            this.btnDeleteChat.FlatAppearance.BorderSize = 1;
            this.btnDeleteChat.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(45, 58, 95);
            this.btnDeleteChat.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(253, 236, 238);
            this.btnDeleteChat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteChat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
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
            this.pnlChat.BackColor = System.Drawing.Color.FromArgb(243, 245, 249);
            this.pnlChat.Controls.Add(this.flowLayoutPanel1);
            this.pnlChat.Controls.Add(this.pnlRole);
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
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(243, 245, 249);
            this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(8, 12, 8, 12);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(4);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(1134, 678);
            this.flowLayoutPanel1.TabIndex = 2;
            this.flowLayoutPanel1.WrapContents = false;
            // 
            // pnlRole (role of the bot, always visible above the message box)
            // 
            this.pnlRole.Controls.Add(this.lblRoleHint);
            this.pnlRole.Controls.Add(this.cmbRole);
            this.pnlRole.Controls.Add(this.lblRole);
            this.pnlRole.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlRole.Name = "pnlRole";
            this.pnlRole.Padding = new System.Windows.Forms.Padding(16, 8, 16, 2);
            this.pnlRole.Size = new System.Drawing.Size(1134, 42);
            this.pnlRole.TabIndex = 3;
            // 
            // lblRole
            // 
            this.lblRole.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(90, 32);
            this.lblRole.TabIndex = 0;
            this.lblRole.Text = "نقش ربات:";
            this.lblRole.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmbRole
            // 
            this.cmbRole.Dock = System.Windows.Forms.DockStyle.Right;
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbRole.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(260, 25);
            this.cmbRole.TabIndex = 1;
            this.cmbRole.SelectedIndexChanged += new System.EventHandler(this.CmbRole_SelectedIndexChanged);
            // 
            // lblRoleHint
            // 
            this.lblRoleHint.AutoEllipsis = true;
            this.lblRoleHint.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRoleHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRoleHint.Name = "lblRoleHint";
            this.lblRoleHint.TabIndex = 2;
            this.lblRoleHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(243, 245, 249);
            this.pnlBottom.Controls.Add(this.pnlComposer);
            this.pnlBottom.Padding = new System.Windows.Forms.Padding(16, 8, 16, 14);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 678);
            this.pnlBottom.Margin = new System.Windows.Forms.Padding(4);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1134, 104);
            this.pnlBottom.TabIndex = 1;
            // 
            // pnlComposer
            // 
            this.pnlComposer.BackColor = System.Drawing.Color.FromArgb(243, 245, 249);
            this.pnlComposer.Controls.Add(this.txtMessage);
            this.pnlComposer.Controls.Add(this.btnSend);
            this.pnlComposer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlComposer.Name = "pnlComposer";
            this.pnlComposer.Padding = new System.Windows.Forms.Padding(14, 8, 8, 8);
            this.pnlComposer.TabIndex = 0;
            this.pnlComposer.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlComposer_Paint);
            // 
            // txtMessage
            // 
            this.txtMessage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMessage.BackColor = System.Drawing.Color.White;
            this.txtMessage.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMessage.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.txtMessage.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtMessage.Location = new System.Drawing.Point(0, 0);
            this.txtMessage.Margin = new System.Windows.Forms.Padding(4);
            this.txtMessage.Multiline = true;
            this.txtMessage.Name = "txtMessage";
            this.txtMessage.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMessage.Size = new System.Drawing.Size(1001, 80);
            this.txtMessage.TabIndex = 0;
            this.txtMessage.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TxtMessage_KeyDown);
            // 
            // btnSend
            // 
            this.btnSend.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnSend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSend.FlatAppearance.BorderSize = 0;
            this.btnSend.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(0, 99, 177);
            this.btnSend.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSend.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSend.ForeColor = System.Drawing.Color.White;
            this.btnSend.Location = new System.Drawing.Point(1001, 8);
            this.btnSend.Margin = new System.Windows.Forms.Padding(4);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(110, 80);
            this.btnSend.TabIndex = 1;
            this.btnSend.Text = "ارسال";
            this.btnSend.UseVisualStyleBackColor = false;
            this.btnSend.Click += new System.EventHandler(this.BtnSend_Click);
            // 
            // frmRoleAssistant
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
            this.Name = "frmRoleAssistant";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "دستیار نقش‌آفرین";
            this.pnlRole.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlChat.ResumeLayout(false);
            this.pnlBottom.ResumeLayout(false);
            this.pnlComposer.ResumeLayout(false);
            this.pnlComposer.PerformLayout();
            this.pnlBottom.PerformLayout();
            this.ResumeLayout(false);



        }


        // ---- Visual-only helpers (no application logic) ----

        /// <summary>Sets the palette (light or dark) and recolours the controls of this form.</summary>
        internal void ApplyTheme(bool dark)
        {
            SetPalette(dark);
            ApplyThemeToControls();
        }

        private static void SetPalette(bool dark)
        {
            ThemeIsDark = dark;
            ThemeAccent = Color.FromArgb(0, 120, 215);
            ThemeAccentHover = Color.FromArgb(0, 99, 177);

            ThemeSideText = Color.White;
            ThemeSideSub = Color.FromArgb(150, 160, 185);
            ThemeSideLine = dark ? Color.FromArgb(26, 36, 64) : Color.FromArgb(30, 42, 72);
            ThemeSideButton = dark ? Color.FromArgb(22, 31, 56) : Color.FromArgb(28, 39, 68);
            ThemeSideButtonBorder = Color.FromArgb(45, 58, 95);
            ThemeSideButtonHover = Color.FromArgb(38, 54, 98);

            if (dark)
            {
                ThemePage = Color.FromArgb(24, 25, 28);
                ThemeSurface = Color.FromArgb(37, 38, 42);
                ThemeSidebar = Color.FromArgb(16, 23, 43);
                ThemeSelected = Color.FromArgb(30, 42, 75);
                ThemeSelectedText = Color.White;
                ThemeHover = Color.FromArgb(58, 60, 66);
                ThemeBorder = Color.FromArgb(62, 64, 70);
                ThemeAccentText = Color.FromArgb(110, 175, 255);
                ThemeUserBubble = Color.FromArgb(36, 56, 84);
                ThemeBotBubble = Color.FromArgb(37, 38, 42);
                ThemeSources = Color.FromArgb(30, 31, 35);
                ThemeBotAccent = Color.FromArgb(108, 203, 139);
                ThemeText = Color.FromArgb(232, 234, 237);
                ThemeUserBar = Color.FromArgb(96, 150, 255);
                ThemeBotBar = Color.FromArgb(74, 222, 128);
                ThemeMuted = Color.FromArgb(154, 160, 166);
            }
            else
            {
                ThemePage = Color.FromArgb(243, 245, 249);
                ThemeSurface = Color.White;
                ThemeSidebar = Color.FromArgb(20, 29, 53);
                ThemeSelected = Color.FromArgb(38, 54, 98);
                ThemeSelectedText = Color.White;
                ThemeHover = Color.FromArgb(230, 240, 250);
                ThemeBorder = Color.FromArgb(225, 229, 238);
                ThemeAccentText = Color.FromArgb(0, 120, 215);
                ThemeUserBubble = Color.FromArgb(240, 245, 255);
                ThemeBotBubble = Color.White;
                ThemeSources = Color.FromArgb(243, 245, 248);
                ThemeBotAccent = Color.FromArgb(22, 128, 61);
                ThemeText = Color.FromArgb(31, 41, 55);
                ThemeMuted = Color.FromArgb(107, 114, 128);
                ThemeUserBar = Color.FromArgb(37, 99, 235);
                ThemeBotBar = Color.FromArgb(22, 163, 74);
            }

        }

        private void ApplyThemeToControls()
        {
            this.BackColor = ThemePage;
            pnlChat.BackColor = ThemePage;
            flowLayoutPanel1.BackColor = ThemePage;
            pnlBottom.BackColor = ThemePage;
            pnlComposer.BackColor = ThemePage;
            pnlRole.BackColor = ThemePage;
            lblRole.ForeColor = ThemeText;
            lblRoleHint.ForeColor = ThemeMuted;
            cmbRole.BackColor = ThemeSurface;
            cmbRole.ForeColor = ThemeText;
            txtMessage.BackColor = ThemeSurface;
            txtMessage.ForeColor = ThemeText;
            pnlSidebar.BackColor = ThemeSidebar;
            panel1.BackColor = ThemeSidebar;
            lstChats.BackColor = ThemeSidebar;
            lstChats.ForeColor = ThemeSideText;
            lblChats.ForeColor = ThemeSideText;

            foreach (Button b in new[] { btnLlmSettings, btnManageRoles, btnDeleteChat })
            {
                b.BackColor = ThemeSideButton;
                b.FlatAppearance.BorderColor = ThemeSideButtonBorder;
                b.FlatAppearance.MouseOverBackColor = ThemeSideButtonHover;
            }

            btnLlmSettings.ForeColor = Color.FromArgb(226, 232, 245);
            btnManageRoles.ForeColor = Color.FromArgb(74, 222, 128);
            btnDeleteChat.ForeColor = Color.FromArgb(251, 113, 133);

            pnlComposer.Invalidate();
            lstChats.Invalidate();
        }
        private void ApplyVisualPolish()
        {
            EnableDoubleBuffer(flowLayoutPanel1);
            EnableDoubleBuffer(pnlChat);
            EnableDoubleBuffer(pnlBottom);
            EnableDoubleBuffer(pnlComposer);
            EnableDoubleBuffer(pnlSidebar);
            EnableDoubleBuffer(lstChats);
            btnSend.SizeChanged += (s, e) => RoundControl(btnSend, 10);
            btnNewChat.SizeChanged += (s, e) => RoundControl(btnNewChat, 8);
            RoundControl(btnSend, 10);
            RoundControl(btnNewChat, 8);
        }

        private ToolTip _actionTip;

        /// <summary>Small bordered, rounded, hover-aware button used under each message.</summary>
        private void StyleActionButton(Button b, string tip)
        {
            if (_actionTip == null) _actionTip = new ToolTip();

            b.FlatStyle = FlatStyle.Flat;
            b.UseVisualStyleBackColor = false;
            b.Cursor = Cursors.Hand;
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.BorderColor = ThemeBorder;
            b.FlatAppearance.MouseOverBackColor = ThemeHover;
            b.FlatAppearance.MouseDownBackColor = ThemeHover;
            b.SizeChanged += (s, e) => RoundControl(b, 6);
            RoundControl(b, 6);
            _actionTip.SetToolTip(b, tip);
        }

        private const int CardBarWidth = 4;

        /// <summary>Qdrant-browser look for a message: white card, thin border, coloured bar on the right.</summary>
        private static void StyleCard(Panel card, Color bar)
        {
            EnableDoubleBuffer(card);
            card.Paint += (s, e) =>
            {
                var p = (Panel)s;
                using (var border = new Pen(ThemeBorder))
                    e.Graphics.DrawRectangle(border, 0, 0, p.Width - 1, p.Height - 1);
                using (var brush = new SolidBrush(bar))
                    e.Graphics.FillRectangle(brush, p.Width - CardBarWidth, 0, CardBarWidth, p.Height);
            };
        }

        private static void EnableDoubleBuffer(Control c)
        {
            try
            {
                typeof(Control).GetProperty("DoubleBuffered",
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                    .SetValue(c, true, null);
            }
            catch { }
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static void RoundControl(Control c, int radius)
        {
            if (c.Width <= 2 * radius || c.Height <= 2 * radius) return;
            using (var path = RoundedRect(new Rectangle(0, 0, c.Width, c.Height), radius))
            {
                var old = c.Region;
                c.Region = new Region(path);
                if (old != null) old.Dispose();
            }
        }

        private void PnlComposer_Paint(object sender, PaintEventArgs e)
        {
            var p = (Panel)sender;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(0, 0, p.Width - 1, p.Height - 1);
            if (r.Width < 20 || r.Height < 20) return;
            using (var path = RoundedRect(r, 14))
            using (var fill = new SolidBrush(ThemeSurface))
            using (var pen = new Pen(ThemeBorder, 1f))
            {
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(pen, path);
            }
        }

        private System.Windows.Forms.Button btnManageRoles;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btnLlmSettings;
    }
}