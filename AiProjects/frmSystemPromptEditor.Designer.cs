namespace AiProjects
{
    partial class frmSystemPromptEditor
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblKey;
        private System.Windows.Forms.Label lblPromptList;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblUpdatedAt;
        private System.Windows.Forms.Label lblActive;

        private System.Windows.Forms.ComboBox cmbPrompts;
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
            this.lblKey = new System.Windows.Forms.Label();
            this.lblPromptList = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblUpdatedAt = new System.Windows.Forms.Label();
            this.lblActive = new System.Windows.Forms.Label();
            this.cmbPrompts = new System.Windows.Forms.ComboBox();
            this.txtPromptKey = new System.Windows.Forms.TextBox();
            this.txtPrompt = new System.Windows.Forms.RichTextBox();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSetActive = new System.Windows.Forms.Button();
            this.btnReload = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(60)))), ((int)(((byte)(90)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1651, 55);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "مدیریت دستورالعمل‌های هوش مصنوعی";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKey
            // 
            this.lblKey.Location = new System.Drawing.Point(27, 115);
            this.lblKey.Name = "lblKey";
            this.lblKey.Size = new System.Drawing.Size(150, 25);
            this.lblKey.TabIndex = 3;
            this.lblKey.Text = "کلید Prompt:";
            this.lblKey.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblPromptList
            // 
            this.lblPromptList.Location = new System.Drawing.Point(27, 75);
            this.lblPromptList.Name = "lblPromptList";
            this.lblPromptList.Size = new System.Drawing.Size(150, 25);
            this.lblPromptList.TabIndex = 1;
            this.lblPromptList.Text = "انتخاب System Prompt:";
            this.lblPromptList.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblStatus.ForeColor = System.Drawing.Color.DimGray;
            this.lblStatus.Location = new System.Drawing.Point(30, 620);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(260, 30);
            this.lblStatus.TabIndex = 13;
            this.lblStatus.Text = "آماده";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblUpdatedAt
            // 
            this.lblUpdatedAt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblUpdatedAt.Location = new System.Drawing.Point(340, 565);
            this.lblUpdatedAt.Name = "lblUpdatedAt";
            this.lblUpdatedAt.Size = new System.Drawing.Size(400, 25);
            this.lblUpdatedAt.TabIndex = 7;
            this.lblUpdatedAt.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblActive
            // 
            this.lblActive.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblActive.ForeColor = System.Drawing.Color.Gray;
            this.lblActive.Location = new System.Drawing.Point(30, 565);
            this.lblActive.Name = "lblActive";
            this.lblActive.Size = new System.Drawing.Size(300, 25);
            this.lblActive.TabIndex = 6;
            this.lblActive.Text = "وضعیت: Prompt انتخاب نشده";
            // 
            // cmbPrompts
            // 
            this.cmbPrompts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbPrompts.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPrompts.Location = new System.Drawing.Point(183, 75);
            this.cmbPrompts.Name = "cmbPrompts";
            this.cmbPrompts.Size = new System.Drawing.Size(485, 26);
            this.cmbPrompts.TabIndex = 2;
            this.cmbPrompts.SelectedIndexChanged += new System.EventHandler(this.cmbPrompts_SelectedIndexChanged);
            // 
            // txtPromptKey
            // 
            this.txtPromptKey.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPromptKey.Location = new System.Drawing.Point(183, 115);
            this.txtPromptKey.MaxLength = 200;
            this.txtPromptKey.Name = "txtPromptKey";
            this.txtPromptKey.Size = new System.Drawing.Size(485, 26);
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
            this.txtPrompt.Location = new System.Drawing.Point(30, 155);
            this.txtPrompt.Name = "txtPrompt";
            this.txtPrompt.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtPrompt.Size = new System.Drawing.Size(1591, 400);
            this.txtPrompt.TabIndex = 5;
            this.txtPrompt.Text = "";
            // 
            // btnNew
            // 
            this.btnNew.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNew.Location = new System.Drawing.Point(1471, 565);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(150, 38);
            this.btnNew.TabIndex = 8;
            this.btnNew.Text = "Prompt جدید";
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(120)))), ((int)(((byte)(80)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(820, 610);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(150, 38);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "ذخیره";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(480, 610);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(150, 38);
            this.btnDelete.TabIndex = 11;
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
            this.btnSetActive.Location = new System.Drawing.Point(650, 610);
            this.btnSetActive.Name = "btnSetActive";
            this.btnSetActive.Size = new System.Drawing.Size(150, 38);
            this.btnSetActive.TabIndex = 10;
            this.btnSetActive.Text = "فعال‌سازی";
            this.btnSetActive.UseVisualStyleBackColor = false;
            this.btnSetActive.Click += new System.EventHandler(this.btnSetActive_Click);
            // 
            // btnReload
            // 
            this.btnReload.Location = new System.Drawing.Point(310, 610);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(150, 38);
            this.btnReload.TabIndex = 12;
            this.btnReload.Text = "بارگذاری مجدد";
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);
            // 
            // frmSystemPromptEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1651, 720);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblPromptList);
            this.Controls.Add(this.cmbPrompts);
            this.Controls.Add(this.lblKey);
            this.Controls.Add(this.txtPromptKey);
            this.Controls.Add(this.txtPrompt);
            this.Controls.Add(this.lblActive);
            this.Controls.Add(this.lblUpdatedAt);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnSetActive);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnReload);
            this.Controls.Add(this.lblStatus);
            this.Font = new System.Drawing.Font("Tahoma", 9F);
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "frmSystemPromptEditor";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "مدیریت System Prompt";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}