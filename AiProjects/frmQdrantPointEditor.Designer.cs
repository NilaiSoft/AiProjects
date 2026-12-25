namespace AiProjects
{
    partial class frmQdrantPointEditor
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
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblFileName = new System.Windows.Forms.Label();
            this.txtFileName = new System.Windows.Forms.TextBox();
            this.lblBatch = new System.Windows.Forms.Label();
            this.txtBatchId = new System.Windows.Forms.TextBox();
            this.lblIndex = new System.Windows.Forms.Label();
            this.numIndex = new System.Windows.Forms.NumericUpDown();
            this.lblDate = new System.Windows.Forms.Label();
            this.txtDate = new System.Windows.Forms.TextBox();
            this.lblContent = new System.Windows.Forms.Label();
            this.txtContent = new System.Windows.Forms.TextBox();
            this.lblExtra = new System.Windows.Forms.Label();
            this.txtExtra = new System.Windows.Forms.TextBox();
            this.chkReembed = new System.Windows.Forms.CheckBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numIndex)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(20, 29, 53);
            this.pnlTop.Controls.Add(this.lblSubTitle);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(700, 66);
            this.pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Padding = new System.Windows.Forms.Padding(20, 10, 20, 0);
            this.lblTitle.Size = new System.Drawing.Size(700, 36);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "ویرایش چانک";
            // 
            // lblSubTitle
            // 
            this.lblSubTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSubTitle.Font = new System.Drawing.Font("Consolas", 9F);
            this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(150, 160, 185);
            this.lblSubTitle.Location = new System.Drawing.Point(0, 36);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Padding = new System.Windows.Forms.Padding(20, 0, 20, 0);
            this.lblSubTitle.Size = new System.Drawing.Size(700, 30);
            this.lblSubTitle.TabIndex = 1;
            this.lblSubTitle.Text = "ID";
            // 
            // lblFileName
            // 
            this.lblFileName.Location = new System.Drawing.Point(360, 82);
            this.lblFileName.Name = "lblFileName";
            this.lblFileName.Size = new System.Drawing.Size(320, 20);
            this.lblFileName.TabIndex = 1;
            this.lblFileName.Text = "نام فایل (file_name)";
            // 
            // txtFileName
            // 
            this.txtFileName.Location = new System.Drawing.Point(360, 104);
            this.txtFileName.Name = "txtFileName";
            this.txtFileName.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtFileName.Size = new System.Drawing.Size(320, 24);
            this.txtFileName.TabIndex = 2;
            // 
            // lblBatch
            // 
            this.lblBatch.Location = new System.Drawing.Point(20, 82);
            this.lblBatch.Name = "lblBatch";
            this.lblBatch.Size = new System.Drawing.Size(320, 20);
            this.lblBatch.TabIndex = 3;
            this.lblBatch.Text = "شناسهٔ دسته (batch_id)";
            // 
            // txtBatchId
            // 
            this.txtBatchId.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtBatchId.Location = new System.Drawing.Point(20, 104);
            this.txtBatchId.Name = "txtBatchId";
            this.txtBatchId.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtBatchId.Size = new System.Drawing.Size(320, 24);
            this.txtBatchId.TabIndex = 4;
            // 
            // lblIndex
            // 
            this.lblIndex.Location = new System.Drawing.Point(360, 142);
            this.lblIndex.Name = "lblIndex";
            this.lblIndex.Size = new System.Drawing.Size(320, 20);
            this.lblIndex.TabIndex = 5;
            this.lblIndex.Text = "شمارهٔ چانک (chunk_index)";
            // 
            // numIndex
            // 
            this.numIndex.Location = new System.Drawing.Point(540, 164);
            this.numIndex.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.numIndex.Name = "numIndex";
            this.numIndex.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.numIndex.Size = new System.Drawing.Size(140, 24);
            this.numIndex.TabIndex = 6;
            // 
            // lblDate
            // 
            this.lblDate.Location = new System.Drawing.Point(20, 142);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(320, 20);
            this.lblDate.TabIndex = 7;
            this.lblDate.Text = "تاریخ (date)";
            // 
            // txtDate
            // 
            this.txtDate.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtDate.Location = new System.Drawing.Point(20, 164);
            this.txtDate.Name = "txtDate";
            this.txtDate.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtDate.Size = new System.Drawing.Size(320, 24);
            this.txtDate.TabIndex = 8;
            // 
            // lblContent
            // 
            this.lblContent.Location = new System.Drawing.Point(20, 204);
            this.lblContent.Name = "lblContent";
            this.lblContent.Size = new System.Drawing.Size(660, 20);
            this.lblContent.TabIndex = 9;
            this.lblContent.Text = "متن چانک (content)";
            // 
            // txtContent
            // 
            this.txtContent.AcceptsReturn = true;
            this.txtContent.Font = new System.Drawing.Font("Tahoma", 10F);
            this.txtContent.Location = new System.Drawing.Point(20, 226);
            this.txtContent.Multiline = true;
            this.txtContent.Name = "txtContent";
            this.txtContent.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtContent.Size = new System.Drawing.Size(660, 210);
            this.txtContent.TabIndex = 10;
            // 
            // lblExtra
            // 
            this.lblExtra.Location = new System.Drawing.Point(20, 446);
            this.lblExtra.Name = "lblExtra";
            this.lblExtra.Size = new System.Drawing.Size(660, 20);
            this.lblExtra.TabIndex = 11;
            this.lblExtra.Text = "فیلدهای دیگر (JSON، اختیاری)";
            // 
            // txtExtra
            // 
            this.txtExtra.AcceptsReturn = true;
            this.txtExtra.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.txtExtra.Location = new System.Drawing.Point(20, 468);
            this.txtExtra.Multiline = true;
            this.txtExtra.Name = "txtExtra";
            this.txtExtra.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtExtra.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtExtra.Size = new System.Drawing.Size(660, 74);
            this.txtExtra.TabIndex = 12;
            // 
            // chkReembed
            // 
            this.chkReembed.Location = new System.Drawing.Point(20, 552);
            this.chkReembed.Name = "chkReembed";
            this.chkReembed.Size = new System.Drawing.Size(660, 24);
            this.chkReembed.TabIndex = 13;
            this.chkReembed.Text = "ساخت دوبارهٔ بردار (Embedding) از متن";
            this.chkReembed.UseVisualStyleBackColor = true;
            // 
            // lblStatus
            // 
            this.lblStatus.ForeColor = System.Drawing.Color.DimGray;
            this.lblStatus.Location = new System.Drawing.Point(20, 582);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(660, 22);
            this.lblStatus.TabIndex = 14;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(220, 36, 76);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(560, 612);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 38);
            this.btnSave.TabIndex = 15;
            this.btnSave.Text = "ذخیره";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Location = new System.Drawing.Point(430, 612);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(120, 38);
            this.btnCancel.TabIndex = 16;
            this.btnCancel.Text = "انصراف";
            this.btnCancel.UseVisualStyleBackColor = true;
            // 
            // frmQdrantPointEditor
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(700, 668);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.chkReembed);
            this.Controls.Add(this.txtExtra);
            this.Controls.Add(this.lblExtra);
            this.Controls.Add(this.txtContent);
            this.Controls.Add(this.lblContent);
            this.Controls.Add(this.txtDate);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.numIndex);
            this.Controls.Add(this.lblIndex);
            this.Controls.Add(this.txtBatchId);
            this.Controls.Add(this.lblBatch);
            this.Controls.Add(this.txtFileName);
            this.Controls.Add(this.lblFileName);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Tahoma", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmQdrantPointEditor";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "ویرایش چانک";
            this.pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numIndex)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblFileName;
        private System.Windows.Forms.TextBox txtFileName;
        private System.Windows.Forms.Label lblBatch;
        private System.Windows.Forms.TextBox txtBatchId;
        private System.Windows.Forms.Label lblIndex;
        private System.Windows.Forms.NumericUpDown numIndex;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.TextBox txtDate;
        private System.Windows.Forms.Label lblContent;
        private System.Windows.Forms.TextBox txtContent;
        private System.Windows.Forms.Label lblExtra;
        private System.Windows.Forms.TextBox txtExtra;
        private System.Windows.Forms.CheckBox chkReembed;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
