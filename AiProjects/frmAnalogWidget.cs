using Microsoft.Win32;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace AiProjects
{
    public partial class frmAnalogWidget : Form
    {
        private Timer timer;
        private float pendulumAngle = 0;
        private bool pendulumDirection = true; // راست یا چپ
        private Point mouseDownLocation; // موقعیت ماوس هنگام کلیک
        public frmAnalogWidget()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            Label label = new Label();
            this.MouseUp += frmAnalogWidget_MouseUp;
            label.Text = $"{DateTime.Now.ToPersianDateTime().ToPersianNumbers()} " +
                $"{Environment.NewLine}{DateTime.Now.ToPersianDayOfWeek()}";

            label.AutoSize = true; // تنظیم اندازه لیبل بر اساس متن
            label.Font = new Font("B Nazanin", 14); // تنظیم فونت

            // قرار دادن لیبل در مرکز فرم
            label.Location = new Point(
                (this.ClientSize.Width - label.Width) / 2,
                (this.ClientSize.Height - label.Height - 50)
            );

            label.TextAlign = ContentAlignment.MiddleCenter; // تراز متن در مرکز
            label.ForeColor = Color.Pink;
            this.Controls.Add(label);

            // تنظیمات فرم ویجت
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.TransparencyKey = Color.White; // شفاف کردن پس‌زمینه

            // تایمر برای به‌روزرسانی ساعت و آونگ
            timer = new Timer
            {
                Interval = 20 // به‌روزرسانی هر 20 میلی‌ثانیه
            };
            timer.Tick += Timer_Tick;
            timer.Start();

            // افزودن قابلیت جابه‌جایی
            this.MouseDown += ClockWidget_MouseDown;
            this.MouseMove += ClockWidget_MouseMove;

            this.StartPosition = FormStartPosition.Manual;
            int screenWidth = Screen.PrimaryScreen.WorkingArea.Width; // عرض صفحه‌نمایش
            int screenHeight = Screen.PrimaryScreen.WorkingArea.Height; // ارتفاع صفحه‌نمایش
            int formWidth = this.Width; // عرض فرم
            int formHeight = this.Height; // ارتفاع فرم

            // محاسبه موقعیت گوشه بالا سمت راست
            //this.Location = new Point(screenWidth - formWidth, 0); // X = عرض صفحه - عرض فرم، Y = 0
            this.Location = Properties.Settings.Default.FormLocation;
        }

        private void frmAnalogWidget_MouseUp(object sender, EventArgs e)
        {
            Properties.Settings.Default.FormLocation = this.Location;
            Properties.Settings.Default.Save();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            // به‌روزرسانی زاویه آونگ
            if (pendulumDirection)
                pendulumAngle += 1;
            else
                pendulumAngle -= 1;

            if (pendulumAngle > 30) pendulumDirection = false;
            if (pendulumAngle < -30) pendulumDirection = true;

            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;

            // رسم صفحه ساعت
            DrawClockFace(g);

            // رسم عقربه‌ها
            DrawClockHands(g);

            // رسم آونگ
            DrawPendulum(g);
        }

        private void DrawClockFace(Graphics g)
        {
            int centerX = this.Width / 2; // مرکز ساعت
            int centerY = 150; // مرکز عمودی ساعت
            int radius = 100; // شعاع ساعت

            // رسم دایره ساعت
            g.DrawEllipse(Pens.DarkBlue, centerX - radius, centerY - radius, radius * 2, radius * 2);
            //this.Width = radius * 2;
            // تنظیم فونت و رنگ قرمز برای شماره‌ها
            Font font = new Font("Arial", 14, FontStyle.Bold); // فونت واضح‌تر
            Brush brush = Brushes.Pink; // رنگ قرمز برای شماره‌های ساعت

            // رسم اعداد ساعت
            for (int i = 1; i <= 12; i++)
            {
                double angle = (i * 30) * Math.PI / 180; // زاویه اعداد
                int x = centerX + (int)(Math.Cos(angle - Math.PI / 2) * (radius - 20));
                int y = centerY + (int)(Math.Sin(angle - Math.PI / 2) * (radius - 20));
                string number = i.ToString();

                // قرارگیری دقیق شماره‌ها در مرکز
                SizeF textSize = g.MeasureString(number, font);
                g.DrawString(number, font, brush, x - textSize.Width / 2, y - textSize.Height / 2);
            }
        }



        private void DrawClockHands(Graphics g)
        {
            int centerX = this.Width / 2;
            int centerY = 150;
            DateTime now = DateTime.Now;

            double hourAngle = ((now.Hour % 12) + now.Minute / 60.0) * 30 * Math.PI / 180;
            DrawHand(g, centerX, centerY, hourAngle, 50, Pens.Pink);

            double minuteAngle = (now.Minute + now.Second / 60.0) * 6 * Math.PI / 180;
            DrawHand(g, centerX, centerY, minuteAngle, 70, Pens.Pink);

            double secondAngle = now.Second * 6 * Math.PI / 180;
            DrawHand(g, centerX, centerY, secondAngle, 90, Pens.Red);
        }

        private void DrawHand(Graphics g, int centerX, int centerY, double angle, int length, Pen pen)
        {
            int x = centerX + (int)(Math.Cos(angle - Math.PI / 2) * length);
            int y = centerY + (int)(Math.Sin(angle - Math.PI / 2) * length);
            g.DrawLine(pen, centerX, centerY, x, y);
        }

        private void DrawPendulum(Graphics g)
        {
            int centerX = this.Width / 2;
            int centerY = 250; // دقیقاً زیر ساعت
            int pendulumLength = 100;
            double radians = pendulumAngle * Math.PI / 180;

            int pendulumX = centerX + (int)(Math.Sin(radians) * pendulumLength);
            int pendulumY = centerY + (int)(Math.Cos(radians) * pendulumLength);

            g.DrawLine(Pens.Black, centerX, centerY, pendulumX, pendulumY);
            g.FillEllipse(Brushes.DarkGray, pendulumX - 10, pendulumY - 10, 20, 20);
        }

        private void ClockWidget_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                mouseDownLocation = e.Location; // ذخیره موقعیت کلیک ماوس
            }
        }

        private void ClockWidget_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                // تغییر مکان فرم براساس حرکت ماوس
                this.Left += e.X - mouseDownLocation.X;
                this.Top += e.Y - mouseDownLocation.Y;
            }
        }

        private void mnuExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void mnuRunAsStartup_Click(object sender, EventArgs e)
        {
            try
            {
                string appName = @"D:\E\Projects\Exec\AiProjects.exe"; // نام برنامه
                string appPath = System.Reflection.Assembly.GetExecutingAssembly().Location; // مسیر اجرایی برنامه
                // باز کردن کلید رجیستری
                RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true);
                if (registryKey != null)
                {
                    // اضافه کردن برنامه به رجیستری
                    registryKey.SetValue(appName, appPath);
                    registryKey.Close();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطا: {ex.Message}");
            }
        }
    }
}
