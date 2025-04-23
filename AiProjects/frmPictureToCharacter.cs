using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AiProjects {
    public partial class frmPictureToCharacter : Form {
        private PictureBox pictureBox;
        private Button btnLoadImage;
        private RichTextBox txtAsciiArt;
        private OpenFileDialog openFileDialog;

        static string asciiChars = "@#8&WM%*oahkbdpqwmZO0QLCJUYXzcvunxrjft/|()1{}[]?-_+<>i!lI;:,\"^`'. ";

        public frmPictureToCharacter() {
            // تنظیمات فرم
            this.Text = "تبدیل عکس به متن ASCII";
            this.Size = new Size(800, 600);

            // ایجاد PictureBox برای نمایش تصویر
            pictureBox = new PictureBox { Size = new Size(300, 300), Location = new Point(10, 10), BorderStyle = BorderStyle.FixedSingle };

            // دکمه برای بارگذاری تصویر
            btnLoadImage = new Button { Text = "بارگذاری تصویر", Location = new Point(320, 10) };
            btnLoadImage.Click += LoadImage;

            // RichTextBox برای نمایش متن ASCII
            txtAsciiArt = new RichTextBox { Location = new Point(10, 320), Size = new Size(760, 230), Font = new Font("Courier New", 6) };

            // OpenFileDialog برای انتخاب تصویر
            openFileDialog = new OpenFileDialog { Filter = "Image Files|*.bmp;*.jpg;*.png" };

            this.Controls.Add(pictureBox);
            this.Controls.Add(btnLoadImage);
            this.Controls.Add(txtAsciiArt);
        }

        private void LoadImage(object sender, EventArgs e) {
            if (openFileDialog.ShowDialog() == DialogResult.OK) {
                Bitmap bitmap = new Bitmap(openFileDialog.FileName);
                pictureBox.Image = bitmap;
                bitmap = ResizeImage(bitmap, 100); // تغییر اندازه برای خوانایی بهتر
                txtAsciiArt.Text = ConvertToAscii(bitmap);
            }
        }

        private Bitmap ResizeImage(Bitmap image, int width) {
            int height = (int)((double)image.Height / image.Width * width);
            return new Bitmap(image, new Size(width, height));
        }

        private string ConvertToAscii(Bitmap image) {
            StringBuilder sb = new StringBuilder();

            for (int y = 0; y < image.Height; y++) {
                for (int x = 0; x < image.Width; x++) {
                    Color pixelColor = image.GetPixel(x, y);
                    int gray = (pixelColor.R + pixelColor.G + pixelColor.B) / 3;
                    int index = (gray * (asciiChars.Length - 1)) / 255;
                    sb.Append(asciiChars[index]);
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }
    }
}
