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
        // =========================================================
        // Fields
        // =========================================================

        private Panel sidebar;

        // تمام آیتم‌های منو
        private IList<ManuModel> _menuItems;

        // SearchBox
        private ToolStripTextBox txtMenuSearch;


        // =========================================================
        // Constructor
        // =========================================================

        public MainForm()
        {
            InitializeComponent();

            // -----------------------------------------------------
            // AForge Test
            // -----------------------------------------------------

            var complex = new Complex(3, 4);

            var tets = complex.Re;
            var tets2 = complex.Im;


            // -----------------------------------------------------
            // Form
            // -----------------------------------------------------

            this.Text = "منوی عمودی در WinForms";

            this.WindowState =
                FormWindowState.Maximized;


            // -----------------------------------------------------
            // Sidebar
            // -----------------------------------------------------

            sidebar = new Panel
            {
                Size = new Size(400, this.Height),
                BackColor = Color.DarkSlateGray,
                Dock = DockStyle.Right
            };


            // -----------------------------------------------------
            // دریافت Menu
            // -----------------------------------------------------

            var menus = new TableMenu().tbMenu().Where(x => x.IsAllowed).ToList();
            var userMenus = new TableUserMenu().tbUserMenu().Where(x => x.UserId == 1).ToList();
            var users = new TableUser().tbUser().Where(x => x.IsActive).ToList();

            var lst = (from m in menus
                       join um in userMenus on m.Id equals um.MenuIds
                       join u in users on um.UserId equals u.Id
                       where um.IsAllowed
                       select new ManuModel
                       {
                           ButtonImage = m.ButtonImage,
                           ButtonName = m.ButtonName,
                           ButtonText = m.ButtonText,
                           Children = m.Children,
                           FormName = m.FormName,
                           Id = m.Id,
                           IsAllowed = m.IsAllowed,
                           ParentId = m.ParentId,
                           SortOrder = m.SortOrder
                       }).ToList();


            // -----------------------------------------------------
            // حذف آیتم‌های تکراری
            // -----------------------------------------------------

            lst = lst
                .GroupBy(x => x.ButtonName)
                .Select(g => new ManuModel
                {
                    ButtonName =
                        g.Key,

                    Id =
                        g.First().Id,

                    ButtonImage =
                        g.First().ButtonImage,

                    ButtonText =
                        g.First().ButtonText,

                    FormName =
                        g.First().FormName,

                    SortOrder =
                        g.First().SortOrder,

                    ParentId =
                        g.First().ParentId
                })
                .ToList();


            // -----------------------------------------------------
            // تغییرات شما
            // -----------------------------------------------------

            foreach (var x in lst)
            {
                x.ButtonText =
                    $"{x.ButtonText} - ❤💕";

                x.ButtonImage = null;
            }


            // -----------------------------------------------------
            // Sort
            // -----------------------------------------------------

            lst =
                lst.OrderBy(x => x.SortOrder)
                   .ToList();


            // -----------------------------------------------------
            // Load Menu
            // -----------------------------------------------------

            LoadMainMenu(lst);
        }


        // =========================================================
        // LOAD MAIN MENU
        // =========================================================

        private void LoadMainMenu(
            IList<ManuModel> items)
        {
            if (menuStrip1 == null)
                throw new Exception(
                    "menuStrip1 is NULL");


            if (items == null)
                throw new Exception(
                    "items is NULL");


            _menuItems = items;


            // -----------------------------------------------------
            // SearchBox فقط یک بار ساخته می‌شود
            // -----------------------------------------------------

            CreateSearchBox();


            // -----------------------------------------------------
            // ساخت Menu
            // -----------------------------------------------------

            BuildNormalMenu();
        }


        // =========================================================
        // CREATE SEARCH BOX
        // =========================================================

        private void CreateSearchBox()
        {
            // -----------------------------------------------------
            // اگر قبلاً ساخته شده، دوباره نساز
            // -----------------------------------------------------

            if (txtMenuSearch != null)
                return;


            txtMenuSearch =
                new ToolStripTextBox
                {
                    Name =
                        "txtMenuSearch",

                    AutoSize =
                        false,

                    Width =
                        250,

                    ToolTipText =
                        "Search menu..."
                };


            // -----------------------------------------------------
            // Events
            // -----------------------------------------------------

            txtMenuSearch.TextChanged +=
                TxtMenuSearch_TextChanged;


            txtMenuSearch.KeyDown +=
                TxtMenuSearch_KeyDown;


            // -----------------------------------------------------
            // فقط یک بار اضافه شود
            // -----------------------------------------------------

            menuStrip1.Items.Add(
                txtMenuSearch);
        }


        // =========================================================
        // BUILD NORMAL MENU
        // =========================================================

        private void BuildNormalMenu()
        {
            if (_menuItems == null)
                return;

            menuStrip1.SuspendLayout();

            try
            {
                // همه آیتم‌ها به جز SearchBox پاک شوند
                RemoveMenuItemsExceptSearch();

                // Root ها
                var roots = _menuItems
                    .Where(x =>
                        x != null &&
                        x.ParentId == 0)
                    .OrderBy(x => x.SortOrder)
                    .ToList();

                // ساخت Root ها
                foreach (var root in roots)
                {
                    var rootMenu =
                        CreateMenuItem(
                            root,
                            _menuItems,
                            new HashSet<int>());

                    if (rootMenu != null)
                    {
                        InsertBeforeSearchBox(rootMenu);
                    }
                }
            }
            finally
            {
                menuStrip1.ResumeLayout();
            }

            // فقط اگر فرم Handle ساخته شده باشد Focus بده
            if (IsHandleCreated)
            {
                RestoreSearchFocus();
            }
        }


        // =========================================================
        // REMOVE MENU ITEMS EXCEPT SEARCH
        // =========================================================

        private void RemoveMenuItemsExceptSearch()
        {
            for (
                int i = menuStrip1.Items.Count - 1;
                i >= 0;
                i--)
            {
                if (menuStrip1.Items[i] !=
                    txtMenuSearch)
                {
                    menuStrip1.Items.RemoveAt(i);
                }
            }
        }


        // =========================================================
        // INSERT BEFORE SEARCH BOX
        // =========================================================

        private void InsertBeforeSearchBox(
            ToolStripItem item)
        {
            if (item == null)
                return;


            int searchIndex =
                menuStrip1.Items.IndexOf(
                    txtMenuSearch);


            if (searchIndex >= 0)
            {
                menuStrip1.Items.Insert(
                    searchIndex,
                    item);
            }
            else
            {
                menuStrip1.Items.Add(item);
            }
        }


        // =========================================================
        // CREATE NORMAL MENU ITEM
        // =========================================================

        private ToolStripMenuItem CreateMenuItem(
            ManuModel item,
            IList<ManuModel> allItems,
            HashSet<int> parents)
        {
            if (item == null)
                return null;


            // -----------------------------------------------------
            // جلوگیری از Loop
            // -----------------------------------------------------

            if (parents.Contains(item.Id))
            {
                return null;
            }


            var currentParents =
                new HashSet<int>(parents);

            currentParents.Add(item.Id);


            // -----------------------------------------------------
            // Menu
            // -----------------------------------------------------

            ToolStripMenuItem menuItem =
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


            // -----------------------------------------------------
            // Child ها
            // -----------------------------------------------------

            var children =
                allItems
                    .Where(x =>
                        x != null &&
                        x.ParentId == item.Id)
                    .OrderBy(x =>
                        x.SortOrder)
                    .ToList();


            foreach (var child in children)
            {
                var childMenu =
                    CreateMenuItem(
                        child,
                        allItems,
                        currentParents);


                if (childMenu != null)
                {
                    menuItem.DropDownItems.Add(
                        childMenu);
                }
            }


            // -----------------------------------------------------
            // Click
            // -----------------------------------------------------

            if (!string.IsNullOrWhiteSpace(
                item.FormName))
            {
                menuItem.Click +=
                    MainMenuItem_Click;
            }


            return menuItem;
        }


        // =========================================================
        // SEARCH TEXT CHANGED
        // =========================================================

        private void TxtMenuSearch_TextChanged(
            object sender,
            EventArgs e)
        {
            if (txtMenuSearch == null)
                return;


            string searchText =
                txtMenuSearch.Text.Trim();


            // -----------------------------------------------------
            // Search خالی
            // -----------------------------------------------------

            if (string.IsNullOrWhiteSpace(
                searchText))
            {
                BuildNormalMenu();

                return;
            }


            // -----------------------------------------------------
            // Search
            // -----------------------------------------------------

            SearchMenu(searchText);
        }


        // =========================================================
        // SEARCH KEY DOWN
        // =========================================================

        private void TxtMenuSearch_KeyDown(
            object sender,
            KeyEventArgs e)
        {
            // -----------------------------------------------------
            // Escape
            // -----------------------------------------------------

            if (e.KeyCode == Keys.Escape)
            {
                txtMenuSearch.Clear();

                e.SuppressKeyPress = true;

                e.Handled = true;

                BeginInvoke(new Action(() =>
                {
                    RestoreSearchFocus();
                }));

                return;
            }


            // -----------------------------------------------------
            // Enter
            // -----------------------------------------------------

            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                e.Handled = true;
            }
        }


        // =========================================================
        // SEARCH MENU
        // =========================================================

        private void SearchMenu(
            string searchText)
        {
            if (_menuItems == null)
                return;


            searchText =
                searchText.Trim();


            // -----------------------------------------------------
            // پیدا کردن Match در تمام Level ها
            // -----------------------------------------------------

            var matchedItems =
                _menuItems
                    .Where(x =>
                        x != null &&
                        !string.IsNullOrWhiteSpace(
                            x.ButtonText) &&
                        x.ButtonText.IndexOf(
                            searchText,
                            StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();


            // -----------------------------------------------------
            // Result Items
            //
            // شامل:
            // Match
            // Parent
            // Child
            // -----------------------------------------------------

            var resultItems =
                new HashSet<int>();


            foreach (var matchedItem
                in matchedItems)
            {
                // -------------------------------------------------
                // Match + Parent ها
                // -------------------------------------------------

                AddParentsToResult(
                    matchedItem,
                    resultItems);


                // -------------------------------------------------
                // Child های Match
                // -------------------------------------------------

                AddChildrenToResult(
                    matchedItem,
                    resultItems);
            }


            // -----------------------------------------------------
            // ساخت Menu
            // -----------------------------------------------------

            menuStrip1.SuspendLayout();

            try
            {
                // فقط Menu ها پاک شوند
                // SearchBox دست نخورده باقی می‌ماند

                RemoveMenuItemsExceptSearch();


                // -------------------------------------------------
                // Not Found
                // -------------------------------------------------

                if (matchedItems.Count == 0)
                {
                    ToolStripMenuItem notFound =
                        new ToolStripMenuItem
                        {
                            Name =
                                "menuNotFound",

                            Text =
                                "Not Found"
                        };


                    InsertBeforeSearchBox(
                        notFound);


                    return;
                }


                // -------------------------------------------------
                // Finded
                // -------------------------------------------------

                ToolStripMenuItem findedMenu =
                    new ToolStripMenuItem
                    {
                        Name =
                            "menuFinded",

                        Text =
                            "Finded"
                    };


                // -------------------------------------------------
                // Root ها
                // -------------------------------------------------

                var roots =
                    _menuItems
                        .Where(x =>
                            x != null &&
                            x.ParentId == 0 &&
                            resultItems.Contains(
                                x.Id))
                        .OrderBy(x =>
                            x.SortOrder)
                        .ToList();


                // -------------------------------------------------
                // ساخت Tree
                // -------------------------------------------------

                foreach (var root in roots)
                {
                    var rootMenu =
                        CreateSearchMenuItem(
                            root,
                            resultItems,
                            new HashSet<int>());


                    if (rootMenu != null)
                    {
                        findedMenu.DropDownItems.Add(
                            rootMenu);
                    }
                }


                // -------------------------------------------------
                // اضافه کردن Finded
                // -------------------------------------------------

                if (findedMenu.DropDownItems.Count > 0)
                {
                    InsertBeforeSearchBox(
                        findedMenu);
                }
            }
            finally
            {
                menuStrip1.ResumeLayout();
            }


            // -----------------------------------------------------
            // Focus
            // -----------------------------------------------------

            BeginInvoke(new Action(() =>
            {
                RestoreSearchFocus();
            }));
        }


        // =========================================================
        // ADD PARENTS TO RESULT
        // =========================================================

        private void AddParentsToResult(
            ManuModel item,
            HashSet<int> resultItems)
        {
            if (item == null)
                return;


            var current =
                item;


            var visited =
                new HashSet<int>();


            while (current != null)
            {
                // -------------------------------------------------
                // جلوگیری از Loop
                // -------------------------------------------------

                if (!visited.Add(
                    current.Id))
                {
                    break;
                }


                // -------------------------------------------------
                // Add
                // -------------------------------------------------

                resultItems.Add(
                    current.Id);


                // -------------------------------------------------
                // Root
                // -------------------------------------------------

                if (current.ParentId == 0)
                {
                    break;
                }


                // -------------------------------------------------
                // Parent
                // -------------------------------------------------

                current =
                    _menuItems
                        .FirstOrDefault(x =>
                            x != null &&
                            x.Id ==
                            current.ParentId);
            }
        }


        // =========================================================
        // ADD CHILDREN TO RESULT
        // =========================================================

        private void AddChildrenToResult(
            ManuModel parent,
            HashSet<int> resultItems)
        {
            if (parent == null)
                return;


            AddChildrenToResultInternal(
                parent,
                resultItems,
                new HashSet<int>());
        }


        // =========================================================
        // ADD CHILDREN INTERNAL
        // =========================================================

        private void AddChildrenToResultInternal(
            ManuModel parent,
            HashSet<int> resultItems,
            HashSet<int> visited)
        {
            if (parent == null)
                return;


            // -----------------------------------------------------
            // Loop
            // -----------------------------------------------------

            if (!visited.Add(
                parent.Id))
            {
                return;
            }


            // -----------------------------------------------------
            // Child ها
            // -----------------------------------------------------

            var children =
                _menuItems
                    .Where(x =>
                        x != null &&
                        x.ParentId ==
                        parent.Id)
                    .OrderBy(x =>
                        x.SortOrder)
                    .ToList();


            foreach (var child in children)
            {
                // -------------------------------------------------
                // Child
                // -------------------------------------------------

                resultItems.Add(
                    child.Id);


                // -------------------------------------------------
                // Childهای Child
                // -------------------------------------------------

                AddChildrenToResultInternal(
                    child,
                    resultItems,
                    new HashSet<int>(
                        visited));
            }
        }


        // =========================================================
        // CREATE SEARCH MENU ITEM
        // =========================================================

        private ToolStripMenuItem CreateSearchMenuItem(
            ManuModel item,
            HashSet<int> resultItems,
            HashSet<int> parents)
        {
            if (item == null)
                return null;


            // -----------------------------------------------------
            // جلوگیری از Loop
            // -----------------------------------------------------

            if (parents.Contains(
                item.Id))
            {
                return null;
            }


            var currentParents =
                new HashSet<int>(
                    parents);


            currentParents.Add(
                item.Id);


            // -----------------------------------------------------
            // Menu Item
            // -----------------------------------------------------

            ToolStripMenuItem menuItem =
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


            // -----------------------------------------------------
            // Child ها
            // -----------------------------------------------------

            var children =
                _menuItems
                    .Where(x =>
                        x != null &&
                        x.ParentId ==
                        item.Id &&
                        resultItems.Contains(
                            x.Id))
                    .OrderBy(x =>
                        x.SortOrder)
                    .ToList();


            foreach (var child in children)
            {
                var childMenu =
                    CreateSearchMenuItem(
                        child,
                        resultItems,
                        currentParents);


                if (childMenu != null)
                {
                    menuItem.DropDownItems.Add(
                        childMenu);
                }
            }


            // -----------------------------------------------------
            // Click
            // -----------------------------------------------------

            if (!string.IsNullOrWhiteSpace(
                item.FormName))
            {
                menuItem.Click +=
                    MainMenuItem_Click;
            }


            return menuItem;
        }


        // =========================================================
        // RESTORE SEARCH FOCUS
        // =========================================================

        private void RestoreSearchFocus()
        {
            if (txtMenuSearch == null)
                return;


            if (txtMenuSearch.IsDisposed)
                return;


            txtMenuSearch.Focus();


            // -----------------------------------------------------
            // Cursor آخر متن
            // -----------------------------------------------------

            txtMenuSearch.SelectionStart =
                txtMenuSearch.Text.Length;


            txtMenuSearch.SelectionLength =
                0;
        }


        // =========================================================
        // MENU CLICK
        // =========================================================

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


            if (string.IsNullOrWhiteSpace(
                formName))
            {
                return;
            }


            OpenForm(formName);
        }


        // =========================================================
        // OPEN FORM
        // =========================================================

        private void OpenForm(
            string formName)
        {
            Type formType =
                Assembly
                    .GetExecutingAssembly()
                    .GetTypes()
                    .FirstOrDefault(t =>
                        typeof(Form)
                            .IsAssignableFrom(t) &&
                        t.Name.Equals(
                            formName,
                            StringComparison.OrdinalIgnoreCase));


            // -----------------------------------------------------
            // Form پیدا نشد
            // -----------------------------------------------------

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


            // -----------------------------------------------------
            // اگر قبلاً باز است
            // -----------------------------------------------------

            foreach (
                Form form
                in Application.OpenForms)
            {
                if (form.GetType() ==
                    formType)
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


            // -----------------------------------------------------
            // ساخت Form
            // -----------------------------------------------------

            try
            {
                Form newForm =
                    (Form)Activator
                        .CreateInstance(
                            formType);


                // -------------------------------------------------
                // پاک کردن Search
                // -------------------------------------------------

                if (txtMenuSearch != null)
                {
                    txtMenuSearch.Clear();
                }


                // -------------------------------------------------
                // نمایش
                // -------------------------------------------------
                newForm.StartPosition = FormStartPosition.CenterScreen;
                newForm.ShowInTaskbar = false;
                newForm.Show(Owner == null ? this : Owner);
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
