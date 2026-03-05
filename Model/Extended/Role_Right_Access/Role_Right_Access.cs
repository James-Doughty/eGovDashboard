using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public partial class Role_Right_Access
    {
        [Newtonsoft.Json.JsonProperty("role")]
        public Role? Role { get; set; }
        //Property for database column Id
        [Newtonsoft.Json.JsonProperty("id")]
        public int? Id { get; set; }
        //Property for database column Description
        [Newtonsoft.Json.JsonProperty("description")]
        public string? Description { get; set; }
        //Property for database column access
        [Newtonsoft.Json.JsonProperty("access")]
        public bool Access { get; set; }
    }
}
