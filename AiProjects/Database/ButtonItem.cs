using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
