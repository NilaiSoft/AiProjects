using System.Drawing;
using System.Windows.Forms;

public class ModernMenuRenderer : ToolStripProfessionalRenderer
{
    public ModernMenuRenderer() : base(new ModernColorTable()) { }
}

public class ModernColorTable : ProfessionalColorTable
{
    public override Color MenuBorder => Color.FromArgb(60, 60, 60);
    public override Color MenuItemSelected => Color.FromArgb(50, 150, 255); // رنگ آبی انتخاب شده
    public override Color MenuItemSelectedGradientBegin => Color.FromArgb(50, 150, 255);
    public override Color MenuItemSelectedGradientEnd => Color.FromArgb(50, 150, 255);
    public override Color MenuItemBorder => Color.FromArgb(50, 150, 255);
    public override Color ToolStripDropDownBackground => Color.FromArgb(30, 30, 30); // پس‌زمینه تیره
    public override Color ImageMarginGradientBegin => Color.FromArgb(30, 30, 30);
    public override Color ImageMarginGradientMiddle => Color.FromArgb(30, 30, 30);
    public override Color ImageMarginGradientEnd => Color.FromArgb(30, 30, 30);
}
