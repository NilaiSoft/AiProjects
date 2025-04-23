using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AiProjects {
    public partial class frmMonitoring : Form {
        private PerformanceCounter cpuCounter;
        private Timer timer;
        public frmMonitoring() {
            InitializeComponent();

            // تنظیم PerformanceCounter برای مانیتورینگ CPU
            cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");

            // تنظیم تایمر
            timer = new Timer();
            timer.Interval = 1000; // هر ۱ ثانیه
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e) {
            float cpuUsage = cpuCounter.NextValue(); // گرفتن مقدار استفاده از CPU
            progressBar1.Value = (int)cpuUsage; // نمایش در ProgressBar
            cpuUsageLabel.Text = ($"استفاده از CPU: {cpuUsage:F2}%").Replace("/",","); // نمایش مقدار
        }
    }
}
