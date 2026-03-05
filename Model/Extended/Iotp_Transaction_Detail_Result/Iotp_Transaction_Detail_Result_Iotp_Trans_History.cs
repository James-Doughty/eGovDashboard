using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Iotp_Transaction_Detail_Result_Iotp_Trans_History
    {
        [Newtonsoft.Json.JsonProperty("status_Description")]
        public string? Status_Description { get; set; }
        [Newtonsoft.Json.JsonProperty("type_Description")]
        public string? Type_Description { get; set; }
        [Newtonsoft.Json.JsonProperty("iotptrans_Id")]
        public string? Iotptrans_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("amount")]
        public double? Amount { get; set; }
        [Newtonsoft.Json.JsonProperty("capture_Date")]
        public DateTime? Capture_Date { get; set; }
        [Newtonsoft.Json.JsonProperty("settle_Date")]
        public DateTime? Settle_Date { get; set; }
        [Newtonsoft.Json.JsonProperty("refund_Date")]
        public DateTime? Refund_Date { get; set; }
        [Newtonsoft.Json.JsonProperty("update_UserID")]
        public string? Update_UserID { get; set; }
    }
}
