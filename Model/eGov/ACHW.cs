using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.eGov
{
    public class ACHW
    {
        [Newtonsoft.Json.JsonProperty("Header")]
        public string? Header { get; set; }
        [Newtonsoft.Json.JsonProperty("Name")]
        public string? Name { get; set; }
        [Newtonsoft.Json.JsonProperty("Routing")]
        public string? Routing { get; set; }
        [Newtonsoft.Json.JsonProperty("Account")]
        public string? Account { get; set; }
    }
}
