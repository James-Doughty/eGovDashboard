using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Profile_Payment_Merchant_Terminal
    {
        [Newtonsoft.Json.JsonProperty("mid")]
        public string? MID { get; set; }
        [Newtonsoft.Json.JsonProperty("tid")]
        public string? TID { get; set; }
        [Newtonsoft.Json.JsonProperty("amount")]
        public decimal? Amount { get; set; }
    }
}
