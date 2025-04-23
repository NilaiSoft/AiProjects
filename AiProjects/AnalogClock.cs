using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AiProjects {
    public partial class frmAnalogClock : Form {

        private Timer timer;
        private float pendulumAngle = 0;
        private bool pendulumDirection = true; // true: right, false: left

        public frmAnalogClock() {
            InitializeComponent();

            this.DoubleBuffered = true; // برای جلوگیری از پرش انیمیشن
            this.Width = 400;
            this.Height = 500;

            timer = new Timer {
                Interval = 20 // به‌روزرسانی هر 20 میلی‌ثانیه
            };
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e) {
            // به‌روزرسانی زاویه آونگ
            if (pendulumDirection)
                pendulumAngle += 1;
            else
                pendulumAngle -= 1;

            if (pendulumAngle > 30) pendulumDirection = false; // تغییر جهت به چپ
            if (pendulumAngle < -30) pendulumDirection = true; // تغییر جهت به راست

            this.Invalidate(); // بازکشی فرم
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            // رسم صفحه ساعت
            DrawClockFace(g);

            // رسم عقربه‌ها
            DrawClockHands(g);

            // رسم آونگ
            DrawPendulum(g);
        }

        private void DrawClockFace(Graphics g) {
            int centerX = this.Width / 2;
            int centerY = 200;
            int radius = 100;

            // دایره ساعت
            g.DrawEllipse(Pens.Black, centerX - radius, centerY - radius, radius * 2, radius * 2);

            // رسم اعداد ساعت
            for (int i = 1; i <= 12; i++) {
                double angle = (i * 30) * Math.PI / 180; // زاویه اعداد ساعت
                int x = centerX + (int)(Math.Cos(angle - Math.PI / 2) * (radius - 20));
                int y = centerY + (int)(Math.Sin(angle - Math.PI / 2) * (radius - 20));
                g.DrawString(i.ToString(), new Font("Arial", 10), Brushes.Black, x - 10, y - 10);
            }
        }

        private void DrawClockHands(Graphics g) {
            int centerX = this.Width / 2;
            int centerY = 200;

            DateTime now = DateTime.Now;

            // عقربه ساعت
            double hourAngle = ((now.Hour % 12) + now.Minute / 60.0) * 30 * Math.PI / 180;
            DrawHand(g, centerX, centerY, hourAngle, 50, Pens.Black);

            // عقربه دقیقه
            double minuteAngle = (now.Minute + now.Second / 60.0) * 6 * Math.PI / 180;
            DrawHand(g, centerX, centerY, minuteAngle, 70, Pens.Blue);

            // عقربه ثانیه
            double secondAngle = now.Second * 6 * Math.PI / 180;
            DrawHand(g, centerX, centerY, secondAngle, 90, Pens.Red);
        }

        private void DrawHand(Graphics g, int centerX, int centerY, double angle, int length, Pen pen) {
            int x = centerX + (int)(Math.Cos(angle - Math.PI / 2) * length);
            int y = centerY + (int)(Math.Sin(angle - Math.PI / 2) * length);
            g.DrawLine(pen, centerX, centerY, x, y);
        }

        private void DrawPendulum(Graphics g) {
            int centerX = this.Width / 2;
            int startY = 300;

            int pendulumLength = 100;
            double radians = pendulumAngle * Math.PI / 180;

            int pendulumX = centerX + (int)(Math.Sin(radians) * pendulumLength);
            int pendulumY = startY + (int)(Math.Cos(radians) * pendulumLength);

            // خط آونگ
            g.DrawLine(Pens.Black, centerX, startY, pendulumX, pendulumY);

            // دایره آونگ
            g.FillEllipse(Brushes.DarkGray, pendulumX - 10, pendulumY - 10, 20, 20);

        }
    }
}
