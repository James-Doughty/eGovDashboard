using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class UserMerchant
    {
        [Newtonsoft.Json.JsonProperty("id")]
        public int? Id { get; set; }
        [Newtonsoft.Json.JsonProperty("mid")]
        public string? MID { get; set; }
        [Newtonsoft.Json.JsonProperty("terminals")]
        public List<UserTerminal>? Terminals { get; set; }
        [Newtonsoft.Json.JsonProperty("merchant_Name")]
        public string? Merchant_Name { get; set; }
        [Newtonsoft.Json.JsonProperty("short_Name")]
        public string? Short_Name { get; set; }
        [Newtonsoft.Json.JsonProperty("merchant_Level_Access")]
        public bool? Merchant_Level_Access { get; set; }
    }
}

