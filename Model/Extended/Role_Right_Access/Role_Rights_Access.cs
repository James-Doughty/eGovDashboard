using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public partial class Role_Rights_Access
    {
        [Newtonsoft.Json.JsonProperty("role")]
        public Role? Role { get; set; }

        [Newtonsoft.Json.JsonProperty("role_rights_access")]
        public IList<Role_Right_Access>? Role_Right_Access { get; set; }
    }
}
