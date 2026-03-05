using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Two_Factor_Authentication
    {
        [JsonProperty("accountSID")]
        public string? AccountSID { get; set; }

        [JsonProperty("authToken")]
        public string? AuthToken { get; set; }

        [JsonProperty("serviceSID")]
        public string? ServiceSID { get; set; }
        [JsonProperty("friendlyName")]
        public string? FriendlyName { get; set; }
        [JsonProperty("codeLength")]
        public int? CodeLength { get; set; }
    }
}
