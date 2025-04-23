using AForge.Imaging.Filters;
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
    public partial class frmImageEnhancement : Form {
        public frmImageEnhancement() {
            InitializeComponent();
        }

        private Bitmap originalImage;

        private void btnload_Click(object sender, EventArgs e) {
            OpenFileDialog openFileDialog = new OpenFileDialog {
                Filter = "Image Files (*.jpg;*.png;*.bmp)|*.jpg;*.png;*.bmp"
            };

            if (openFileDialog.ShowDialog() == DialogResult.OK) {
                originalImage = new Bitmap(openFileDialog.FileName);
                pictureBox.Image = originalImage;
            }
        }

        private void enhanceButton_Click(object sender, EventArgs e) {
            if (originalImage != null) {
                Sharpen sharpenFilter = new Sharpen();
                Bitmap enhancedImage = sharpenFilter.Apply(originalImage);
                pictureBox.Image = enhancedImage;
            } else {
                MessageBox.Show("لطفاً ابتدا یک تصویر بارگذاری کنید!");
            }
        }

        private void saveButton_Click(object sender, EventArgs e) {
            if (pictureBox.Image != null) {
                SaveFileDialog saveFileDialog = new SaveFileDialog {
                    Filter = "Image Files (*.jpg;*.png;*.bmp)|*.jpg;*.png;*.bmp",
                    FileName = "SavedImage"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK) {
                    pictureBox.Image.Save(saveFileDialog.FileName); // ذخیره تصویر اصلی
                    MessageBox.Show("تصویر با موفقیت ذخیره شد!");
                }
            } else {
                MessageBox.Show("هیچ تصویری در PictureBox موجود نیست!");
            }
        }
    }
}
