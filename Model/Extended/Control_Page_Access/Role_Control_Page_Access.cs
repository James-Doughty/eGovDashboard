using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Role_Control_Page_Access
    {
        [Newtonsoft.Json.JsonProperty("role")]
        public Model.Role? Role { get; set; }

        [Newtonsoft.Json.JsonProperty("control_page_access")]
        public IList<Control_Page_Access>? Control_Page_Access { get; set; }
    }
}
