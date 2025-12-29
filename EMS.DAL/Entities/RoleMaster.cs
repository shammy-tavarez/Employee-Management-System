using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EMS.DAL.Entities
{
    public class RoleMaster
    {
        public int Id { get; set; }  // Auto increment primary key
        public string Name { get; set; } = string.Empty;
        public int RoleId { get; set; }
    }

}
