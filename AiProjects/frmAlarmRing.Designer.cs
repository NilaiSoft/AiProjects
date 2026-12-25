namespace AiProjects
{
    partial class frmAlarmRing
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblLate = new System.Windows.Forms.Label();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnSnooze5 = new System.Windows.Forms.Button();
            this.btnSnooze30 = new System.Windows.Forms.Button();
            this.pnlTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(220, 36, 76);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(480, 70);
            this.pnlTop.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(480, 70);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "⏰ آلارم!";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMessage
            // 
            this.lblMessage.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.lblMessage.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            this.lblMessage.Location = new System.Drawing.Point(24, 88);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(432, 72);
            this.lblMessage.TabIndex = 1;
            this.lblMessage.Text = "آلارم";
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTime
            // 
            this.lblTime.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lblTime.Location = new System.Drawing.Point(24, 164);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(432, 24);
            this.lblTime.TabIndex = 2;
            this.lblTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblLate
            // 
            this.lblLate.ForeColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.lblLate.Location = new System.Drawing.Point(24, 190);
            this.lblLate.Name = "lblLate";
            this.lblLate.Size = new System.Drawing.Size(432, 22);
            this.lblLate.TabIndex = 3;
            this.lblLate.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnStop
            // 
            this.btnStop.BackColor = System.Drawing.Color.FromArgb(20, 29, 53);
            this.btnStop.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStop.FlatAppearance.BorderSize = 0;
            this.btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStop.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnStop.ForeColor = System.Drawing.Color.White;
            this.btnStop.Location = new System.Drawing.Point(24, 226);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(432, 44);
            this.btnStop.TabIndex = 4;
            this.btnStop.Text = "قطع آلارم";
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnSnooze5
            // 
            this.btnSnooze5.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSnooze5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSnooze5.Location = new System.Drawing.Point(244, 280);
            this.btnSnooze5.Name = "btnSnooze5";
            this.btnSnooze5.Size = new System.Drawing.Size(212, 38);
            this.btnSnooze5.TabIndex = 5;
            this.btnSnooze5.Text = "۵ دقیقه دیگر یادآوری کن";
            this.btnSnooze5.UseVisualStyleBackColor = true;
            this.btnSnooze5.Click += new System.EventHandler(this.btnSnooze5_Click);
            // 
            // btnSnooze30
            // 
            this.btnSnooze30.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSnooze30.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSnooze30.Location = new System.Drawing.Point(24, 280);
            this.btnSnooze30.Name = "btnSnooze30";
            this.btnSnooze30.Size = new System.Drawing.Size(212, 38);
            this.btnSnooze30.TabIndex = 6;
            this.btnSnooze30.Text = "۳۰ دقیقه دیگر یادآوری کن";
            this.btnSnooze30.UseVisualStyleBackColor = true;
            this.btnSnooze30.Click += new System.EventHandler(this.btnSnooze30_Click);
            // 
            // frmAlarmRing
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(480, 340);
            this.Controls.Add(this.btnSnooze30);
            this.Controls.Add(this.btnSnooze5);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.lblLate);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Tahoma", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAlarmRing";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "آلارم";
            this.TopMost = true;
            this.pnlTop.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblLate;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnSnooze5;
        private System.Windows.Forms.Button btnSnooze30;
    }
}
