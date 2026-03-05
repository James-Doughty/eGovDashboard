using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Forms_Login
    {
        [Newtonsoft.Json.JsonProperty("userName")]
        public string? UserName { get; set; }
        [Newtonsoft.Json.JsonProperty("password")]
        public string? Password { get; set; }
    }
}
