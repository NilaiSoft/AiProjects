using System.Collections.Generic;
using System.Drawing;
public class ManuModel
{
    public int Id { get; set; }
    public int ParentId { get; set; }
    public string ButtonName { get; set; }
    public string ButtonText { get; set; }
    public Image ButtonImage { get; set; }
    public string FormName { get; set; }
    public int SortOrder { get; set; }
    public bool IsAllowed { get; set; }
    public List<ManuModel> Children { get; set; }
    public ManuModel()
    {
        Children = new List<ManuModel>();
    }
}
