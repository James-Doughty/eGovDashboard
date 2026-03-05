using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class GridTransaction_Merchant_Terminal_Split
    {
        [Newtonsoft.Json.JsonProperty("mid")]
        public string? MID { get; set; }
        [Newtonsoft.Json.JsonProperty("merchant_Name")]
        public string? Merchant_Name { get; set; }
        [Newtonsoft.Json.JsonProperty("tid")]
        public string? TID { get; set; }
        [Newtonsoft.Json.JsonProperty("terminal_Name")]
        public string? Terminal_Name { get; set; }
        [Newtonsoft.Json.JsonProperty("split_Amount")]
        public decimal? Split_Amount { get; set; }
        [Newtonsoft.Json.JsonProperty("serviceFee")]
        public bool? ServiceFee { get; set; }
        [Newtonsoft.Json.JsonProperty("refundable_Amount")]
        public decimal? Refundable_Amount { get; set; }
        [Newtonsoft.Json.JsonProperty("access")]
        public bool? Access { get; set; }
    }
}
