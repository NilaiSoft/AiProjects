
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

            this.txtPromptKey = new System.Windows.Forms.TextBox();
            this.txtPrompt = new System.Windows.Forms.RichTextBox();

            this.btnNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSetActive = new System.Windows.Forms.Button();
            this.btnReload = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // =====================================
            // FORM
            // =====================================

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;

            this.ClientSize = new System.Drawing.Size(1050, 760);
            this.MinimumSize = new System.Drawing.Size(850, 650);

            this.StartPosition =
                System.Windows.Forms.FormStartPosition.CenterScreen;

            this.Text = "مدیریت System Prompt و Analyzer Prompt";

            this.BackColor = System.Drawing.Color.WhiteSmoke;

            this.RightToLeft =
                System.Windows.Forms.RightToLeft.Yes;

            this.RightToLeftLayout = true;

            this.Font = new System.Drawing.Font("Tahoma", 9F);

            // =====================================
            // TITLE
            // =====================================

            this.lblTitle.Dock =
                System.Windows.Forms.DockStyle.Top;

            this.lblTitle.Height = 55;

            this.lblTitle.Text =
                "مدیریت دستورالعمل‌های هوش مصنوعی";

            this.lblTitle.TextAlign =
                System.Drawing.ContentAlignment.MiddleCenter;

            this.lblTitle.Font = new System.Drawing.Font(
                "Tahoma", 13F,
                System.Drawing.FontStyle.Bold);

            this.lblTitle.ForeColor =
                System.Drawing.Color.FromArgb(40, 60, 90);

            // =====================================
            // PROMPT LIST
            // =====================================

            this.lblPromptList.Text = "Promptهای ثبت‌شده:";

            this.lblPromptList.Location =
                new System.Drawing.Point(850, 75);

            this.lblPromptList.Size =
                new System.Drawing.Size(150, 25);

            this.lblPromptList.TextAlign =
                System.Drawing.ContentAlignment.MiddleRight;

            this.cmbPrompts.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.cmbPrompts.Location =
                new System.Drawing.Point(30, 75);

            this.cmbPrompts.Size =
                new System.Drawing.Size(810, 28);

            this.cmbPrompts.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            this.cmbPrompts.SelectedIndexChanged +=
                new System.EventHandler(
                    this.cmbPrompts_SelectedIndexChanged);

            // =====================================
            // PROMPT KEY
            // =====================================

            this.lblKey.Text = "کلید Prompt:";

            this.lblKey.Location =
                new System.Drawing.Point(850, 115);

            this.lblKey.Size =
                new System.Drawing.Size(150, 25);

            this.lblKey.TextAlign =
                System.Drawing.ContentAlignment.MiddleRight;

            this.txtPromptKey.Location =
                new System.Drawing.Point(30, 115);

            this.txtPromptKey.Size =
                new System.Drawing.Size(810, 25);

            this.txtPromptKey.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            this.txtPromptKey.MaxLength = 200;

            // =====================================
            // PROMPT TYPE
            // =====================================

            this.lblType.Text = "نوع Prompt:";

            this.lblType.Location =
                new System.Drawing.Point(850, 155);

            this.lblType.Size =
                new System.Drawing.Size(150, 25);

            this.lblType.TextAlign =
                System.Drawing.ContentAlignment.MiddleRight;

            this.cmbPromptType.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.cmbPromptType.Items.AddRange(
                new object[]
                {
                    "System",
                    "Analyzer"
                });

            this.cmbPromptType.SelectedIndex = 0;

            this.cmbPromptType.Location =
                new System.Drawing.Point(30, 155);

            this.cmbPromptType.Size =
                new System.Drawing.Size(810, 28);

            this.cmbPromptType.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            // =====================================
            // PROMPT EDITOR
            // =====================================

            this.txtPrompt.Location =
                new System.Drawing.Point(30, 200);

            this.txtPrompt.Size =
                new System.Drawing.Size(970, 420);

            this.txtPrompt.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            this.txtPrompt.Font =
                new System.Drawing.Font("Tahoma", 10F);

            this.txtPrompt.RightToLeft =
                System.Windows.Forms.RightToLeft.Yes;

            this.txtPrompt.WordWrap = true;

            this.txtPrompt.AcceptsTab = true;

            this.txtPrompt.MaxLength = 0;

            this.txtPrompt.ScrollBars =
                System.Windows.Forms.RichTextBoxScrollBars.Both;

            this.txtPrompt.DetectUrls = false;

            // =====================================
            // ACTIVE STATUS
            // =====================================

            this.lblActive.Location =
                new System.Drawing.Point(30, 630);

            this.lblActive.Size =
                new System.Drawing.Size(300, 25);

            this.lblActive.Text =
                "وضعیت: Prompt انتخاب نشده";

            this.lblActive.ForeColor =
                System.Drawing.Color.Gray;

            this.lblActive.Anchor =
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left;

            // =====================================
            // UPDATED AT
            // =====================================

            this.lblUpdatedAt.Location =
                new System.Drawing.Point(340, 630);

            this.lblUpdatedAt.Size =
                new System.Drawing.Size(450, 25);

            this.lblUpdatedAt.TextAlign =
                System.Drawing.ContentAlignment.MiddleRight;

            this.lblUpdatedAt.Anchor =
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left;

            // =====================================
            // NEW BUTTON
            // =====================================

            this.btnNew.Text = "Prompt جدید";

            this.btnNew.Location =
                new System.Drawing.Point(850, 630);

            this.btnNew.Size =
                new System.Drawing.Size(150, 38);

            this.btnNew.Anchor =
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnNew.Click +=
                new System.EventHandler(this.btnNew_Click);

            // =====================================
            // SAVE BUTTON
            // =====================================

            this.btnSave.Text = "ذخیره";

            this.btnSave.Location =
                new System.Drawing.Point(850, 680);

            this.btnSave.Size =
                new System.Drawing.Size(150, 38);

            this.btnSave.BackColor =
                System.Drawing.Color.FromArgb(35, 120, 80);

            this.btnSave.ForeColor =
                System.Drawing.Color.White;

            this.btnSave.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnSave.Click +=
                new System.EventHandler(this.btnSave_Click);

            // =====================================
            // ACTIVE BUTTON
            // =====================================

            this.btnSetActive.Text = "فعال‌سازی";

            this.btnSetActive.Location =
                new System.Drawing.Point(680, 680);

            this.btnSetActive.Size =
                new System.Drawing.Size(150, 38);

            this.btnSetActive.BackColor =
                System.Drawing.Color.FromArgb(40, 110, 170);

            this.btnSetActive.ForeColor =
                System.Drawing.Color.White;

            this.btnSetActive.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnSetActive.Enabled = false;

            this.btnSetActive.Click +=
                new System.EventHandler(this.btnSetActive_Click);

            // =====================================
            // DELETE BUTTON
            // =====================================

            this.btnDelete.Text = "حذف";

            this.btnDelete.Location =
                new System.Drawing.Point(510, 680);

            this.btnDelete.Size =
                new System.Drawing.Size(150, 38);

            this.btnDelete.BackColor =
                System.Drawing.Color.FromArgb(180, 55, 55);

            this.btnDelete.ForeColor =
                System.Drawing.Color.White;

            this.btnDelete.FlatStyle =
                System.Windows.Forms.FlatStyle.Flat;

            this.btnDelete.Click +=
                new System.EventHandler(this.btnDelete_Click);

            // =====================================
            // RELOAD BUTTON
            // =====================================

            this.btnReload.Text = "بارگذاری مجدد";

            this.btnReload.Location =
                new System.Drawing.Point(340, 680);

            this.btnReload.Size =
                new System.Drawing.Size(150, 38);

            this.btnReload.Click +=
                new System.EventHandler(this.btnReload_Click);

            // =====================================
            // STATUS
            // =====================================

            this.lblStatus.Location =
                new System.Drawing.Point(30, 685);

            this.lblStatus.Size =
                new System.Drawing.Size(280, 30);

            this.lblStatus.Text = "آماده";

            this.lblStatus.ForeColor =
                System.Drawing.Color.DimGray;

            this.lblStatus.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            this.lblStatus.Anchor =
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left;

            // =====================================
            // ADD CONTROLS
            // =====================================

            this.Controls.Add(this.lblTitle);

            this.Controls.Add(this.lblPromptList);
            this.Controls.Add(this.cmbPrompts);

            this.Controls.Add(this.lblKey);
            this.Controls.Add(this.txtPromptKey);

            this.Controls.Add(this.lblType);
            this.Controls.Add(this.cmbPromptType);

            this.Controls.Add(this.txtPrompt);

            this.Controls.Add(this.lblActive);
            this.Controls.Add(this.lblUpdatedAt);

            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnSetActive);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnReload);

            this.Controls.Add(this.lblStatus);

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
