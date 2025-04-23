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
    public partial class frmPazzle : Form {
        private Button[,] buttons;
        private Image originalImage;

        public frmPazzle() {
            InitializeComponent();

            buttons = new Button[3, 3];
            originalImage = Image.FromFile(@"C:\Users\494250\Pictures\uwp4489428.png"); // مسیر تصویر

            InitializePuzzle();
        }

        private void InitializePuzzle() {
            int pieceWidth = originalImage.Width / 3;
            int pieceHeight = originalImage.Height / 3;

            for (int i = 0; i < 3; i++) {
                for (int j = 0; j < 3; j++) {
                    // ایجاد دکمه برای هر قطعه
                    buttons[i, j] = new Button {
                        Width = pieceWidth,
                        Height = pieceHeight,
                        Location = new Point(j * pieceWidth, i * pieceHeight),
                        BackgroundImage = CropImage(originalImage, new Rectangle(j * pieceWidth, i * pieceHeight, pieceWidth, pieceHeight)),
                        BackgroundImageLayout = ImageLayout.Stretch
                    };

                    buttons[i, j].Click += Button_Click;
                    Controls.Add(buttons[i, j]);
                }
            }
        }

        private void Button_Click(object sender, EventArgs e) {
            // جابه‌جایی قطعات پازل (منطق جایگزینی دکمه‌ها را اضافه کنید)
        }

        private Image CropImage(Image image, Rectangle cropArea) {
            Bitmap bmp = new Bitmap(cropArea.Width, cropArea.Height);
            using (Graphics g = Graphics.FromImage(bmp)) {
                g.DrawImage(image, new Rectangle(0, 0, bmp.Width, bmp.Height), cropArea, GraphicsUnit.Pixel);
            }
            return bmp;
        }
    }
}
