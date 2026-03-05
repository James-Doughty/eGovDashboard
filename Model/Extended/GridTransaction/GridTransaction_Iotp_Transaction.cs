using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class GridTransaction_Iotp_Transaction
    {
        [Newtonsoft.Json.JsonProperty("id")]
        public int? Id { get; set; }        
        [Newtonsoft.Json.JsonProperty("status_Id")]
        public int? Status_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("status_Description")]
        public string? Status_Description { get; set; }
        [Newtonsoft.Json.JsonProperty("description")]
        public string? Description { get; set; }
        [Newtonsoft.Json.JsonProperty("iotptrans_Id")]
        public string? Iotptrans_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("transaction_Type")]
        public string? Transaction_Type { get; set; }
        [Newtonsoft.Json.JsonProperty("amount")]
        public double? Amount { get; set; }
        [Newtonsoft.Json.JsonProperty("currency")]
        public string? Currency { get; set; }
        [Newtonsoft.Json.JsonProperty("capture_Date")]
        public DateTime? Capture_Date { get; set; }
        [Newtonsoft.Json.JsonProperty("refund_Date")]
        public DateTime? Refund_Date { get; set; }
        [Newtonsoft.Json.JsonProperty("settle_Date")]
        public DateTime? Settle_Date { get; set; }
        [Newtonsoft.Json.JsonProperty("result")]
        public string? Result { get; set; }
        [Newtonsoft.Json.JsonProperty("time_Stamp")]
        public DateTime? Time_Stamp { get; set; }
    }
}
