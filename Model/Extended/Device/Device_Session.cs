using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Web;

namespace Model
{
    public class Device_Session
    {
        [JsonProperty("sessionKey")]
        public string? SessionKey { get; set; }
        [JsonProperty("expires")]
        public DateTime? Expires { get; set; }
    }
}
