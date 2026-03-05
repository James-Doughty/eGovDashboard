using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Iotp_Transaction_Detail_Result_Iotp_Transaction
    {
        [Newtonsoft.Json.JsonProperty("id")]
        public int? Id { get; set; }
        [Newtonsoft.Json.JsonProperty("status_Description")]
        public string? Status_Description { get; set; }
        [Newtonsoft.Json.JsonProperty("description")]
        public string? Description { get; set; }
        [Newtonsoft.Json.JsonProperty("iotptrans_Id")]
        public string? Iotptrans_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("transaction_Type")]
        public string? Transaction_Type { get; set; }
        [Newtonsoft.Json.JsonProperty("amount")]
        public decimal? Amount { get; set; }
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
        [Newtonsoft.Json.JsonProperty("user_Id_Stamp")]
        public int? User_Id_Stamp { get; set; }
        [Newtonsoft.Json.JsonProperty("void")]
        public IList<Iotp_Transaction_Detail_Result_Iotp_Transaction_Void>? Void { 
            get {
                if (Extension.hasValue(VoidJson) && VoidJson != null)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<List<Iotp_Transaction_Detail_Result_Iotp_Transaction_Void>>(VoidJson);
                }
                else
                {
                    return null;
                }
            }
        }
        [Newtonsoft.Json.JsonProperty("voidJson")]
        public string? VoidJson { get; set; }
        [Newtonsoft.Json.JsonProperty("ePayURL")]
        public string? ePayURL { get; set; }
        [Newtonsoft.Json.JsonProperty("receiptURL")]
        public string? ReceiptURL { get; set; }

        public bool ShouldSerializeVoidJson()
        {
            return false;
        }
    }
}
