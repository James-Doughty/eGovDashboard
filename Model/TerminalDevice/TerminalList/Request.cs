using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Model.TerminalList
{
    [JsonObject(ItemNullValueHandling = NullValueHandling.Ignore)]
    public class Request
    {
        [JsonIgnore]
        public string method= "/listTerminals";
        [JsonProperty("merchantId")]
        public string? MerchantId { get; set; }
    }
}
