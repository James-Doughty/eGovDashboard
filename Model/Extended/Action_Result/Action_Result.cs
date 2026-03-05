using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Action_Result
    {
        [Newtonsoft.Json.JsonProperty("message")]
        public string? Message { get; set; }
        [Newtonsoft.Json.JsonProperty("valid")]
        public bool Valid { get; set; } = false;
        [Newtonsoft.Json.JsonProperty("exception")]
        public string? Exception { get; set; }
        [Newtonsoft.Json.JsonProperty("object")]
        public dynamic? Object { get; set; }

    }
}
