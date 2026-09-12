using AForge.Math;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace AiProjects
{
    public partial class MainForm : Form
    {
        private Panel sidebar;
        public class ButtonItem
        {
            public string ButtonName { get; set; }
            public string ButtonText { get; set; }
            public Image ButtonImage { get; set; }
            public string FormName { get; set; }
            public int SortOrder { get; set; }
        }

        public MainForm()
        {
            var complex = new Complex(3, 4);
            var tets = complex.Re;
            var tets2 = complex.Im;
            this.Text = "منوی عمودی در WinForms";
            WindowState = FormWindowState.Maximized;
            ShowInTaskbar = false;
            // ایجاد پنل عمودی به عنوان منو
            sidebar = new Panel();
            sidebar.Size = new Size(400, this.Height);
            sidebar.BackColor = Color.DarkSlateGray;
            sidebar.Dock = DockStyle.Right;
            IList<ButtonItem> lst = new List<ButtonItem>();
            // دکمه‌های منو
            lst.Add(new ButtonItem() { ButtonText = "Picture To Character", ButtonName = "btnPicToChar", FormName = "frmPictureToCharacter", ButtonImage = Properties.Resources.add, SortOrder = 1 });
            lst.Add(new ButtonItem() { ButtonText = "Text To Speak", ButtonName = "btnTextToSpeak", FormName = "frmSpeakFromText", ButtonImage = Properties.Resources.add, SortOrder = 2 });
            lst.Add(new ButtonItem() { ButtonText = "Runtime Compile", ButtonName = "btnRuntimeCompile", FormName = "", ButtonImage = Properties.Resources.add, SortOrder = 3 });
            lst.Add(new ButtonItem() { ButtonText = "ExportTextFromImage", ButtonName = "btnExportTextFromImage", FormName = "frmExportTextFromImage", ButtonImage = Properties.Resources.add, SortOrder = 4 });
            lst.Add(new ButtonItem() { ButtonText = "Monitoring", ButtonName = "btnMonitoring", FormName = "frmMonitoring", ButtonImage = Properties.Resources.add, SortOrder = 5 });
            lst.Add(new ButtonItem() { ButtonText = "Game", ButtonName = "btnGame", FormName = "frmGame", ButtonImage = Properties.Resources.add, SortOrder = 6 });
            lst.Add(new ButtonItem() { ButtonText = "Pazzle", ButtonName = "btnPazzle", FormName = "frmPazzle", ButtonImage = Properties.Resources.add, SortOrder = 7 });
            lst.Add(new ButtonItem() { ButtonText = "Fan", ButtonName = "btnFan", FormName = "frmFan", ButtonImage = Properties.Resources.add, SortOrder = 8 });
            lst.Add(new ButtonItem() { ButtonText = "ImageEnhancement", ButtonName = "btnImageEnhancement", FormName = "frmImageEnhancement", ButtonImage = Properties.Resources.add, SortOrder = 9 });
            lst.Add(new ButtonItem() { ButtonText = "Date Piker", ButtonName = "btnPersianDatePiker", FormName = "frmPersianDatePiker", ButtonImage = Properties.Resources.add, SortOrder = 10 });
            lst.Add(new ButtonItem() { ButtonText = "Rounder", ButtonName = "btnRounder", FormName = "frmRounder", ButtonImage = Properties.Resources.add, SortOrder = 11 });
            lst.Add(new ButtonItem() { ButtonText = "Speak From Text", ButtonName = "btnSpeakFromText", FormName = "frmSpeakFromText", ButtonImage = Properties.Resources.add, SortOrder = 12 });
            lst.Add(new ButtonItem() { ButtonText = "Analog Clock", ButtonName = "btnAnalogClock", FormName = "frmAnalogClock", ButtonImage = Properties.Resources.add, SortOrder = 13 });

            lst = lst.GroupBy(x => x.ButtonName)
                .Select(g => new ButtonItem
                {
                    ButtonName = g.Key,
                    ButtonImage = g.FirstOrDefault().ButtonImage,
                    ButtonText = g.FirstOrDefault().ButtonText,
                    FormName = g.FirstOrDefault().FormName,
                    SortOrder = g.FirstOrDefault().SortOrder
                }).ToList();

            lst.ToList().ForEach(x => { x.ButtonText = $"{ x.ButtonText} - ❤💕";
                x.ButtonImage = null; 
            });

            //lst = lst.OrderByDescending(x => lst.IndexOf(x)).ToList();
            lst = lst.OrderByDescending(x => x.SortOrder).ToList();

            this.Controls.Add(sidebar);

            foreach (ButtonItem item in lst)
            {
                var btn = new Button();
                btn = CreateMenuButton(item.ButtonName, item.ButtonText, Properties.Resources.add);
                btn.Location = new Point(20, 170);

                btn.Click += ((sender, e) =>
                {
                    //new frmSpeakFromText().Show(Owner == null ? this : Owner);
                    OpenFormByName(item.FormName);
                });

                sidebar.Controls.Add(btn);
            }
        }

        private Button CreateMenuButton(string name, string text, Image icon)
        {
            Button btn = new Button();
            btn.Name = name;
            btn.Text = "   " + text; // فاصله برای تنظیم آیکون
            btn.TextAlign = ContentAlignment.MiddleLeft;
            btn.Image = icon;
            btn.ImageAlign = ContentAlignment.MiddleLeft;
            btn.Size = new Size(160, 50);
            btn.FlatStyle = FlatStyle.Flat;
            btn.ForeColor = Color.White;
            btn.Font = new Font("Tahoma", 10, FontStyle.Bold);
            btn.FlatAppearance.BorderSize = 0;
            btn.Dock = DockStyle.Top;
            btn.MouseEnter += (s, e) => { btn.BackColor = Color.Teal; }; // افکت Hover
            btn.MouseLeave += (s, e) => { btn.BackColor = Color.DarkSlateGray; };
            btn.ImageAlign = ContentAlignment.MiddleLeft;
            btn.TextAlign = ContentAlignment.MiddleRight;
            return btn;
        }

        private void OpenFormByName(string formName)
        {
            try
            {
                Type type = Type.GetType($"AiProjects.{formName}");
                if (type != null)
                {
                    Form formInstance = (Form)Activator.CreateInstance(type);
                    formInstance.ShowDialog();
                }
                else
                {
                    MessageBox.Show($"فرم با نام '{formName}' پیدا نشد.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطایی رخ داد: {ex.Message}");
            }
        }
    }
}