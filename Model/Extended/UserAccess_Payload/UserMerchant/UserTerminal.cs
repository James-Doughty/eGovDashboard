using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class UserTerminal
    {
        [Newtonsoft.Json.JsonProperty("id")]
        public int? Id { get; set; }
        [Newtonsoft.Json.JsonProperty("tid")]
        public string? TID { get; set; }
        [Newtonsoft.Json.JsonProperty("terminal_Name")]
        public string? Terminal_Name { get; set; }
        [Newtonsoft.Json.JsonProperty("terminal_Level_Access")]
        public bool? Terminal_Level_Access { get; set; }
    }
}
