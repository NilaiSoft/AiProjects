using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class UserMenuModel
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int MenuIds { get; set; }
    public bool IsAllowed { get; set; }
}
