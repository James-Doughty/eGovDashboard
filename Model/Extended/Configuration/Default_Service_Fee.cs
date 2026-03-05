using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Default_Service_Fee
    {
        [Newtonsoft.Json.JsonProperty("charge")]
        public decimal? Charge { get; set; }
        [Newtonsoft.Json.JsonProperty("invoice_Charge_Type_Id")]
        public string? Invoice_Charge_Type_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("mid")]
        public string? MID { get; set; }
        [Newtonsoft.Json.JsonProperty("tid")]
        public string? TID { get; set; }

    }
}
