using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AiProjects.Database
{
    public class TableUser
    {
        public IList<User> tbUser()
        {
            return new List<User>()
            {
                new User{
                    Id=1,
                    FirstName="Ehsan",
                    LastName="Nozari",
                    UserName="494250",
                    IsActive=true
                },new User{
                    Id=2,
                    FirstName="Hosein",
                    LastName="Nabizadeh",
                    UserName="493184",
                    IsActive=false
                }
            };
        }
    }
}
