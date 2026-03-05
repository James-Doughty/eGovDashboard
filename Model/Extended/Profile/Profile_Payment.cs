using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Profile_Payment
    {
        [Newtonsoft.Json.JsonProperty("return_Page")]
        public string? Return_Page { get; set; }
        [Newtonsoft.Json.JsonProperty("page")]
        public string? Page { get; set; }
        [Newtonsoft.Json.JsonProperty("profile_Id")]
        public string? Profile_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("merchants_Terminals")]
        public IList<Profile_Payment_Merchant_Terminal>? Merchants_Terminals { get; set; }
    }
}
