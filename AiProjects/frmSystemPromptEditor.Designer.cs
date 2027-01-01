
namespace AiProjects
{
    partial class frmSystemPromptEditor
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPromptList;
        private System.Windows.Forms.Label lblKey;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblUpdatedAt;
        private System.Windows.Forms.Label lblActive;

        private System.Windows.Forms.ComboBox cmbPrompts;
        private System.Windows.Forms.ComboBox cmbPromptType;
        private System.Windows.Forms.Label lblScope;
        private System.Windows.Forms.ComboBox cmbScope;

        private System.Windows.Forms.TextBox txtPromptKey;
        private System.Windows.Forms.RichTextBox txtPrompt;

        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSetActive;
        private System.Windows.Forms.Button btnReload;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblPromptList = new System.Windows.Forms.Label();
            this.lblKey = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblUpdatedAt = new System.Windows.Forms.Label();
            this.lblActive = new System.Windows.Forms.Label();
            this.cmbPrompts = new System.Windows.Forms.ComboBox();
            this.cmbPromptType = new System.Windows.Forms.ComboBox();
            this.lblScope = new System.Windows.Forms.Label();
            this.cmbScope = new System.Windows.Forms.ComboBox();
            this.txtPromptKey = new System.Windows.Forms.TextBox();
            this.txtPrompt = new System.Windows.Forms.RichTextBox();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSetActive = new System.Windows.Forms.Button();
            this.btnReload = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(60)))), ((int)(((byte)(90)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1555, 55);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "مدیریت دستورالعمل‌های هوش مصنوعی";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPromptList
            // 
            this.lblPromptList.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPromptList.Location = new System.Drawing.Point(1355, 75);
            this.lblPromptList.Name = "lblPromptList";
            this.lblPromptList.Size = new System.Drawing.Size(150, 25);
            this.lblPromptList.TabIndex = 1;
            this.lblPromptList.Text = "Promptهای ثبت‌شده:";
            this.lblPromptList.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblKey
            // 
            this.lblKey.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKey.Location = new System.Drawing.Point(1355, 115);
            this.lblKey.Name = "lblKey";
            this.lblKey.Size = new System.Drawing.Size(150, 25);
            this.lblKey.TabIndex = 3;
            this.lblKey.Text = "کلید Prompt:";
            this.lblKey.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblType
            // 
            this.lblType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblType.Location = new System.Drawing.Point(1355, 195);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(150, 25);
            this.lblType.TabIndex = 5;
            this.lblType.Text = "نوع Prompt:";
            this.lblType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblStatus.ForeColor = System.Drawing.Color.DimGray;
            this.lblStatus.Location = new System.Drawing.Point(1248, 6);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(280, 30);
            this.lblStatus.TabIndex = 15;
            this.lblStatus.Text = "آماده";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblUpdatedAt
            // 
            this.lblUpdatedAt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblUpdatedAt.Location = new System.Drawing.Point(340, 630);
            this.lblUpdatedAt.Name = "lblUpdatedAt";
            this.lblUpdatedAt.Size = new System.Drawing.Size(450, 25);
            this.lblUpdatedAt.TabIndex = 9;
            this.lblUpdatedAt.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblActive
            // 
            this.lblActive.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblActive.ForeColor = System.Drawing.Color.Gray;
            this.lblActive.Location = new System.Drawing.Point(738, 11);
            this.lblActive.Name = "lblActive";
            this.lblActive.Size = new System.Drawing.Size(300, 25);
            this.lblActive.TabIndex = 8;
            this.lblActive.Text = "وضعیت: Prompt انتخاب نشده";
            // 
            // cmbPrompts
            // 
            this.cmbPrompts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbPrompts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPrompts.Location = new System.Drawing.Point(30, 75);
            this.cmbPrompts.Name = "cmbPrompts";
            this.cmbPrompts.Size = new System.Drawing.Size(1315, 26);
            this.cmbPrompts.TabIndex = 2;
            this.cmbPrompts.SelectedIndexChanged += new System.EventHandler(this.cmbPrompts_SelectedIndexChanged);
            // 
            // cmbPromptType
            // 
            this.cmbPromptType.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbPromptType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPromptType.Items.AddRange(new object[] {
            "System",
            "Analyzer"});
            this.cmbPromptType.Location = new System.Drawing.Point(30, 195);
            this.cmbPromptType.Name = "cmbPromptType";
            this.cmbPromptType.Size = new System.Drawing.Size(1315, 26);
            this.cmbPromptType.TabIndex = 6;
            // 
            // lblScope
            // 
            this.lblScope.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblScope.Location = new System.Drawing.Point(1355, 155);
            this.lblScope.Name = "lblScope";
            this.lblScope.Size = new System.Drawing.Size(150, 25);
            this.lblScope.TabIndex = 17;
            this.lblScope.Text = "کاربرد Prompt:";
            this.lblScope.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbScope
            // 
            this.cmbScope.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbScope.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbScope.Items.AddRange(new object[] {
            "دیتای RAG (چت با اسناد)",
            "چت بات عمومی (نقش ربات)"});
            this.cmbScope.Location = new System.Drawing.Point(30, 155);
            this.cmbScope.Name = "cmbScope";
            this.cmbScope.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbScope.Size = new System.Drawing.Size(1315, 26);
            this.cmbScope.TabIndex = 5;
            this.cmbScope.SelectedIndexChanged += new System.EventHandler(this.cmbScope_SelectedIndexChanged);
            // 
            // txtPromptKey
            // 
            this.txtPromptKey.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPromptKey.Location = new System.Drawing.Point(30, 115);
            this.txtPromptKey.MaxLength = 200;
            this.txtPromptKey.Name = "txtPromptKey";
            this.txtPromptKey.Size = new System.Drawing.Size(1315, 26);
            this.txtPromptKey.TabIndex = 4;
            // 
            // txtPrompt
            // 
            this.txtPrompt.AcceptsTab = true;
            this.txtPrompt.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPrompt.DetectUrls = false;
            this.txtPrompt.Font = new System.Drawing.Font("Tahoma", 10F);
            this.txtPrompt.Location = new System.Drawing.Point(30, 240);
            this.txtPrompt.MaxLength = 0;
            this.txtPrompt.Name = "txtPrompt";
            this.txtPrompt.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtPrompt.Size = new System.Drawing.Size(1475, 380);
            this.txtPrompt.TabIndex = 7;
            this.txtPrompt.Text = "";
            // 
            // btnNew
            // 
            this.btnNew.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNew.Location = new System.Drawing.Point(1355, 630);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(150, 38);
            this.btnNew.TabIndex = 10;
            this.btnNew.Text = "Prompt جدید";
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(120)))), ((int)(((byte)(80)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(3, 45);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(150, 38);
            this.btnSave.TabIndex = 11;
            this.btnSave.Text = "ذخیره";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(315, 45);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(150, 38);
            this.btnDelete.TabIndex = 13;
            this.btnDelete.Text = "حذف";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnSetActive
            // 
            this.btnSetActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(110)))), ((int)(((byte)(170)))));
            this.btnSetActive.Enabled = false;
            this.btnSetActive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetActive.ForeColor = System.Drawing.Color.White;
            this.btnSetActive.Location = new System.Drawing.Point(159, 45);
            this.btnSetActive.Name = "btnSetActive";
            this.btnSetActive.Size = new System.Drawing.Size(150, 38);
            this.btnSetActive.TabIndex = 12;
            this.btnSetActive.Text = "فعال‌سازی";
            this.btnSetActive.UseVisualStyleBackColor = false;
            this.btnSetActive.Click += new System.EventHandler(this.btnSetActive_Click);
            // 
            // btnReload
            // 
            this.btnReload.Location = new System.Drawing.Point(471, 45);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(150, 38);
            this.btnReload.TabIndex = 14;
            this.btnReload.Text = "بارگذاری مجدد";
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnReload);
            this.panel1.Controls.Add(this.btnDelete);
            this.panel1.Controls.Add(this.btnSetActive);
            this.panel1.Controls.Add(this.btnSave);
            this.panel1.Controls.Add(this.lblActive);
            this.panel1.Controls.Add(this.lblStatus);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel1.Location = new System.Drawing.Point(0, 674);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1555, 86);
            this.panel1.TabIndex = 16;
            // 
            // frmSystemPromptEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1555, 760);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblPromptList);
            this.Controls.Add(this.cmbPrompts);
            this.Controls.Add(this.lblKey);
            this.Controls.Add(this.txtPromptKey);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.cmbPromptType);
            this.Controls.Add(this.lblScope);
            this.Controls.Add(this.cmbScope);
            this.Controls.Add(this.txtPrompt);
            this.Controls.Add(this.lblUpdatedAt);
            this.Controls.Add(this.btnNew);
            this.Font = new System.Drawing.Font("Tahoma", 9F);
            this.MinimumSize = new System.Drawing.Size(850, 650);
            this.Name = "frmSystemPromptEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "مدیریت System Prompt و Analyzer Prompt";
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Panel panel1;
    }
}
