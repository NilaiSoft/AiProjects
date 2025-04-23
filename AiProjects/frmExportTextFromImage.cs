using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tesseract;

namespace AiProjects {

    public partial class frmExportTextFromImage : Form {
        private PictureBox pictureBox;
        private Button btnLoadImage, btnExtractText;
        private RichTextBox txtOutput;
        private OpenFileDialog openFileDialog;
        public frmExportTextFromImage() {

            this.Text = "استخراج متن از تصویر";
            this.Size = new Size(800, 600);

            pictureBox = new PictureBox { Size = new Size(300, 300), Location = new Point(10, 10), BorderStyle = BorderStyle.FixedSingle };
            btnLoadImage = new Button { Text = "بارگذاری تصویر", Location = new Point(320, 10) };
            btnExtractText = new Button { Text = "استخراج متن", Location = new Point(320, 50) };
            txtOutput = new RichTextBox { Location = new Point(10, 320), Size = new Size(760, 230) };
            openFileDialog = new OpenFileDialog { Filter = "Image Files|*.bmp;*.jpg;*.png" };

            btnLoadImage.Click += LoadImage;
            btnExtractText.Click += ExtractText;

            this.Controls.Add(pictureBox);
            this.Controls.Add(btnLoadImage);
            this.Controls.Add(btnExtractText);
            this.Controls.Add(txtOutput);
        }

        private void LoadImage(object sender, EventArgs e) {
            if (openFileDialog.ShowDialog() == DialogResult.OK) {
                pictureBox.Image = Image.FromFile(openFileDialog.FileName);
            }
        }

        private void ExtractText(object sender, EventArgs e) {
            if (pictureBox.Image == null) {
                MessageBox.Show("لطفاً ابتدا تصویر را بارگذاری کنید.");
                return;
            }

            string imagePath = openFileDialog.FileName;

            using (var engine = new TesseractEngine(@"./tessdata", "eng", EngineMode.Default)) {
                //using (var engine = new TesseractEngine(@"./tessdata", "fas", EngineMode.Default)) {
                var img = Pix.LoadFromFile(imagePath);
                var page = engine.Process(img);
                txtOutput.Text = page.GetText();
            }

        }
    }
}
