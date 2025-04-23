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
    public partial class frmFan : Form {
        private Timer timer;
        private float angle = 0; // زاویه چرخش
        private int speed = 10;  // سرعت چرخش (در میلی‌ثانیه)

        public frmFan() {
            InitializeComponent();
            this.DoubleBuffered = true; // برای جلوگیری از پرش تصویر هنگام رسم مجدد
            this.timer = new Timer();
            this.timer.Interval = speed; // تنظیم سرعت اولیه تایمر
            this.timer.Tick += Timer_Tick;
            this.timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e) {
            angle += 10; // افزایش زاویه چرخش
            if (angle >= 360) angle = 0; // بازنشانی زاویه در صورت عبور از ۳۶۰ درجه
            this.Invalidate(); // بازکشی مجدد فرم
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            // رسم تیغه‌های پنکه
            DrawFan(g, this.ClientSize.Width / 2, this.ClientSize.Height / 2, angle);
        }

        private void DrawFan(Graphics g, int centerX, int centerY, float currentAngle) {
            int bladeLength = 100; // طول تیغه‌ها
            int bladeWidth = 30;  // عرض تیغه‌ها
            Brush brush = Brushes.Blue; // رنگ تیغه‌ها

            for (int i = 0; i < 4; i++) // رسم ۴ تیغه
            {
                float angle = currentAngle + (i * 90); // زاویه هر تیغه
                double radians = angle * Math.PI / 180; // تبدیل زاویه به رادیان
                int x = centerX + (int)(Math.Cos(radians) * bladeLength);
                int y = centerY + (int)(Math.Sin(radians) * bladeLength);

                g.FillRectangle(brush, x, y, bladeWidth, bladeLength);
            }
        }

        private void speedTrackBar_Scroll(object sender, EventArgs e) {
            // تنظیم سرعت چرخش بر اساس مقدار TrackBar
            speed = 100-speedTrackBar.Value; // معکوس کردن مقدار TrackBar
            if (speed > 0)
                timer.Interval = speed; // تنظیم مقدار تایمر
        }

    }
}
