using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class UserToken
    {
        [Newtonsoft.Json.JsonProperty("message")]
        public string? Message { get; set; }
        [Newtonsoft.Json.JsonProperty("valid")]
        public bool Valid { get; set; }  =false;
        [Newtonsoft.Json.JsonProperty("expiration")]
        public DateTime? Expiration { get; set; } = DateTime.Now;
    }
}
