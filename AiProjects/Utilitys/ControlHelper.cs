using System.Drawing;
using System.Windows.Forms;

public static class ControlHelper
{
    private static ContextMenuStrip _defaultContextMenu;

    public static ContextMenuStrip GetDefaultContextMenu()
    {
        if (_defaultContextMenu == null)
        {
            _defaultContextMenu = new ContextMenuStrip();
            //_defaultContextMenu.Renderer = new ModernMenuRenderer();
            _defaultContextMenu.Renderer = new ProfessionalLightRenderer();
            // ایجاد آیتم‌ها و تعیین نام (Name) برای دسترسی آسان‌تر در رویداد Opening
            var copyItem = new ToolStripMenuItem("Copy", AiProjects.Properties.Resources.copy) { Name = "copy" };
            var cutItem = new ToolStripMenuItem("Cut", AiProjects.Properties.Resources.cut) { Name = "cut" };
            var pasteItem = new ToolStripMenuItem("Paste", AiProjects.Properties.Resources.paste) { Name = "paste" };

            // تنظیم رویداد کلیک
            copyItem.Click += (s, e) => { if (_defaultContextMenu.SourceControl is TextBoxBase tb) tb.Copy(); };
            cutItem.Click += (s, e) => { if (_defaultContextMenu.SourceControl is TextBoxBase tb) tb.Cut(); };
            pasteItem.Click += (s, e) => { if (_defaultContextMenu.SourceControl is TextBoxBase tb) tb.Paste(); };

            _defaultContextMenu.Items.Add(copyItem);
            _defaultContextMenu.Items.Add(cutItem);
            _defaultContextMenu.Items.Add(pasteItem);

            // اضافه کردن رویداد Opening برای تغییر وضعیت دینامیک
            _defaultContextMenu.Opening += (s, e) =>
            {
                var menu = (ContextMenuStrip)s;
                if (menu.SourceControl is TextBoxBase tb)
                {
                    // اگر ReadOnly باشد، Cut و Paste غیرفعال شوند
                    bool canEdit = !tb.ReadOnly;

                    menu.Items["cut"].Enabled = canEdit;
                    menu.Items["paste"].Enabled = canEdit;
                }
            };
        }
        return _defaultContextMenu;
    }

    public static void AttachContextMenuToAllTextBoxes(Control parent)
    {
        var menu = GetDefaultContextMenu();

        foreach (Control c in parent.Controls)
        {
            if (c is TextBoxBase)
            {
                c.ContextMenuStrip = menu;
            }

            if (c.HasChildren)
            {
                AttachContextMenuToAllTextBoxes(c);
            }
        }
    }

    public class ProfessionalLightRenderer : ToolStripProfessionalRenderer
    {
        public ProfessionalLightRenderer() : base(new LightColorTable()) { }
    }

    public class LightColorTable : ProfessionalColorTable
    {
        // پس‌زمینه منو
        public override Color ToolStripDropDownBackground => Color.White;
        public override Color MenuBorder => Color.FromArgb(200, 200, 200); // حاشیه ملایم خاکستری

        // رنگ آیتم هنگام انتخاب (Hover)
        public override Color MenuItemSelected => Color.FromArgb(230, 240, 255);
        public override Color MenuItemSelectedGradientBegin => Color.FromArgb(230, 240, 255);
        public override Color MenuItemSelectedGradientEnd => Color.FromArgb(230, 240, 255);

        // رنگ حاشیه آیتم انتخاب شده
        public override Color MenuItemBorder => Color.FromArgb(180, 200, 230);

        // حاشیه کنار آیکون‌ها (Image Margin)
        public override Color ImageMarginGradientBegin => Color.FromArgb(245, 245, 245);
        public override Color ImageMarginGradientMiddle => Color.FromArgb(245, 245, 245);
        public override Color ImageMarginGradientEnd => Color.FromArgb(245, 245, 245);
    }
}

