using AForge.Math;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace AiProjects
{
    public partial class MainForm : Form
    {
        private Panel sidebar;
        public class ButtonItem
        {
            public int Id { get; set; }
            public int ParentId { get; set; }
            public string ButtonName { get; set; }
            public string ButtonText { get; set; }
            public Image ButtonImage { get; set; }
            public string FormName { get; set; }
            public int SortOrder { get; set; }

            public List<ButtonItem> Children { get; set; }

            public ButtonItem()
            {
                Children = new List<ButtonItem>();
            }
            //public Type FormType { get; set; }
        }

        public MainForm()
        {
            InitializeComponent();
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
            lst.Add(new ButtonItem() { Id = 1, ParentId = 0, ButtonText = "Tools", ButtonName = "btnTools", FormName = "", ButtonImage = Properties.Resources.add, SortOrder = 1 });
            lst.Add(new ButtonItem() { Id = 2, ParentId = 1, ButtonText = "Text To Speak", ButtonName = "btnTextToSpeak", FormName = "frmSpeakFromText", ButtonImage = Properties.Resources.add, SortOrder = 2 });
            lst.Add(new ButtonItem() { Id = 3, ParentId = 1, ButtonText = "Runtime Compile", ButtonName = "btnRuntimeCompile", FormName = "", ButtonImage = Properties.Resources.add, SortOrder = 3 });
            lst.Add(new ButtonItem() { Id = 4, ParentId = 1, ButtonText = "ExportTextFromImage", ButtonName = "btnExportTextFromImage", FormName = "frmExportTextFromImage", ButtonImage = Properties.Resources.add, SortOrder = 4 });
            lst.Add(new ButtonItem() { Id = 5, ParentId = 1, ButtonText = "Monitoring", ButtonName = "btnMonitoring", FormName = "frmMonitoring", ButtonImage = Properties.Resources.add, SortOrder = 5 });
            lst.Add(new ButtonItem() { Id = 6, ParentId = 1, ButtonText = "Game", ButtonName = "btnGame", FormName = "frmGame", ButtonImage = Properties.Resources.add, SortOrder = 6 });
            lst.Add(new ButtonItem() { Id = 7, ParentId = 1, ButtonText = "Pazzle", ButtonName = "btnPazzle", FormName = "frmPazzle", ButtonImage = Properties.Resources.add, SortOrder = 7 });
            lst.Add(new ButtonItem() { Id = 8, ParentId = 1, ButtonText = "Fan", ButtonName = "btnFan", FormName = "frmFan", ButtonImage = Properties.Resources.add, SortOrder = 8 });
            lst.Add(new ButtonItem() { Id = 9, ParentId = 1, ButtonText = "ImageEnhancement", ButtonName = "btnImageEnhancement", FormName = "frmImageEnhancement", ButtonImage = Properties.Resources.add, SortOrder = 9 });
            lst.Add(new ButtonItem() { Id = 10, ParentId = 1, ButtonText = "Date Piker", ButtonName = "btnPersianDatePiker", FormName = "frmPersianDatePiker", ButtonImage = Properties.Resources.add, SortOrder = 10 });
            lst.Add(new ButtonItem() { Id = 11, ParentId = 1, ButtonText = "Rounder", ButtonName = "btnRounder", FormName = "frmRounder", ButtonImage = Properties.Resources.add, SortOrder = 11 });
            lst.Add(new ButtonItem() { Id = 12, ParentId = 1, ButtonText = "Speak From Text", ButtonName = "btnSpeakFromText", FormName = "frmSpeakFromText", ButtonImage = Properties.Resources.add, SortOrder = 12 });
            lst.Add(new ButtonItem() { Id = 13, ParentId = 1, ButtonText = "Analog Clock", ButtonName = "btnAnalogClock", FormName = "frmAnalogClock", ButtonImage = Properties.Resources.add, SortOrder = 13 });
            lst.Add(new ButtonItem() { Id = 14, ParentId = 1, ButtonText = "Picture To Character", ButtonName = "btnPicToChar", FormName = "frmPictureToCharacter", ButtonImage = Properties.Resources.add, SortOrder = 1 });
            lst.Add(new ButtonItem() { Id = 15, ParentId = 0, ButtonText = "Help", ButtonName = "btnHelp", FormName = "", ButtonImage = Properties.Resources.add, SortOrder = 1 });
            lst.Add(new ButtonItem() { Id = 16, ParentId = 15, ButtonText = "About Me", ButtonName = "btnAboutMe", FormName = "frmAboutMe", ButtonImage = Properties.Resources.add, SortOrder = 1 });

            lst = lst.GroupBy(x => x.ButtonName)
                .Select(g => new ButtonItem
                {
                    ButtonName = g.Key,
                    Id = g.FirstOrDefault().Id,
                    ButtonImage = g.FirstOrDefault().ButtonImage,
                    ButtonText = g.FirstOrDefault().ButtonText,
                    FormName = g.FirstOrDefault().FormName,
                    SortOrder = g.FirstOrDefault().SortOrder,
                    ParentId = g.FirstOrDefault().ParentId,
                    //FormType = g.FirstOrDefault().FormType
                }).ToList();

            lst.ToList().ForEach(x =>
            {
                x.ButtonText = $"{ x.ButtonText} - ❤💕";
                x.ButtonImage = null;
            });

            //lst = lst.OrderByDescending(x => lst.IndexOf(x)).ToList();
            lst = lst.OrderByDescending(x => x.SortOrder).ToList();

            LoadMainMenu(lst);
        }

        private void LoadMainMenu(IList<ButtonItem> items)
        {
            if (menuStrip1 == null)
                throw new Exception("menuStrip1 is NULL");

            if (items == null)
                throw new Exception("items is NULL");

            menuStrip1.Items.Clear();

            // فقط Master ها: ParentId = 0
            var masterItems = items
                .Where(x => x != null && x.ParentId == 0)
                .OrderBy(x => x.SortOrder)
                .ToList();

            foreach (var master in masterItems)
            {
                ToolStripMenuItem masterMenu = CreateMenuItem(master, items);

                menuStrip1.Items.Add(masterMenu);
            }
        }

        private ToolStripMenuItem CreateMenuItem(
            ButtonItem item,
            IList<ButtonItem> allItems)
        {
            ToolStripMenuItem menuItem = new ToolStripMenuItem();

            menuItem.Text = item.ButtonText ?? "";
            menuItem.Name = item.ButtonName ?? "";
            menuItem.Image = item.ButtonImage;
            menuItem.Tag = item.FormName;

            // پیدا کردن Detail های این Master
            var children = allItems
                .Where(x => x != null && x.ParentId == item.Id)
                .OrderBy(x => x.SortOrder)
                .ToList();

            foreach (var child in children)
            {
                ToolStripMenuItem childMenu = CreateMenuItem(child, allItems);

                menuItem.DropDownItems.Add(childMenu);
            }

            // اگر فرم دارد، قابل کلیک باشد
            if (!string.IsNullOrWhiteSpace(item.FormName))
            {
                menuItem.Click += MainMenuItem_Click;
            }

            return menuItem;
        }


        private void MainMenuItem_Click(object sender, EventArgs e)
        {
            var menuItem = sender as ToolStripMenuItem;

            if (menuItem == null)
                return;

            string formName = menuItem.Tag?.ToString();

            if (string.IsNullOrWhiteSpace(formName))
                return;

            OpenForm(formName);
        }

        private void OpenForm(string formName)
        {
            Type formType = Assembly.GetExecutingAssembly()
                .GetTypes()
                .FirstOrDefault(t =>
                    typeof(Form).IsAssignableFrom(t) &&
                    t.Name.Equals(formName, StringComparison.OrdinalIgnoreCase));

            if (formType == null)
            {
                MessageBox.Show(
                    "Form not found: " + formName,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            // اگر Form از قبل باز است، همان را فعال کن
            foreach (Form form in Application.OpenForms)
            {
                if (form.GetType() == formType)
                {
                    if (form.WindowState == FormWindowState.Minimized)
                        form.WindowState = FormWindowState.Normal;

                    form.Activate();
                    return;
                }
            }

            Form newForm = (Form)Activator.CreateInstance(formType);
            newForm.Show();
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