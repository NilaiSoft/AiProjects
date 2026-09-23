
namespace AiProjects {
    partial class frmSpeakFromText {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            this.txtText = new System.Windows.Forms.TextBox();
            this.btnSpeaking = new System.Windows.Forms.Button();
            this.lblRateValue = new System.Windows.Forms.Label();
            this.lblVolumValue = new System.Windows.Forms.Label();
            this.tbVolume = new System.Windows.Forms.TrackBar();
            this.tbRate = new System.Windows.Forms.TrackBar();
            ((System.ComponentModel.ISupportInitialize)(this.tbVolume)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbRate)).BeginInit();
            this.SuspendLayout();
            // 
            // txtText
            // 
            this.txtText.Dock = System.Windows.Forms.DockStyle.Top;
            this.txtText.Location = new System.Drawing.Point(0, 0);
            this.txtText.Multiline = true;
            this.txtText.Name = "txtText";
            this.txtText.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtText.Size = new System.Drawing.Size(800, 274);
            this.txtText.TabIndex = 0;
            // 
            // btnSpeaking
            // 
            this.btnSpeaking.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnSpeaking.Location = new System.Drawing.Point(0, 513);
            this.btnSpeaking.Name = "btnSpeaking";
            this.btnSpeaking.Size = new System.Drawing.Size(800, 61);
            this.btnSpeaking.TabIndex = 1;
            this.btnSpeaking.Text = "Speaking ";
            this.btnSpeaking.UseVisualStyleBackColor = true;
            this.btnSpeaking.Click += new System.EventHandler(this.btnSpeaking_Click);
            // 
            // lblRateValue
            // 
            this.lblRateValue.AutoSize = true;
            this.lblRateValue.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblRateValue.Location = new System.Drawing.Point(0, 455);
            this.lblRateValue.Name = "lblRateValue";
            this.lblRateValue.Size = new System.Drawing.Size(35, 13);
            this.lblRateValue.TabIndex = 4;
            this.lblRateValue.Text = "label1";
            // 
            // lblVolumValue
            // 
            this.lblVolumValue.AutoSize = true;
            this.lblVolumValue.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblVolumValue.Location = new System.Drawing.Point(0, 397);
            this.lblVolumValue.Name = "lblVolumValue";
            this.lblVolumValue.Size = new System.Drawing.Size(35, 13);
            this.lblVolumValue.TabIndex = 5;
            this.lblVolumValue.Text = "label2";
            // 
            // tbVolume
            // 
            this.tbVolume.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::AiProjects.Properties.Settings.Default, "TrackBarVolumValue", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.tbVolume.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tbVolume.Location = new System.Drawing.Point(0, 410);
            this.tbVolume.Maximum = 100;
            this.tbVolume.Name = "tbVolume";
            this.tbVolume.Size = new System.Drawing.Size(800, 45);
            this.tbVolume.TabIndex = 2;
            this.tbVolume.Value = global::AiProjects.Properties.Settings.Default.TrackBarVolumValue;
            this.tbVolume.Scroll += new System.EventHandler(this.tbVolume_Scroll);
            // 
            // tbRate
            // 
            this.tbRate.DataBindings.Add(new System.Windows.Forms.Binding("Value", global::AiProjects.Properties.Settings.Default, "TrackBarRateValue", true, System.Windows.Forms.DataSourceUpdateMode.OnPropertyChanged));
            this.tbRate.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tbRate.Location = new System.Drawing.Point(0, 468);
            this.tbRate.Minimum = -10;
            this.tbRate.Name = "tbRate";
            this.tbRate.Size = new System.Drawing.Size(800, 45);
            this.tbRate.TabIndex = 3;
            this.tbRate.Value = global::AiProjects.Properties.Settings.Default.TrackBarRateValue;
            this.tbRate.Scroll += new System.EventHandler(this.tbRate_Scroll);
            // 
            // frmSpeakFromText
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 574);
            this.Controls.Add(this.lblVolumValue);
            this.Controls.Add(this.tbVolume);
            this.Controls.Add(this.txtText);
            this.Controls.Add(this.lblRateValue);
            this.Controls.Add(this.tbRate);
            this.Controls.Add(this.btnSpeaking);
            this.Name = "frmSpeakFromText";
            this.Text = "WathsAppMessage";
            ((System.ComponentModel.ISupportInitialize)(this.tbVolume)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbRate)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtText;
        private System.Windows.Forms.Button btnSpeaking;
        private System.Windows.Forms.TrackBar tbVolume;
        private System.Windows.Forms.TrackBar tbRate;
        private System.Windows.Forms.Label lblRateValue;
        private System.Windows.Forms.Label lblVolumValue;
    }
}