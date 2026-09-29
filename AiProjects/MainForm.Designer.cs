
namespace AiProjects {
    partial class MainForm {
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.customTaskbar = new System.Windows.Forms.Panel();
            this.taskbarFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.customTaskbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // customTaskbar
            // 
            this.customTaskbar.Controls.Add(this.taskbarFlow);
            this.customTaskbar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.customTaskbar.Location = new System.Drawing.Point(0, 398);
            this.customTaskbar.Name = "customTaskbar";
            this.customTaskbar.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.customTaskbar.Size = new System.Drawing.Size(800, 52);
            this.customTaskbar.TabIndex = 1;
            this.customTaskbar.Paint += new System.Windows.Forms.PaintEventHandler(this.CustomTaskbar_Paint);
            // 
            // taskbarFlow
            // 
            this.taskbarFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.taskbarFlow.Location = new System.Drawing.Point(8, 6);
            this.taskbarFlow.Name = "taskbarFlow";
            this.taskbarFlow.Size = new System.Drawing.Size(784, 40);
            this.taskbarFlow.TabIndex = 0;
            this.taskbarFlow.WrapContents = false;
            this.taskbarFlow.Resize += new System.EventHandler(this.TaskbarFlow_Resize);
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.Location = new System.Drawing.Point(0, 24);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(800, 374);
            this.mainPanel.TabIndex = 2;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.customTaskbar);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.Text = "MainForm";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.customTaskbar.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.Panel customTaskbar;
        private System.Windows.Forms.FlowLayoutPanel taskbarFlow;
        private System.Windows.Forms.Panel mainPanel;
    }
}