using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Profile_Payment_Request
    {
        [Newtonsoft.Json.JsonProperty("phone")]
        public string? Phone { get; set; }
        [Newtonsoft.Json.JsonProperty("service_Fee")]
        public bool? Service_Fee { get; set; }
        [Newtonsoft.Json.JsonProperty("merchant_Descriptor")]
        public string? Merchant_Descriptor { get; set; }
        [Newtonsoft.Json.JsonProperty("product_Descriptor")]
        public string? Product_Descriptor { get; set; }
        [Newtonsoft.Json.JsonProperty("account_Id")]
        public int? Account_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("iotp_Trans_Id")]
        public string? Iotp_Trans_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("profile_Id")]
        public string? Profile_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("merchant_Terminals")]
        public IList<Model.Profile_Payment_Merchant_Terminal>? Merchant_Terminals { get; set; }        
        [Newtonsoft.Json.JsonIgnore]
        public Iotp_Customer? Customer { get; set; }
        [Newtonsoft.Json.JsonIgnore]
        public Iotp_Transaction_Detail_Card? Card { get; set; }

    }
}
