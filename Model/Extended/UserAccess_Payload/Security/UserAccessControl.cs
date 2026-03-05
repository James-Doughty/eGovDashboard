using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class UserAccessControl
    {
        [Newtonsoft.Json.JsonProperty("control")]
        public string? Control { get; set; }
        [Newtonsoft.Json.JsonProperty("id")]
        public int? Id { get; set; }
        [Newtonsoft.Json.JsonProperty("access")]
        public bool? Access { get; set; }
    }
}
