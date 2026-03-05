using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public partial class Account_Type_Processor
    {
        [Newtonsoft.Json.JsonProperty("Account_Type")]
        public int? Account_Type { get; set; }

        [Newtonsoft.Json.JsonProperty("Action")]
        public string? Action { get; set; }

        [Newtonsoft.Json.JsonProperty("Active")]
        public bool? Active { get; set; }

        [Newtonsoft.Json.JsonProperty("SnapPay")]
        public SnapPay? Snap_Pay { get; set; }

        [Newtonsoft.Json.JsonProperty("CardConnect")]
        public CardConnect? Card_Connect { get; set; }
    }
}
