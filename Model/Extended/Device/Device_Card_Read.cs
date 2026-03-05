using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Device_Card_Read
    {
        [JsonProperty("token")]
        public string? Token { get; set; }
        [JsonProperty("expiry")]
        public string? Expiry { get; set; }
        [JsonProperty("signature")]
        public string? Signature { get; set; }
        [JsonProperty("name")]
        public string? Name { get; set; }
        [JsonProperty("singleusetoken")]
        public string? SingleUseToken { get; set; }
        [JsonProperty("fee_authcode")]
        public string? Fee_AuthCode { get; set; }
        [JsonProperty("fee_amount")]
        public double? Fee_Amount { get; set; }
        [JsonProperty("fee_format")]
        public string? Fee_Format { get; set; }
        [JsonProperty("fee_merchid")]
        public string? Fee_MerchantId { get; set; }
        [JsonProperty("fee_type")]
        public string? Fee_Type { get; set; }
        [JsonProperty("fee_value")]
        public string? Fee_Value { get; set; }
        [JsonProperty("fee_retref")]
        public string? Fee_Retref { get; set; }
    }
}
