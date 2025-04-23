using System;
using System.Drawing;
using System.Windows.Forms;

namespace AiProjects {
    public partial class VerticalProgressBar : UserControl {
        private int _value = 0;
        private int _maximum = 100;

        public VerticalProgressBar() {
            this.DoubleBuffered = true;
        }

        public int Value {
            get { return _value; }
            set {
                _value = Math.Min(value, _maximum);
                this.Invalidate(); // بازکشی مجدد کنترل
            }
        }

        public int Maximum {
            get { return _maximum; }
            set { _maximum = value; }
        }

        protected override void OnPaint(PaintEventArgs e) {
            base.OnPaint(e);

            using (Brush brush = new SolidBrush(Color.Blue)) // رنگ پروگرس بار
            {
                float percentage = (float)_value / _maximum;
                int height = (int)(this.Height * percentage);
                e.Graphics.FillRectangle(brush, 0, this.Height - height, this.Width, height);
            }

            using (Brush textBrush = new SolidBrush(Color.Black)) {
                string percentageText = $"{(int)(((float)_value / _maximum) * 100)}%";
                var textSize = e.Graphics.MeasureString(percentageText, this.Font);
                e.Graphics.DrawString(percentageText, this.Font, textBrush,
                    (this.Width - textSize.Width) / 2, (this.Height - textSize.Height) / 2);
            }
        }
    }
}
