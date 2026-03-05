using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Iotp_Transaction_Detail_Result_IOTP_Trans_Refund
    {
        [Newtonsoft.Json.JsonProperty("id")]
        public int? Id { get; set; }
        [Newtonsoft.Json.JsonProperty("iotp_Transaction_Status_Id")]
        public int? Iotp_Transaction_Status_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("iotptrans_Id")]
        public string? Iotptrans_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("iotp_Transaction_Type_Id")]
        public int? Iotp_Transaction_Type_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("split_Amount")]
        public double? Split_Amount { get; set; }
        [Newtonsoft.Json.JsonProperty("capture_Date")]
        public DateTime? Capture_Date { get; set; }
        [Newtonsoft.Json.JsonProperty("refund_Date")]
        public DateTime? Refund_Date { get; set; }
        [Newtonsoft.Json.JsonProperty("mid")]
        public string? MID { get; set; }
        [Newtonsoft.Json.JsonProperty("tid")]
        public string? TID { get; set; }
    }
}
