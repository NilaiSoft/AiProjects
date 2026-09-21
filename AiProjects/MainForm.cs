using AForge.Math;
using AiProjects.Database;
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

            var lst = new TableMenu().GetMenu();
            // دکمه‌های منو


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
                }).ToList();

            lst.ToList().ForEach(x =>
            {
                x.ButtonText = $"{ x.ButtonText} - ❤💕";
                x.ButtonImage = null;
            });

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
    }
}