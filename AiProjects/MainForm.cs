using AForge.Math;
using AiProjects.Database;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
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
        // Windows 11 Style Custom Taskbar
        // =========================================================

        private Panel customTaskbar;

        private FlowLayoutPanel taskbarFlow;

        private readonly Dictionary<Form, Button> taskbarItems =
            new Dictionary<Form, Button>();

        private Form activeTaskbarForm = null;

        private const int TaskbarHeight = 52;

        private const int TaskbarButtonHeight = 40;

        private const int TaskbarButtonDefaultWidth = 170;

        private const int TaskbarButtonMinWidth = 72;


        // =========================================================
        // Constructor
        // =========================================================

        public MainForm()
        {
            InitializeComponent();


            // =====================================================
            // AForge Test
            // =====================================================

            var complex =
                new Complex(3, 4);

            var tets =
                complex.Re;

            var tets2 =
                complex.Im;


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
            // تغییرات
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

            taskbarFlow.Resize +=
                TaskbarFlow_Resize;

            taskbarFlow.AutoScroll =
                false;
        }


        // =========================================================
        // TASKBAR FLOW RESIZE
        // =========================================================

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

                e.SuppressKeyPress =
                    true;

                e.Handled =
                    true;

                BeginInvoke(new Action(() =>
                {
                    RestoreSearchFocus();
                }));

                return;
            }


            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress =
                    true;

                e.Handled =
                    true;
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


            foreach (
                var matchedItem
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
            // =====================================================
            // پیدا کردن Type
            // =====================================================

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


            // =====================================================
            // Form پیدا نشد
            // =====================================================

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


            // =====================================================
            // اگر قبلاً باز است
            // =====================================================

            foreach (
                Form form
                in Application.OpenForms)
            {
                if (form == this)
                    continue;


                if (form.GetType() ==
                    formType)
                {
                    if (!form.Visible)
                    {
                        form.Show(
                            Owner == null
                                ? this
                                : Owner);
                    }


                    if (form.WindowState ==
                        FormWindowState.Minimized)
                    {
                        form.WindowState =
                            FormWindowState.Normal;
                    }


                    form.ShowInTaskbar =
                        false;


                    activeTaskbarForm =
                        form;


                    form.BringToFront();

                    form.Activate();


                    UpdateAllTaskbarButtons();

                    return;
                }
            }


            // =====================================================
            // ساخت Form
            // =====================================================

            try
            {
                Form newForm =
                    (Form)Activator
                        .CreateInstance(
                            formType);


                // =================================================
                // پاک کردن Search
                // =================================================

                if (txtMenuSearch != null)
                {
                    txtMenuSearch.Clear();
                }


                // =================================================
                // تنظیمات Form
                // =================================================

                newForm.StartPosition =
                    FormStartPosition.CenterScreen;


                newForm.ShowInTaskbar =
                    false;


                // =================================================
                // ثبت Taskbar
                // =================================================

                RegisterFormInTaskbar(
                    newForm);


                // =================================================
                // Active Form
                // =================================================

                activeTaskbarForm =
                    newForm;


                // =================================================
                // نمایش
                // =================================================

                newForm.Show(
                    Owner == null
                        ? this
                        : Owner);


                newForm.ShowInTaskbar =
                    false;


                newForm.BringToFront();

                newForm.Activate();


                UpdateAllTaskbarButtons();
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
        // INITIALIZE WINDOWS 11 STYLE TASKBAR
        // =========================================================

        private void InitializeCustomTaskbar()
        {
            if (customTaskbar != null)
                return;


            // =====================================================
            // Main Taskbar
            // =====================================================

            customTaskbar =
                new Panel
                {
                    Name =
                        "customTaskbar",

                    Dock =
                        DockStyle.Bottom,

                    Height =
                        TaskbarHeight,

                    BackColor =
                        Color.FromArgb(
                            243,
                            243,
                            243),

                    Padding =
                        new Padding(
                            8,
                            6,
                            8,
                            6)
                };


            customTaskbar.Paint +=
                CustomTaskbar_Paint;


            // =====================================================
            // Flow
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
                        false,

                    Padding =
                        new Padding(0),

                    Margin =
                        new Padding(0)
                };


            taskbarFlow.Resize +=
                TaskbarFlow_Resize;


            // =====================================================
            // Add Flow
            // =====================================================

            customTaskbar.Controls.Add(
                taskbarFlow);


            // =====================================================
            // Add Taskbar
            // =====================================================

            Controls.Add(
                customTaskbar);


            customTaskbar.BringToFront();
        }


        // =========================================================
        // TASKBAR PAINT
        // =========================================================

        private void CustomTaskbar_Paint(
            object sender,
            PaintEventArgs e)
        {
            using (
                Pen pen =
                    new Pen(
                        Color.FromArgb(
                            225,
                            225,
                            225),
                        1))
            {
                e.Graphics.DrawLine(
                    pen,
                    0,
                    0,
                    customTaskbar.Width,
                    0);
            }
        }


        // =========================================================
        // REGISTER FORM IN TASKBAR
        // =========================================================

        private void RegisterFormInTaskbar(
            Form form)
        {
            if (form == null)
                return;


            if (form.IsDisposed)
                return;


            if (taskbarItems.ContainsKey(
                form))
            {
                return;
            }


            form.ShowInTaskbar =
                false;


            // =====================================================
            // Taskbar Button
            // =====================================================

            Button taskButton =
                new Button
                {
                    Name =
                        "taskButton_" +
                        form.Name,

                    Width =
                        TaskbarButtonDefaultWidth,

                    Height =
                        TaskbarButtonHeight,

                    AutoSize =
                        false,

                    Text =
                        GetFormTitle(form),

                    Tag =
                        form,

                    FlatStyle =
                        FlatStyle.Flat,

                    BackColor =
                        Color.FromArgb(
                            243,
                            243,
                            243),

                    ForeColor =
                        Color.FromArgb(
                            32,
                            32,
                            32),

                    Cursor =
                        Cursors.Hand,

                    Margin =
                        new Padding(
                            3,
                            0,
                            3,
                            0),

                    Padding =
                        new Padding(
                            8,
                            0,
                            8,
                            0),

                    TextAlign =
                        ContentAlignment.MiddleCenter,

                    UseCompatibleTextRendering =
                        true
                };


            // =====================================================
            // Border
            // =====================================================

            taskButton.FlatAppearance.BorderSize =
                0;


            taskButton.FlatAppearance
                .MouseOverBackColor =
                Color.FromArgb(
                    230,
                    230,
                    230);


            taskButton.FlatAppearance
                .MouseDownBackColor =
                Color.FromArgb(
                    215,
                    215,
                    215);


            // =====================================================
            // Rounded
            // =====================================================

            MakeRoundedControl(
                taskButton,
                8);


            // =====================================================
            // Click
            // =====================================================

            taskButton.Click +=
                TaskbarButton_Click;


            // =====================================================
            // Hover
            // =====================================================

            taskButton.MouseEnter +=
                TaskbarButton_MouseEnter;

            taskButton.MouseLeave +=
                TaskbarButton_MouseLeave;


            // =====================================================
            // Form Events
            // =====================================================

            form.Resize +=
                ChildForm_Resize;

            form.Activated +=
                ChildForm_Activated;

            form.Deactivate +=
                ChildForm_Deactivate;

            form.FormClosed +=
                ChildForm_FormClosed;


            // =====================================================
            // Dictionary
            // =====================================================

            taskbarItems.Add(
                form,
                taskButton);


            // =====================================================
            // Add Button
            // =====================================================

            taskbarFlow.Controls.Add(
                taskButton);


            // =====================================================
            // Icon
            // =====================================================

            AddFormIconToTaskbarItem(
                form,
                taskButton);


            // =====================================================
            // Update
            // =====================================================

            UpdateTaskbarButton(
                form);


            ResizeTaskbarButtons();
        }


        // =========================================================
        // GET FORM TITLE
        // =========================================================

        private string GetFormTitle(
            Form form)
        {
            if (form == null)
                return "";


            string title =
                string.IsNullOrWhiteSpace(
                    form.Text)
                    ? form.Name
                    : form.Text;


            return title;
        }


        // =========================================================
        // ADD FORM ICON
        // =========================================================

        private void AddFormIconToTaskbarItem(
            Form form,
            Button taskButton)
        {
            if (form == null ||
                taskButton == null)
            {
                return;
            }


            if (form.Icon == null)
                return;


            try
            {
                using (
                    Bitmap original =
                        form.Icon.ToBitmap())
                {
                    int iconSize =
                        22;


                    Bitmap resized =
                        new Bitmap(
                            iconSize,
                            iconSize);


                    using (
                        Graphics g =
                            Graphics.FromImage(
                                resized))
                    {
                        g.Clear(
                            Color.Transparent);


                        g.InterpolationMode =
                            InterpolationMode
                                .HighQualityBicubic;


                        g.SmoothingMode =
                            SmoothingMode
                                .HighQuality;


                        g.PixelOffsetMode =
                            PixelOffsetMode
                                .HighQuality;


                        g.DrawImage(
                            original,
                            new Rectangle(
                                0,
                                0,
                                iconSize,
                                iconSize));
                    }


                    taskButton.Image =
                        resized;
                }


                taskButton.ImageAlign =
                    ContentAlignment.MiddleLeft;


                taskButton.TextImageRelation =
                    TextImageRelation
                        .ImageBeforeText;


                taskButton.TextAlign =
                    ContentAlignment.MiddleCenter;
            }
            catch
            {
                // بدون Icon نیز Taskbar کار می‌کند.
            }
        }


        // =========================================================
        // RESIZE TASKBAR BUTTONS
        // =========================================================

        private void ResizeTaskbarButtons()
        {
            if (taskbarFlow == null)
                return;


            int count =
                taskbarFlow.Controls.Count;


            if (count == 0)
                return;


            int availableWidth =
                taskbarFlow.ClientSize.Width;


            const int marginWidth =
                6;


            int requiredWidth =
                count *
                (
                    TaskbarButtonDefaultWidth +
                    marginWidth
                );


            int buttonWidth;


            // =====================================================
            // فضای کافی
            // =====================================================

            if (requiredWidth <=
                availableWidth)
            {
                buttonWidth =
                    TaskbarButtonDefaultWidth;
            }
            else
            {
                buttonWidth =
                    (
                        availableWidth -
                        (count * marginWidth)
                    )
                    / count;


                if (buttonWidth <
                    TaskbarButtonMinWidth)
                {
                    buttonWidth =
                        TaskbarButtonMinWidth;
                }
            }


            // =====================================================
            // Apply
            // =====================================================

            foreach (
                Control control
                in taskbarFlow.Controls)
            {
                if (control is Button button)
                {
                    button.Width =
                        buttonWidth;

                    button.Height =
                        TaskbarButtonHeight;


                    MakeRoundedControl(
                        button,
                        8);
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


            // =====================================================
            // Active Form => Hide
            // =====================================================

            if (
                activeTaskbarForm == form &&
                form.Visible &&
                Form.ActiveForm == form)
            {
                form.Hide();

                activeTaskbarForm =
                    null;

                UpdateAllTaskbarButtons();

                return;
            }


            // =====================================================
            // Hidden
            // =====================================================

            if (!form.Visible)
            {
                form.Show(
                    Owner == null
                        ? this
                        : Owner);
            }


            // =====================================================
            // Minimized
            // =====================================================

            if (activeTaskbarForm == form)
            {
                form.Visible = false;
                activeTaskbarForm = null;
            }else
            {
                form.BringToFront();
                form.Activate();
                activeTaskbarForm = form;
            }


            // =====================================================
            // Windows Taskbar
            // =====================================================

            form.ShowInTaskbar =
            false;


            // =====================================================
            // Active
            // =====================================================

            //if (activeTaskbarForm == form)
            //{
            //    if (form.Visible)
            //        form.Visible = false;
            //}
            //else
            //{

            //activeTaskbarForm = form;
            //}


            // =====================================================
            // Update
            // =====================================================

            UpdateAllTaskbarButtons();
        }


        // =========================================================
        // TASKBAR BUTTON MOUSE ENTER
        // =========================================================

        private void TaskbarButton_MouseEnter(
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


            if (Form.ActiveForm ==
                form)
            {
                button.BackColor =
                    Color.FromArgb(
                        215,
                        232,
                        250);
            }
            else
            {
                button.BackColor =
                    Color.FromArgb(
                        230,
                        230,
                        230);
            }
        }


        // =========================================================
        // TASKBAR BUTTON MOUSE LEAVE
        // =========================================================

        private void TaskbarButton_MouseLeave(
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


            UpdateTaskbarButton(
                form);
        }


        // =========================================================
        // MAKE ROUNDED CONTROL
        // =========================================================

        private void MakeRoundedControl(
            Control control,
            int radius)
        {
            if (control == null)
                return;


            if (control.Width <= 0 ||
                control.Height <= 0)
            {
                return;
            }


            GraphicsPath path =
                new GraphicsPath();


            int diameter =
                radius * 2;


            Rectangle rect =
                new Rectangle(
                    0,
                    0,
                    control.Width,
                    control.Height);


            path.AddArc(
                rect.X,
                rect.Y,
                diameter,
                diameter,
                180,
                90);


            path.AddArc(
                rect.Right - diameter,
                rect.Y,
                diameter,
                diameter,
                270,
                90);


            path.AddArc(
                rect.Right - diameter,
                rect.Bottom - diameter,
                diameter,
                diameter,
                0,
                90);


            path.AddArc(
                rect.X,
                rect.Bottom - diameter,
                diameter,
                diameter,
                90,
                90);


            path.CloseFigure();


            Region oldRegion =
                control.Region;


            control.Region =
                new Region(path);


            if (oldRegion != null)
            {
                oldRegion.Dispose();
            }


            path.Dispose();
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
                form.WindowState =
                    FormWindowState.Normal;


                form.Hide();


                form.ShowInTaskbar =
                    false;


                if (activeTaskbarForm ==
                    form)
                {
                    activeTaskbarForm =
                        null;
                }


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

        private void ChildForm_Activated(
            object sender,
            EventArgs e)
        {
            Form form =
                sender as Form;


            if (form == null)
                return;


            //activeTaskbarForm =
                //form;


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
                if (taskbarFlow != null &&
                    !taskbarFlow.IsDisposed)
                {
                    taskbarFlow.Controls.Remove(
                        button);
                }


                if (button != null &&
                    !button.IsDisposed)
                {
                    if (button.Image != null)
                    {
                        Image image =
                            button.Image;

                        button.Image =
                            null;

                        image.Dispose();
                    }


                    button.Dispose();
                }


                taskbarItems.Remove(
                    form);
            }


            if (activeTaskbarForm ==
                form)
            {
                activeTaskbarForm =
                    null;
            }


            // =====================================================
            // Events
            // =====================================================

            form.Resize -=
                ChildForm_Resize;

            form.Activated -=
                ChildForm_Activated;

            form.Deactivate -=
                ChildForm_Deactivate;

            form.FormClosed -=
                ChildForm_FormClosed;


            ResizeTaskbarButtons();

            UpdateAllTaskbarButtons();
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


            // =====================================================
            // Text
            // =====================================================

            button.Text =
                GetFormTitle(form);


            // =====================================================
            // Hidden / Minimized
            // =====================================================

            if (!form.Visible ||
                form.WindowState ==
                FormWindowState.Minimized)
            {
                button.BackColor =
                    Color.FromArgb(
                        243,
                        243,
                        243);

                button.ForeColor =
                    Color.FromArgb(
                        90,
                        90,
                        90);

                button.FlatAppearance
                    .MouseOverBackColor =
                    Color.FromArgb(
                        230,
                        230,
                        230);

                return;
            }


            // =====================================================
            // Active
            // =====================================================

            if (Form.ActiveForm ==
                form)
            {
                button.BackColor =
                    Color.FromArgb(
                        225,
                        238,
                        252);

                button.ForeColor =
                    Color.FromArgb(
                        0,
                        80,
                        160);

                button.FlatAppearance
                    .MouseOverBackColor =
                    Color.FromArgb(
                        215,
                        232,
                        250);
            }
            else
            {
                button.BackColor =
                    Color.FromArgb(
                        243,
                        243,
                        243);

                button.ForeColor =
                    Color.FromArgb(
                        32,
                        32,
                        32);

                button.FlatAppearance
                    .MouseOverBackColor =
                    Color.FromArgb(
                        230,
                        230,
                        230);
            }


            MakeRoundedControl(
                button,
                8);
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
            // =====================================================
            // Remove Events
            // =====================================================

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


            // =====================================================
            // Dispose Taskbar Buttons
            // =====================================================

            foreach (
                Button button
                in taskbarItems.Values.ToList())
            {
                if (button == null ||
                    button.IsDisposed)
                {
                    continue;
                }


                if (button.Image != null)
                {
                    Image image =
                        button.Image;

                    button.Image =
                        null;

                    image.Dispose();
                }


                button.Dispose();
            }


            taskbarItems.Clear();


            // =====================================================
            // Dispose Taskbar
            // =====================================================

            if (customTaskbar != null)
            {
                customTaskbar.Dispose();

                customTaskbar =
                    null;
            }


            taskbarFlow =
                null;


            activeTaskbarForm =
                null;


            // =====================================================
            // Base
            // =====================================================

            base.OnFormClosed(e);
        }
    }
}
