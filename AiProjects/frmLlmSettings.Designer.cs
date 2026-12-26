namespace AiProjects
{
    partial class frmLlmSettings
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLlmSettings));
            this.lblList = new System.Windows.Forms.Label();
            this.lstModels = new System.Windows.Forms.ListBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnActivate = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblUrl = new System.Windows.Forms.Label();
            this.txtUrl = new System.Windows.Forms.TextBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.cmbModel = new System.Windows.Forms.ComboBox();
            this.btnLoadModels = new System.Windows.Forms.Button();
            this.lblKey = new System.Windows.Forms.Label();
            this.txtKey = new System.Windows.Forms.TextBox();
            this.chkShowKey = new System.Windows.Forms.CheckBox();
            this.chkStreamAnswer = new System.Windows.Forms.CheckBox();
            this.chkAlarmAgent = new System.Windows.Forms.CheckBox();
            this.chkAlarmMcp = new System.Windows.Forms.CheckBox();
            this.lblMcpUrl = new System.Windows.Forms.Label();
            this.txtMcpUrl = new System.Windows.Forms.TextBox();
            this.chkWindowsAlarm = new System.Windows.Forms.CheckBox();
            this.lblKind = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblNote = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnTest = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblList
            // 
            this.lblList.Location = new System.Drawing.Point(520, 10);
            this.lblList.Name = "lblList";
            this.lblList.Size = new System.Drawing.Size(230, 22);
            this.lblList.TabIndex = 0;
            this.lblList.Text = "لیست مدل‌ها (✓ = مدل فعال)";
            // 
            // lstModels
            // 
            this.lstModels.FormattingEnabled = true;
            this.lstModels.ItemHeight = 18;
            this.lstModels.Location = new System.Drawing.Point(520, 34);
            this.lstModels.Name = "lstModels";
            this.lstModels.Size = new System.Drawing.Size(230, 274);
            this.lstModels.TabIndex = 1;
            this.lstModels.SelectedIndexChanged += new System.EventHandler(this.lstModels_SelectedIndexChanged);
            this.lstModels.Format += new System.Windows.Forms.ListControlConvertEventHandler(this.lstModels_Format);
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(660, 340);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(90, 28);
            this.btnAdd.TabIndex = 2;
            this.btnAdd.Text = "افزودن";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(564, 340);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(90, 28);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "حذف";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnActivate
            // 
            this.btnActivate.Location = new System.Drawing.Point(520, 374);
            this.btnActivate.Name = "btnActivate";
            this.btnActivate.Size = new System.Drawing.Size(230, 28);
            this.btnActivate.TabIndex = 4;
            this.btnActivate.Text = "فعال‌سازی این مدل";
            this.btnActivate.UseVisualStyleBackColor = true;
            this.btnActivate.Click += new System.EventHandler(this.btnActivate_Click);
            // 
            // lblName
            // 
            this.lblName.Location = new System.Drawing.Point(20, 34);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(480, 20);
            this.lblName.TabIndex = 5;
            this.lblName.Text = "عنوان (اختیاری)";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(20, 54);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(480, 26);
            this.txtName.TabIndex = 6;
            this.txtName.TextChanged += new System.EventHandler(this.Field_Changed);
            // 
            // lblUrl
            // 
            this.lblUrl.Location = new System.Drawing.Point(20, 88);
            this.lblUrl.Name = "lblUrl";
            this.lblUrl.Size = new System.Drawing.Size(480, 20);
            this.lblUrl.TabIndex = 7;
            this.lblUrl.Text = "آدرس کامل API (دقیقاً همان‌طور که سرویس‌دهنده داده؛ مثلاً با /chat/completions یا" +
    " /api/chat)";
            // 
            // txtUrl
            // 
            this.txtUrl.Location = new System.Drawing.Point(20, 108);
            this.txtUrl.Name = "txtUrl";
            this.txtUrl.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtUrl.Size = new System.Drawing.Size(480, 26);
            this.txtUrl.TabIndex = 8;
            this.txtUrl.TextChanged += new System.EventHandler(this.Field_Changed);
            // 
            // lblModel
            // 
            this.lblModel.Location = new System.Drawing.Point(20, 142);
            this.lblModel.Name = "lblModel";
            this.lblModel.Size = new System.Drawing.Size(480, 20);
            this.lblModel.TabIndex = 9;
            this.lblModel.Text = "نام مدل";
            // 
            // cmbModel
            // 
            this.cmbModel.FormattingEnabled = true;
            this.cmbModel.Location = new System.Drawing.Point(150, 162);
            this.cmbModel.Name = "cmbModel";
            this.cmbModel.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cmbModel.Size = new System.Drawing.Size(350, 26);
            this.cmbModel.TabIndex = 10;
            this.cmbModel.TextChanged += new System.EventHandler(this.Field_Changed);
            // 
            // btnLoadModels
            // 
            this.btnLoadModels.Location = new System.Drawing.Point(20, 161);
            this.btnLoadModels.Name = "btnLoadModels";
            this.btnLoadModels.Size = new System.Drawing.Size(124, 26);
            this.btnLoadModels.TabIndex = 11;
            this.btnLoadModels.Text = "لیست Ollama";
            this.btnLoadModels.UseVisualStyleBackColor = true;
            this.btnLoadModels.Click += new System.EventHandler(this.btnLoadModels_Click);
            // 
            // lblKey
            // 
            this.lblKey.Location = new System.Drawing.Point(20, 196);
            this.lblKey.Name = "lblKey";
            this.lblKey.Size = new System.Drawing.Size(480, 20);
            this.lblKey.TabIndex = 12;
            this.lblKey.Text = "توکن / کلید API (خالی = مدل کلید نمی‌خواهد)";
            // 
            // txtKey
            // 
            this.txtKey.Location = new System.Drawing.Point(20, 216);
            this.txtKey.Name = "txtKey";
            this.txtKey.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtKey.Size = new System.Drawing.Size(480, 26);
            this.txtKey.TabIndex = 13;
            this.txtKey.UseSystemPasswordChar = true;
            this.txtKey.TextChanged += new System.EventHandler(this.Field_Changed);
            // 
            // chkShowKey
            // 
            this.chkShowKey.Location = new System.Drawing.Point(300, 246);
            this.chkShowKey.Name = "chkShowKey";
            this.chkShowKey.Size = new System.Drawing.Size(200, 24);
            this.chkShowKey.TabIndex = 14;
            this.chkShowKey.Text = "نمایش کلید";
            this.chkShowKey.UseVisualStyleBackColor = true;
            this.chkShowKey.CheckedChanged += new System.EventHandler(this.chkShowKey_CheckedChanged);
            // 
            // chkStreamAnswer
            // 
            this.chkStreamAnswer.Location = new System.Drawing.Point(20, 462);
            this.chkStreamAnswer.Name = "chkStreamAnswer";
            this.chkStreamAnswer.Size = new System.Drawing.Size(370, 24);
            this.chkStreamAnswer.TabIndex = 21;
            this.chkStreamAnswer.Text = "نمایش تیکه‌تیکهٔ پاسخ هنگام نوشتن مدل (stream)";
            this.chkStreamAnswer.UseVisualStyleBackColor = true;
            // 
            // chkAlarmAgent
            // 
            this.chkAlarmAgent.Location = new System.Drawing.Point(20, 490);
            this.chkAlarmAgent.Name = "chkAlarmAgent";
            this.chkAlarmAgent.Size = new System.Drawing.Size(720, 24);
            this.chkAlarmAgent.TabIndex = 22;
            this.chkAlarmAgent.Text = "ایجنت آلارم در چت (مثلاً «فردا ساعت ۸ صبح آلارم بذار»؛ آلارم روی سیستم به صدا درمی‌آید)";
            this.chkAlarmAgent.UseVisualStyleBackColor = true;
            // 
            // chkAlarmMcp
            // 
            this.chkAlarmMcp.Location = new System.Drawing.Point(20, 520);
            this.chkAlarmMcp.Name = "chkAlarmMcp";
            this.chkAlarmMcp.Size = new System.Drawing.Size(720, 24);
            this.chkAlarmMcp.TabIndex = 23;
            this.chkAlarmMcp.Text = "فهم آزاد جملهٔ ایجنت‌ها (آلارم و ...) با MCP — مدل ابزار را خودش انتخاب می‌کند و باید tool-calling داشته باشد";
            this.chkAlarmMcp.UseVisualStyleBackColor = true;
            // 
            // lblMcpUrl
            // 
            this.lblMcpUrl.Location = new System.Drawing.Point(640, 552);
            this.lblMcpUrl.Name = "lblMcpUrl";
            this.lblMcpUrl.Size = new System.Drawing.Size(110, 24);
            this.lblMcpUrl.TabIndex = 24;
            this.lblMcpUrl.Text = "آدرس سرور MCP:";
            this.lblMcpUrl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtMcpUrl
            // 
            this.txtMcpUrl.Location = new System.Drawing.Point(20, 552);
            this.txtMcpUrl.Name = "txtMcpUrl";
            this.txtMcpUrl.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtMcpUrl.Size = new System.Drawing.Size(610, 24);
            this.txtMcpUrl.TabIndex = 25;
            // 
            // chkWindowsAlarm
            // 
            this.chkWindowsAlarm.Location = new System.Drawing.Point(20, 584);
            this.chkWindowsAlarm.Name = "chkWindowsAlarm";
            this.chkWindowsAlarm.Size = new System.Drawing.Size(720, 24);
            this.chkWindowsAlarm.TabIndex = 26;
            this.chkWindowsAlarm.Text = "ثبت آلارم در Task Scheduler ویندوز (حتی با بسته بودن برنامه زنگ می‌خورد و کامپیوتر را از خواب بیدار می‌کند)";
            this.chkWindowsAlarm.UseVisualStyleBackColor = true;
            // 
            // lblKind
            // 
            this.lblKind.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblKind.Location = new System.Drawing.Point(20, 278);
            this.lblKind.Name = "lblKind";
            this.lblKind.Size = new System.Drawing.Size(480, 40);
            this.lblKind.TabIndex = 15;
            // 
            // lblStatus
            // 
            this.lblStatus.Location = new System.Drawing.Point(20, 322);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(480, 80);
            this.lblStatus.TabIndex = 16;
            // 
            // lblNote
            // 
            this.lblNote.ForeColor = System.Drawing.Color.Firebrick;
            this.lblNote.Location = new System.Drawing.Point(20, 412);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(730, 36);
            this.lblNote.TabIndex = 17;
            this.lblNote.Text = resources.GetString("lblNote.Text");
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(640, 458);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 30);
            this.btnSave.TabIndex = 18;
            this.btnSave.Text = "ذخیره";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnTest
            // 
            this.btnTest.Location = new System.Drawing.Point(500, 458);
            this.btnTest.Name = "btnTest";
            this.btnTest.Size = new System.Drawing.Size(130, 30);
            this.btnTest.TabIndex = 19;
            this.btnTest.Text = "تست اتصال";
            this.btnTest.UseVisualStyleBackColor = true;
            this.btnTest.Click += new System.EventHandler(this.btnTest_Click);
            // 
            // btnClose
            // 
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.Location = new System.Drawing.Point(400, 458);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(90, 30);
            this.btnClose.TabIndex = 20;
            this.btnClose.Text = "بستن";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // frmLlmSettings
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(760, 620);
            this.Controls.Add(this.lblList);
            this.Controls.Add(this.lstModels);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnActivate);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblUrl);
            this.Controls.Add(this.txtUrl);
            this.Controls.Add(this.lblModel);
            this.Controls.Add(this.cmbModel);
            this.Controls.Add(this.btnLoadModels);
            this.Controls.Add(this.lblKey);
            this.Controls.Add(this.txtKey);
            this.Controls.Add(this.chkShowKey);
            this.Controls.Add(this.lblKind);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.chkStreamAnswer);
            this.Controls.Add(this.chkAlarmAgent);
            this.Controls.Add(this.chkAlarmMcp);
            this.Controls.Add(this.lblMcpUrl);
            this.Controls.Add(this.txtMcpUrl);
            this.Controls.Add(this.chkWindowsAlarm);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnTest);
            this.Controls.Add(this.btnClose);
            this.Font = new System.Drawing.Font("Tahoma", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmLlmSettings";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "مدل‌های زبانی";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblList;
        private System.Windows.Forms.ListBox lstModels;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnActivate;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblUrl;
        private System.Windows.Forms.TextBox txtUrl;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.ComboBox cmbModel;
        private System.Windows.Forms.Button btnLoadModels;
        private System.Windows.Forms.Label lblKey;
        private System.Windows.Forms.TextBox txtKey;
        private System.Windows.Forms.CheckBox chkShowKey;
        private System.Windows.Forms.CheckBox chkStreamAnswer;
        private System.Windows.Forms.CheckBox chkAlarmAgent;
        private System.Windows.Forms.CheckBox chkAlarmMcp;
        private System.Windows.Forms.Label lblMcpUrl;
        private System.Windows.Forms.TextBox txtMcpUrl;
        private System.Windows.Forms.CheckBox chkWindowsAlarm;
        private System.Windows.Forms.Label lblKind;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblNote;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnTest;
        private System.Windows.Forms.Button btnClose;
    }
}
