using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Iotp_Transaction_Detail_Result_Iotp_Transaction_Detail_Card
    {
        [Newtonsoft.Json.JsonProperty("number")]
        public string? Number { get; set; }
        [Newtonsoft.Json.JsonProperty("expiration")]
        public DateTime? Expiration { get; set; }
        [Newtonsoft.Json.JsonProperty("card_Holder_Name")]
        public string? Card_Holder_Name { get; set; }
        [Newtonsoft.Json.JsonProperty("processor_Reference")]
        public string? Processor_Reference { get; set; }
        [Newtonsoft.Json.JsonProperty("authorization_Code")]
        public string? Authorization_Code { get; set; }
        [Newtonsoft.Json.JsonProperty("account_Type")]
        public string? Account_Type { get; set; }
        [Newtonsoft.Json.JsonProperty("iotp_Brand_Id")]
        public int? Iotp_Brand_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("profileId")]
        public string? ProfileId { get; set; }

    }
}
