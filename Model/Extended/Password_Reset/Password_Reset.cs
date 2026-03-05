using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Password_Reset
    {
        [Newtonsoft.Json.JsonProperty("id")]
        public int? Id { get; set; }
        [Newtonsoft.Json.JsonProperty("message")]
        public string? Message { get; set; }
    }
}
