using Microsoft.Win32;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace AiProjects {
    public partial class frmAnalogWidgetLow : Form {
        private Timer timer;
        private float pendulumAngle = 0;
        private bool pendulumDirection = true; // راست یا چپ
        private Point mouseDownLocation; // موقعیت ماوس هنگام کلیک

        private double secondAngle = 0; // زاویه عقربه ثانیه
        private double minuteAngle = 0; // زاویه عقربه دقیقه
        private double hourAngle = 0; // زاویه عقربه ساعت

        public frmAnalogWidgetLow() {
            InitializeComponent();
            this.DoubleBuffered = true;

            // تنظیمات فرم ویجت
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.TransparencyKey = Color.White; // شفاف کردن پس‌زمینه

            // تایمر برای به‌روزرسانی ساعت و آونگ
            timer = new Timer {
                Interval = 20 // به‌روزرسانی هر 20 میلی‌ثانیه
            };
            timer.Tick += Timer_Tick;
            timer.Start();

            // افزودن قابلیت جابه‌جایی
            this.MouseDown += ClockWidget_MouseDown;
            this.MouseMove += ClockWidget_MouseMove;

            // مقدار اولیه زاویه‌ها بر اساس زمان فعلی
            DateTime now = DateTime.Now;
            secondAngle = now.Second * 6 + now.Millisecond * 0.006;
            minuteAngle = now.Minute * 6 + now.Second * 0.1;
            hourAngle = (now.Hour % 12) * 30 + now.Minute * 0.5;
        }

        private void Timer_Tick(object sender, EventArgs e) {
            // به‌روزرسانی زاویه‌ها برای حرکت روان
            secondAngle += 0.12; // افزایش آرام زاویه ثانیه
            if (secondAngle >= 360) secondAngle -= 360;

            minuteAngle += 0.002; // تغییر جزئی دقیقه
            if (minuteAngle >= 360) minuteAngle -= 360;

            hourAngle += 0.000083; // تغییر جزئی ساعت
            if (hourAngle >= 360) hourAngle -= 360;

            // به‌روزرسانی زاویه آونگ
            if (pendulumDirection)
                pendulumAngle += 1;
            else
                pendulumAngle -= 1;

            if (pendulumAngle > 30) pendulumDirection = false;
            if (pendulumAngle < -30) pendulumDirection = true;

            this.Invalidate();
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
            int centerX = this.Width / 2; // مرکز ساعت
            int centerY = 150; // مرکز عمودی ساعت
            int radius = 100; // شعاع ساعت

            // رسم دایره ساعت
            g.DrawEllipse(Pens.Black, centerX - radius, centerY - radius, radius * 2, radius * 2);
            this.Width = radius * 2;

            // تنظیم فونت و رنگ قرمز برای شماره‌ها
            Font font = new Font("Arial", 14, FontStyle.Bold); // فونت واضح‌تر
            Brush brush = Brushes.Pink; // رنگ صورتی برای شماره‌های ساعت

            // رسم اعداد ساعت
            for (int i = 1; i <= 12; i++) {
                double angle = (i * 30) * Math.PI / 180; // زاویه اعداد
                int x = centerX + (int)(Math.Cos(angle - Math.PI / 2) * (radius - 20));
                int y = centerY + (int)(Math.Sin(angle - Math.PI / 2) * (radius - 20));
                string number = i.ToString();

                // قرارگیری دقیق شماره‌ها در مرکز
                SizeF textSize = g.MeasureString(number, font);
                g.DrawString(number, font, brush, x - textSize.Width / 2, y - textSize.Height / 2);
            }
        }

        private void DrawClockHands(Graphics g) {
            int centerX = this.Width / 2;
            int centerY = 150;

            // رسم عقربه ثانیه
            DrawHand(g, centerX, centerY, secondAngle, 90, Pens.Red);

            // رسم عقربه دقیقه
            DrawHand(g, centerX, centerY, minuteAngle, 70, Pens.Pink);

            // رسم عقربه ساعت
            DrawHand(g, centerX, centerY, hourAngle, 50, Pens.Pink);
        }

        private void DrawHand(Graphics g, int centerX, int centerY, double angle, int length, Pen pen) {
            double radians = angle * Math.PI / 180;
            int x = centerX + (int)(Math.Cos(radians - Math.PI / 2) * length);
            int y = centerY + (int)(Math.Sin(radians - Math.PI / 2) * length);
            g.DrawLine(pen, centerX, centerY, x, y);
        }

        private void DrawPendulum(Graphics g) {
            int centerX = this.Width / 2;
            int centerY = 250; // دقیقاً زیر ساعت
            int pendulumLength = 100;
            double radians = pendulumAngle * Math.PI / 180;

            int pendulumX = centerX + (int)(Math.Sin(radians) * pendulumLength);
            int pendulumY = centerY + (int)(Math.Cos(radians) * pendulumLength);

            g.DrawLine(Pens.Black, centerX, centerY, pendulumX, pendulumY);
            g.FillEllipse(Brushes.DarkGray, pendulumX - 10, pendulumY - 10, 20, 20);
        }

        private void ClockWidget_MouseDown(object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Left) {
                mouseDownLocation = e.Location; // ذخیره موقعیت کلیک ماوس
            }
        }

        private void ClockWidget_MouseMove(object sender, MouseEventArgs e) {
            if (e.Button == MouseButtons.Left) {
                // تغییر مکان فرم براساس حرکت ماوس
                this.Left += e.X - mouseDownLocation.X;
                this.Top += e.Y - mouseDownLocation.Y;
            }
        }

        private void mnuExit_Click(object sender, EventArgs e) {
            Application.Exit();
        }

        private void mnuRunAsStartup_Click(object sender, EventArgs e) {
            try {
                string appName = @"D:\E\Projects\Exec\AiProjects.exe"; // نام برنامه
                string appPath = System.Reflection.Assembly.GetExecutingAssembly().Location; // مسیر اجرایی برنامه
                // باز کردن کلید رجیستری
                RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true);
                if (registryKey != null) {
                    // اضافه کردن برنامه به رجیستری
                    registryKey.SetValue(appName, appPath);
                    registryKey.Close();
                }
            } catch (Exception ex) {
                Console.WriteLine($"خطا: {ex.Message}");
            }
        }
    }
}
