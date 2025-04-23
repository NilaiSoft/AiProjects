using System;
using System.Timers;

namespace AiProjects {
    public partial class frmRounder : System.Windows.Forms.Form {
        private Timer timer;
        private int remainingSeconds;
        private int cycleCount = 0;

        public frmRounder() {
            InitializeComponent();
            timer = new Timer(1000); // هر ۱۰۰۰ میلی‌ثانیه (۱ ثانیه)
            timer.Elapsed += Timer_Elapsed;
        }

        private void startButton_Click(object sender, EventArgs e) {
            this.Text = "مبارزه";
            StartCycle();
        }

        private void StartCycle() {
            if (cycleCount < 3) {
                if (cycleCount % 2 == 0) // برای ۳ دقیقه
                {
                    remainingSeconds = 10;
                } else // برای ۱ دقیقه
                  {
                    remainingSeconds = 5;
                }
                cycleCount++;
                timer.Start();
            } else {
                System.Windows.Forms.MessageBox.Show("پایان چرخه‌ها!");
                cycleCount = 0;
            }
        }

        private void Timer_Elapsed(object sender, ElapsedEventArgs e) {
            if (remainingSeconds > 0) {
                remainingSeconds--;
                Invoke(new Action(() => {
                    label1.Text = $"زمان باقی‌مانده: {remainingSeconds} ثانیه";
                }));
            } else {
                timer.Stop();
                Invoke(new Action(() => {
                    this.Text = Text == "مبارزه" ? "استراحت" : "مبارزه";
                }));
                StartCycle(); // چرخه بعدی شروع می‌شود
            }
        }
    }
}
