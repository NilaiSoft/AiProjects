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

        private IList<ManuModel> _menuItems;

        private ToolStripTextBox txtMenuSearch;


        // =========================================================
        // Custom Taskbar
        // =========================================================

        private Panel customTaskbar;

        private readonly Dictionary<Form, Button> taskbarItems =
            new Dictionary<Form, Button>();


        // =========================================================
        // Constructor
        // =========================================================

        public MainForm()
        {
            InitializeComponent();

            // =====================================================
            // AForge Test
            // =====================================================

            var complex = new Complex(3, 4);

            var tets = complex.Re;
            var tets2 = complex.Im;


            // =====================================================
            // Main Form
            // =====================================================

            this.Text =
                "منوی عمودی در WinForms";

            this.WindowState =
                FormWindowState.Maximized;


            // =====================================================
            // Sidebar
            // =====================================================

            sidebar =
                new Panel
                {
                    Size =
                        new Size(
                            400,
                            this.Height),

                    BackColor =
                        Color.DarkSlateGray,

                    Dock =
                        DockStyle.Right
                };


            // =====================================================
            // دریافت Menu
            // =====================================================

            var menus =
                new TableMenu()
                    .tbMenu()
                    .Where(x => x.IsAllowed)
                    .ToList();


            var userMenus =
                new TableUserMenu()
                    .tbUserMenu()
                    .Where(x => x.UserId == 1)
                    .ToList();


            var users =
                new TableUser()
                    .tbUser()
                    .Where(x => x.IsActive)
                    .ToList();


            var lst =
                (
                    from m in menus

                    join um in userMenus
                        on m.Id equals um.MenuIds

                    join u in users
                        on um.UserId equals u.Id

                    where um.IsAllowed

                    select new ManuModel
                    {
                        ButtonImage =
                            m.ButtonImage,

                        ButtonName =
                            m.ButtonName,

                        ButtonText =
                            m.ButtonText,

                        Children =
                            m.Children,

                        FormName =
                            m.FormName,

                        Id =
                            m.Id,

                        IsAllowed =
                            m.IsAllowed,

                        ParentId =
                            m.ParentId,

                        SortOrder =
                            m.SortOrder
                    }
                )
                .ToList();


            // =====================================================
            // حذف آیتم‌های تکراری
            // =====================================================

            lst =
                lst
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


            // =====================================================
            // تغییرات شما
            // =====================================================

            foreach (var x in lst)
            {
                x.ButtonText =
                    $"{x.ButtonText} - ❤💕";

                x.ButtonImage = null;
            }


            // =====================================================
            // Sort
            // =====================================================

            lst =
                lst
                    .OrderBy(x => x.SortOrder)
                    .ToList();


            // =====================================================
            // Load Menu
            // =====================================================

            LoadMainMenu(lst);


            // =====================================================
            // Custom Taskbar
            // =====================================================

            InitializeCustomTaskbar();
            taskbarFlow.Resize += TaskbarFlow_Resize;
            taskbarFlow.AutoScroll = false;
        }

        private void TaskbarFlow_Resize(
    object sender,
    EventArgs e)
        {
            ResizeTaskbarButtons();
        }


        // =========================================================
        // LOAD MAIN MENU
        // =========================================================

        private void LoadMainMenu(
            IList<ManuModel> items)
        {
            if (menuStrip1 == null)
            {
                throw new Exception(
                    "menuStrip1 is NULL");
            }


            if (items == null)
            {
                throw new Exception(
                    "items is NULL");
            }


            _menuItems =
                items;


            CreateSearchBox();

            BuildNormalMenu();
        }


        // =========================================================
        // CREATE SEARCH BOX
        // =========================================================

        private void CreateSearchBox()
        {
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


            txtMenuSearch.TextChanged +=
                TxtMenuSearch_TextChanged;


            txtMenuSearch.KeyDown +=
                TxtMenuSearch_KeyDown;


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
                RemoveMenuItemsExceptSearch();


                var roots =
                    _menuItems
                        .Where(x =>
                            x != null &&
                            x.ParentId == 0)
                        .OrderBy(x =>
                            x.SortOrder)
                        .ToList();


                foreach (var root in roots)
                {
                    var rootMenu =
                        CreateMenuItem(
                            root,
                            _menuItems,
                            new HashSet<int>());


                    if (rootMenu != null)
                    {
                        InsertBeforeSearchBox(
                            rootMenu);
                    }
                }
            }
            finally
            {
                menuStrip1.ResumeLayout();
            }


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


            if (parents.Contains(item.Id))
                return null;


            var currentParents =
                new HashSet<int>(parents);

            currentParents.Add(
                item.Id);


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


            if (string.IsNullOrWhiteSpace(
                searchText))
            {
                BuildNormalMenu();

                return;
            }


            SearchMenu(searchText);
        }


        // =========================================================
        // SEARCH KEY DOWN
        // =========================================================

        private void TxtMenuSearch_KeyDown(
            object sender,
            KeyEventArgs e)
        {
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


            var resultItems =
                new HashSet<int>();


            foreach (var matchedItem
                in matchedItems)
            {
                AddParentsToResult(
                    matchedItem,
                    resultItems);


                AddChildrenToResult(
                    matchedItem,
                    resultItems);
            }


            menuStrip1.SuspendLayout();

            try
            {
                RemoveMenuItemsExceptSearch();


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


                ToolStripMenuItem findedMenu =
                    new ToolStripMenuItem
                    {
                        Name =
                            "menuFinded",

                        Text =
                            "Finded"
                    };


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
                if (!visited.Add(
                    current.Id))
                {
                    break;
                }


                resultItems.Add(
                    current.Id);


                if (current.ParentId == 0)
                {
                    break;
                }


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


            if (!visited.Add(
                parent.Id))
            {
                return;
            }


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
                resultItems.Add(
                    child.Id);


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
            // -----------------------------------------------------
            // پیدا کردن Type
            // -----------------------------------------------------

            Type formType =
                Assembly
                    .GetExecutingAssembly()
                    .GetTypes()
                    .FirstOrDefault(t =>
                        typeof(Form)
                            .IsAssignableFrom(t) &&
                        t != typeof(MainForm) &&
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
                if (form == this)
                    continue;


                if (form.GetType() ==
                    formType)
                {
                    // اگر مخفی است
                    if (!form.Visible)
                    {
                        form.Show(Owner == null ? this : Owner);
                    }


                    // اگر Minimize شده
                    if (form.WindowState ==
                        FormWindowState.Minimized)
                    {
                        form.WindowState =
                            FormWindowState.Normal;
                    }


                    form.ShowInTaskbar =
                        false;


                    form.BringToFront();

                    form.Activate();


                    UpdateAllTaskbarButtons();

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
                // تنظیمات Form
                // -------------------------------------------------

                newForm.StartPosition =
                    FormStartPosition.CenterScreen;


                // خیلی مهم:
                // در Windows Taskbar نمایش داده نشود

                newForm.ShowInTaskbar =
                    false;


                // -------------------------------------------------
                // ثبت در Custom Taskbar
                // -------------------------------------------------

                RegisterFormInTaskbar(
                    newForm);


                // -------------------------------------------------
                // نمایش بدون Owner
                // -------------------------------------------------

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


        // =========================================================
        // INITIALIZE CUSTOM TASKBAR
        // =========================================================

        // =========================================================
        // INITIALIZE CUSTOM TASKBAR
        // =========================================================
        private FlowLayoutPanel taskbarFlow;

        private void InitializeCustomTaskbar()
        {
            if (customTaskbar != null)
                return;


            // =====================================================
            // Main Taskbar Panel
            // =====================================================

            customTaskbar =
                new Panel
                {
                    Name =
                        "customTaskbar",

                    Dock =
                        DockStyle.Bottom,

                    Height =
                        45,

                    BackColor =
                        Color.FromArgb(
                            35,
                            35,
                            35),

                    Padding =
                        new Padding(5)
                };


            // =====================================================
            // FlowLayout
            // =====================================================

            taskbarFlow =
                new FlowLayoutPanel
                {
                    Name =
                        "taskbarFlow",

                    Dock =
                        DockStyle.Fill,

                    BackColor =
                        Color.Transparent,

                    FlowDirection =
                        FlowDirection.LeftToRight,

                    WrapContents =
                        false,

                    AutoScroll =
                        true,

                    Padding =
                        new Padding(0),

                    Margin =
                        new Padding(0)
                };


            // =====================================================
            // اضافه کردن Flow به Taskbar
            // =====================================================

            customTaskbar.Controls.Add(
                taskbarFlow);


            // =====================================================
            // اضافه کردن Taskbar به MainForm
            // =====================================================

            Controls.Add(
                customTaskbar);


            customTaskbar.BringToFront();
        }



        // =========================================================
        // REGISTER FORM IN CUSTOM TASKBAR
        // =========================================================

        private void RegisterFormInTaskbar(
            Form form)
        {
            if (form == null)
                return;


            if (form.IsDisposed)
                return;


            if (taskbarItems.ContainsKey(form))
                return;


            // =====================================================
            // خیلی مهم
            // =====================================================

            form.ShowInTaskbar =
                false;


            // =====================================================
            // Button
            // =====================================================

            Button taskButton =
                new Button
                {
                    Name =
                        "taskButton_" +
                        form.Name,

                    Width =
                        160,

                    Height =
                        35,

                    AutoSize =
                        false,

                    Text =
                        string.IsNullOrWhiteSpace(
                            form.Text)
                            ? form.Name
                            : form.Text,

                    Tag =
                        form,

                    FlatStyle =
                        FlatStyle.Flat,

                    BackColor =
                        Color.FromArgb(
                            55,
                            55,
                            55),

                    ForeColor =
                        Color.White,

                    Cursor =
                        Cursors.Hand,

                    Margin =
                        new Padding(2),

                    TextAlign =
                        ContentAlignment.MiddleCenter
                };


            // -----------------------------------------------------
            // Border
            // -----------------------------------------------------

            taskButton.FlatAppearance.BorderSize =
                0;


            taskButton.FlatAppearance.MouseOverBackColor =
                Color.FromArgb(
                    75,
                    75,
                    75);


            taskButton.FlatAppearance.MouseDownBackColor =
                Color.FromArgb(
                    90,
                    90,
                    90);


            // -----------------------------------------------------
            // Click
            // -----------------------------------------------------

            taskButton.Click +=
                TaskbarButton_Click;


            // -----------------------------------------------------
            // Form Events
            // -----------------------------------------------------

            form.Resize +=
                ChildForm_Resize;


            form.Activated +=
                ChildForm_Activated;


            form.Deactivate +=
                ChildForm_Deactivate;


            form.FormClosed +=
                ChildForm_FormClosed;


            // -----------------------------------------------------
            // اضافه کردن به Dictionary
            // -----------------------------------------------------

            // =====================================================
            // اضافه کردن به Dictionary
            // =====================================================

            taskbarItems.Add(
                form,
                taskButton);


            // =====================================================
            // اضافه کردن Button به FlowLayout
            // =====================================================

            taskbarFlow.Controls.Add(
                taskButton);


            // =====================================================
            // وضعیت اولیه
            // =====================================================

            UpdateTaskbarButton(
                form);

            ResizeTaskbarButtons();

            AddFormIconToTaskbarItem(form, taskButton);
        }

        void AddFormIconToTaskbarItem(Form form, Button taskButton)
        {
            // =====================================================
            // آیکون Form
            // =====================================================

            if (form.Icon != null)
            {
                int imageWidth = taskButton.Width / 6;

                using (Bitmap original = form.Icon.ToBitmap())
                {
                    double ratio =
                        (double)original.Height /
                        original.Width;

                    int imageHeight =
                        (int)(imageWidth * ratio);

                    Bitmap resized =
                        new Bitmap(
                            imageWidth,
                            imageHeight);

                    using (Graphics g =
                        Graphics.FromImage(resized))
                    {
                        g.InterpolationMode =
                            System.Drawing.Drawing2D
                                .InterpolationMode.HighQualityBicubic;

                        g.DrawImage(
                            original,
                            0,
                            0,
                            imageWidth,
                            imageHeight);
                    }

                    taskButton.Image = resized;
                }

                //taskButton.Padding =
                //    new Padding(8, 0, 8, 0);

                taskButton.ImageAlign =
                    ContentAlignment.MiddleLeft;

                taskButton.TextImageRelation =
                    TextImageRelation.ImageBeforeText;

                taskButton.TextAlign =
                    ContentAlignment.MiddleCenter;
            }
        }

        private void ResizeTaskbarButtons()
        {
            if (taskbarFlow == null)
                return;

            int count = taskbarFlow.Controls.Count;

            if (count == 0)
                return;

            const int defaultWidth = 160;
            const int minWidth = 60;

            int marginWidth = 4;

            int availableWidth =
                taskbarFlow.ClientSize.Width;

            // عرض موردنیاز با اندازه پیشفرض
            int requiredWidth =
                (defaultWidth + marginWidth) * count;

            int buttonWidth;

            // اگر جا داریم، همان 160 باقی بماند
            if (requiredWidth <= availableWidth)
            {
                buttonWidth = defaultWidth;
            }
            else
            {
                // اگر جا نداریم، Buttonها کوچک شوند
                buttonWidth =
                    (availableWidth - (count * marginWidth))
                    / count;

                if (buttonWidth < minWidth)
                    buttonWidth = minWidth;
            }

            foreach (Control control in taskbarFlow.Controls)
            {
                if (control is Button button)
                {
                    button.Width = buttonWidth;
                }
            }
        }

        // =========================================================
        // TASKBAR BUTTON CLICK
        // =========================================================

        private void TaskbarButton_Click(
            object sender,
            EventArgs e)
        {
            Button button =
                sender as Button;


            if (button == null)
                return;


            Form form =
                button.Tag as Form;


            if (form == null)
                return;


            if (form.IsDisposed)
                return;


            // -----------------------------------------------------
            // نمایش
            // -----------------------------------------------------

            if (Application.OpenForms[form.Name] == null)
                form.Show(Owner == null ? this : Owner);
            else
            {
                if (!form.Visible)
                    form.Visible = true;
                else if(activeTaskbarForm == form)
                    form.Visible = false;
            }


            // -----------------------------------------------------
            // جلوگیری از Windows Taskbar
            // -----------------------------------------------------

            form.ShowInTaskbar =
                false;


            // -----------------------------------------------------
            // Normal
            // -----------------------------------------------------

            form.WindowState =
                FormWindowState.Normal;


            // -----------------------------------------------------
            // فعال
            // -----------------------------------------------------

            form.BringToFront();

            form.Activate();


            // -----------------------------------------------------
            // Update
            // -----------------------------------------------------

            UpdateAllTaskbarButtons();
        }


        // =========================================================
        // CHILD FORM RESIZE
        // =========================================================

        private void ChildForm_Resize(
            object sender,
            EventArgs e)
        {
            Form form =
                sender as Form;


            if (form == null)
                return;


            if (!taskbarItems.ContainsKey(
                form))
            {
                return;
            }


            // =====================================================
            // Minimize
            // =====================================================

            if (form.WindowState ==
                FormWindowState.Minimized)
            {
                // اول Normal
                form.WindowState =
                    FormWindowState.Normal;


                // سپس Hide
                form.Hide();


                // مهم:
                // دوباره Windows Taskbar را خاموش کن

                form.ShowInTaskbar =
                    false;


                // Custom Taskbar باقی می‌ماند

                UpdateTaskbarButton(
                    form);

                return;
            }


            UpdateTaskbarButton(
                form);
        }


        // =========================================================
        // CHILD FORM ACTIVATED
        // =========================================================
        private Form activeTaskbarForm = null;

        private void ChildForm_Activated(
            object sender,
            EventArgs e)
        {
            Form form =
                sender as Form;


            if (form == null)
                return;

            activeTaskbarForm = form;

            form.ShowInTaskbar =
                false;


            UpdateAllTaskbarButtons();
        }


        // =========================================================
        // CHILD FORM DEACTIVATED
        // =========================================================

        private void ChildForm_Deactivate(
            object sender,
            EventArgs e)
        {
            Form form =
                sender as Form;


            if (form == null)
                return;


            UpdateAllTaskbarButtons();
        }


        // =========================================================
        // CHILD FORM CLOSED
        // =========================================================

        private void ChildForm_FormClosed(
            object sender,
            FormClosedEventArgs e)
        {
            Form form =
                sender as Form;


            if (form == null)
                return;


            Button button;


            if (taskbarItems.TryGetValue(
                form,
                out button))
            {
                if (customTaskbar != null)
                {
                    customTaskbar.Controls.Remove(
                        button);
                }


                button.Dispose();


                taskbarItems.Remove(
                    form);
            }


            // -----------------------------------------------------
            // Event ها
            // -----------------------------------------------------

            form.Resize -=
                ChildForm_Resize;

            form.Activated -=
                ChildForm_Activated;

            form.Deactivate -=
                ChildForm_Deactivate;

            form.FormClosed -=
                ChildForm_FormClosed;
        }


        // =========================================================
        // UPDATE TASKBAR BUTTON
        // =========================================================

        private void UpdateTaskbarButton(
            Form form)
        {
            if (form == null)
                return;


            Button button;


            if (!taskbarItems.TryGetValue(
                form,
                out button))
            {
                return;
            }


            // -----------------------------------------------------
            // Text
            // -----------------------------------------------------

            button.Text =
                string.IsNullOrWhiteSpace(
                    form.Text)
                    ? form.Name
                    : form.Text;


            // -----------------------------------------------------
            // Minimized / Hidden
            // -----------------------------------------------------

            if (!form.Visible ||
                form.WindowState ==
                FormWindowState.Minimized)
            {
                button.BackColor =
                    Color.FromArgb(
                        70,
                        70,
                        70);

                button.ForeColor =
                    Color.LightGray;

                return;
            }


            // -----------------------------------------------------
            // Active
            // -----------------------------------------------------

            if (Form.ActiveForm == form)
            {
                button.BackColor =
                    Color.FromArgb(
                        0,
                        120,
                        215);

                button.ForeColor =
                    Color.White;
            }
            else
            {
                button.BackColor =
                    Color.FromArgb(
                        55,
                        55,
                        55);

                button.ForeColor =
                    Color.White;
            }
        }


        // =========================================================
        // UPDATE ALL TASKBAR BUTTONS
        // =========================================================

        private void UpdateAllTaskbarButtons()
        {
            foreach (
                Form form
                in taskbarItems.Keys.ToList())
            {
                if (form == null ||
                    form.IsDisposed)
                {
                    continue;
                }


                UpdateTaskbarButton(
                    form);
            }
        }


        // =========================================================
        // MAIN FORM CLOSED
        // =========================================================

        protected override void OnFormClosed(
            FormClosedEventArgs e)
        {
            // -----------------------------------------------------
            // پاک کردن Event ها
            // -----------------------------------------------------

            foreach (
                Form form
                in taskbarItems.Keys.ToList())
            {
                if (form == null ||
                    form.IsDisposed)
                {
                    continue;
                }


                form.Resize -=
                    ChildForm_Resize;

                form.Activated -=
                    ChildForm_Activated;

                form.Deactivate -=
                    ChildForm_Deactivate;

                form.FormClosed -=
                    ChildForm_FormClosed;
            }


            taskbarItems.Clear();


            if (customTaskbar != null)
            {
                customTaskbar.Dispose();

                customTaskbar =
                    null;
            }


            base.OnFormClosed(e);
        }
    }
}
