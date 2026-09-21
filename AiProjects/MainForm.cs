using AForge.Math;
using AiProjects.Database;
using System;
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

        // تمام آیتم‌های منو
        private IList<ButtonItem> _menuItems;

        // Search
        private ToolStripTextBox txtMenuSearch;

        public MainForm()
        {
            InitializeComponent();

            // ---------------------------------------------
            // AForge Test
            // ---------------------------------------------

            var complex = new Complex(3, 4);

            var tets = complex.Re;
            var tets2 = complex.Im;

            // ---------------------------------------------
            // Form
            // ---------------------------------------------

            this.Text = "منوی عمودی در WinForms";
            this.WindowState = FormWindowState.Maximized;
            //this.ShowInTaskbar = false;

            // ---------------------------------------------
            // Sidebar
            // ---------------------------------------------

            sidebar = new Panel
            {
                Size = new Size(400, this.Height),
                BackColor = Color.DarkSlateGray,
                Dock = DockStyle.Right
            };

            // اگر لازم داری:
            // this.Controls.Add(sidebar);

            // ---------------------------------------------
            // دریافت منوها
            // ---------------------------------------------

            var lst = new TableMenu().GetMenu();

            // ---------------------------------------------
            // حذف آیتم‌های تکراری
            // ---------------------------------------------

            lst = lst
                .GroupBy(x => x.ButtonName)
                .Select(g => new ButtonItem
                {
                    ButtonName = g.Key,
                    Id = g.First().Id,
                    ButtonImage = g.First().ButtonImage,
                    ButtonText = g.First().ButtonText,
                    FormName = g.First().FormName,
                    SortOrder = g.First().SortOrder,
                    ParentId = g.First().ParentId
                })
                .ToList();

            // ---------------------------------------------
            // تغییرات شما
            // ---------------------------------------------

            foreach (var x in lst)
            {
                x.ButtonText = $"{x.ButtonText} - ❤💕";
                x.ButtonImage = null;
            }

            // ---------------------------------------------
            // ترتیب
            // ---------------------------------------------

            lst = lst
                .OrderBy(x => x.SortOrder)
                .ToList();

            // ---------------------------------------------
            // ساخت Menu
            // ---------------------------------------------

            LoadMainMenu(lst);
        }

        // =================================================
        // LOAD MAIN MENU
        // =================================================

        private void LoadMainMenu(IList<ButtonItem> items)
        {
            if (menuStrip1 == null)
                throw new Exception("menuStrip1 is NULL");

            if (items == null)
                throw new Exception("items is NULL");

            _menuItems = items;

            menuStrip1.Items.Clear();

            // Search
            CreateSearchBox();

            // Menu اصلی
            BuildNormalMenu();
        }

        // =================================================
        // CREATE SEARCH BOX
        // =================================================

        private void CreateSearchBox()
        {
            txtMenuSearch = new ToolStripTextBox
            {
                Name = "txtMenuSearch",
                AutoSize = false,
                Width = 250,
                ToolTipText = "Search menu..."
            };

            txtMenuSearch.TextChanged +=
                TxtMenuSearch_TextChanged;

            txtMenuSearch.KeyDown +=
                TxtMenuSearch_KeyDown;
        }

        // =================================================
        // SEARCH TEXT CHANGED
        // =================================================

        private void TxtMenuSearch_TextChanged(
            object sender,
            EventArgs e)
        {
            if (txtMenuSearch == null)
                return;

            string searchText =
                txtMenuSearch.Text.Trim();

            // Search خالی
            if (string.IsNullOrWhiteSpace(searchText))
            {
                BuildNormalMenu();
                return;
            }

            // Search
            SearchMenu(searchText);
        }

        // =================================================
        // ESC
        // =================================================

        private void TxtMenuSearch_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                txtMenuSearch.Clear();

                e.SuppressKeyPress = true;
                e.Handled = true;
            }
        }

        // =================================================
        // NORMAL MENU
        // =================================================

        private void BuildNormalMenu()
        {
            if (_menuItems == null)
                return;

            menuStrip1.Items.Clear();


            // فقط Root ها
            var roots = _menuItems
                .Where(x =>
                    x != null &&
                    x.ParentId == 0)
                .OrderBy(x => x.SortOrder)
                .ToList();

            foreach (var root in roots)
            {
                ToolStripMenuItem rootMenu =
                    CreateMenuItem(
                        root,
                        _menuItems);

                menuStrip1.Items.Add(rootMenu);
            }

            // Search
            menuStrip1.Items.Add(txtMenuSearch);
        }

        // =================================================
        // CREATE NORMAL MENU ITEM
        // =================================================

        private ToolStripMenuItem CreateMenuItem(
            ButtonItem item,
            IList<ButtonItem> allItems)
        {
            ToolStripMenuItem menuItem =
                new ToolStripMenuItem();

            menuItem.Text =
                item.ButtonText ?? "";

            menuItem.Name =
                item.ButtonName ?? "";

            menuItem.Image =
                item.ButtonImage;

            menuItem.Tag =
                item.FormName;

            // ---------------------------------------------
            // پیدا کردن Child ها
            // ---------------------------------------------

            var children = allItems
                .Where(x =>
                    x != null &&
                    x.ParentId == item.Id)
                .OrderBy(x => x.SortOrder)
                .ToList();

            // ---------------------------------------------
            // ساخت Child ها
            // ---------------------------------------------

            foreach (var child in children)
            {
                ToolStripMenuItem childMenu =
                    CreateMenuItem(
                        child,
                        allItems);

                menuItem.DropDownItems.Add(childMenu);
            }

            // ---------------------------------------------
            // Click
            // ---------------------------------------------

            if (!string.IsNullOrWhiteSpace(item.FormName))
            {
                menuItem.Click +=
                    MainMenuItem_Click;
            }

            return menuItem;
        }

        // =================================================
        // SEARCH MENU
        // =================================================

        private void SearchMenu(string searchText)
        {
            if (_menuItems == null)
                return;

            searchText =
                searchText.Trim();

            // ---------------------------------------------
            // پیدا کردن تمام آیتم‌ها
            //
            // اینجا دیگر ParentId != 0 نداریم.
            // بنابراین تمام Level ها Search می‌شوند.
            // ---------------------------------------------

            var matchedItems = _menuItems
                .Where(x =>
                    x != null &&
                    !string.IsNullOrWhiteSpace(x.ButtonText) &&
                    x.ButtonText.IndexOf(
                        searchText,
                        StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();

            // ---------------------------------------------
            // MenuStrip پاک شود
            // ---------------------------------------------

            menuStrip1.SuspendLayout();

            try
            {
                menuStrip1.Items.Clear();

                menuStrip1.Items.Add(txtMenuSearch);

                // ادامه Search...
            }
            finally
            {
                menuStrip1.ResumeLayout();
            }

            BeginInvoke(new Action(() =>
            {
                RestoreSearchFocus();
            }));


            // ---------------------------------------------
            // چیزی پیدا نشد
            // ---------------------------------------------

            if (matchedItems.Count == 0)
            {
                ToolStripMenuItem notFound =
                    new ToolStripMenuItem
                    {
                        Text = "Not Found"
                    };

                menuStrip1.Items.Add(notFound);

                return;
            }

            // ---------------------------------------------
            // Finded
            // ---------------------------------------------

            ToolStripMenuItem findedMenu =
                new ToolStripMenuItem
                {
                    Name = "menuFinded",
                    Text = "Finded"
                };

            // ---------------------------------------------
            // برای هر نتیجه
            // مسیر کامل Root -> Child را پیدا کن
            // ---------------------------------------------

            var paths =
                new List<List<ButtonItem>>();

            foreach (var matchedItem in matchedItems)
            {
                var path =
                    GetPathToRoot(
                        matchedItem);

                if (path.Count > 0)
                {
                    paths.Add(path);
                }
            }

            // ---------------------------------------------
            // ساخت درخت Search
            // ---------------------------------------------

            foreach (var path in paths)
            {
                AddSearchPath(
                    findedMenu,
                    path);
            }

            // ---------------------------------------------
            // اضافه کردن Finded
            // ---------------------------------------------

            if (findedMenu.DropDownItems.Count > 0)
            {
                menuStrip1.Items.Add(findedMenu);
            }
        }

        // =================================================
        // GET PATH TO ROOT
        // =================================================

        private List<ButtonItem> GetPathToRoot(
            ButtonItem item)
        {
            var result =
                new List<ButtonItem>();

            var current = item;

            // برای جلوگیری از Loop
            var visited =
                new HashSet<int>();

            while (current != null)
            {
                // اگر قبلاً دیده شده
                // یعنی ParentId اشتباه است
                if (!visited.Add(current.Id))
                {
                    break;
                }

                // اضافه کردن به مسیر
                result.Insert(
                    0,
                    current);

                // Root
                if (current.ParentId == 0)
                {
                    break;
                }

                // Parent
                current = _menuItems
                    .FirstOrDefault(x =>
                        x != null &&
                        x.Id == current.ParentId);
            }

            // فقط وقتی مسیر به Root رسیده
            if (result.Count > 0 &&
                result[0].ParentId == 0)
            {
                return result;
            }

            return new List<ButtonItem>();
        }

        // =================================================
        // ADD SEARCH PATH
        // =================================================

        private void AddSearchPath(
            ToolStripMenuItem parentMenu,
            List<ButtonItem> path)
        {
            ToolStripMenuItem currentMenu =
                parentMenu;

            foreach (var item in path)
            {
                // آیا قبلاً این آیتم ساخته شده؟
                ToolStripMenuItem existing =
                    currentMenu.DropDownItems
                        .OfType<ToolStripMenuItem>()
                        .FirstOrDefault(x =>
                            x.Name == item.ButtonName);

                // اگر وجود ندارد
                if (existing == null)
                {
                    existing =
                        new ToolStripMenuItem
                        {
                            Text =
                                item.ButtonText ?? "",

                            Name =
                                item.ButtonName ?? "",

                            Image =
                                item.ButtonImage,

                            Tag =
                                item.FormName
                        };

                    // اگر Form دارد
                    if (!string.IsNullOrWhiteSpace(
                        item.FormName))
                    {
                        existing.Click +=
                            MainMenuItem_Click;
                    }

                    currentMenu.DropDownItems.Add(
                        existing);
                }

                // برو Level بعدی
                currentMenu = existing;
            }
        }

        // =================================================
        // MENU CLICK
        // =================================================

        private void MainMenuItem_Click(
            object sender,
            EventArgs e)
        {
            ToolStripMenuItem menuItem =
                sender as ToolStripMenuItem;

            if (menuItem == null)
                return;

            string formName =
                menuItem.Tag?.ToString();

            if (string.IsNullOrWhiteSpace(formName))
                return;

            OpenForm(formName);
        }

        // =================================================
        // OPEN FORM
        // =================================================

        private void RestoreSearchFocus()
        {
            if (txtMenuSearch == null)
                return;

            txtMenuSearch.Focus();

            // Cursor برود آخر متن
            txtMenuSearch.SelectionStart =
                txtMenuSearch.Text.Length;

            txtMenuSearch.SelectionLength = 0;
        }


        private void OpenForm(string formName)
        {
            Type formType =
                Assembly.GetExecutingAssembly()
                    .GetTypes()
                    .FirstOrDefault(t =>
                        typeof(Form).IsAssignableFrom(t) &&
                        t.Name.Equals(
                            formName,
                            StringComparison.OrdinalIgnoreCase));

            // ---------------------------------------------
            // Form پیدا نشد
            // ---------------------------------------------

            if (formType == null)
            {
                MessageBox.Show(
                    "Form not found: " +
                    formName,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            // ---------------------------------------------
            // اگر قبلاً باز است
            // ---------------------------------------------

            foreach (Form form
                in Application.OpenForms)
            {
                if (form.GetType() == formType)
                {
                    if (form.WindowState ==
                        FormWindowState.Minimized)
                    {
                        form.WindowState =
                            FormWindowState.Normal;
                    }

                    form.Activate();

                    return;
                }
            }

            // ---------------------------------------------
            // ایجاد Form
            // ---------------------------------------------

            try
            {
                Form newForm =
                    (Form)Activator.CreateInstance(
                        formType);
                txtMenuSearch.Clear();
                newForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error opening form:\r\n\r\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
