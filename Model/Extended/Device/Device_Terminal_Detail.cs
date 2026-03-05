using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Device_Terminal_Detail
    {
        [JsonProperty("hsn")]
        public string? HSN { get; set; }
        [JsonProperty("name")]
        public string? Name { get; set; }
        [JsonProperty("connected")]
        public bool? Connected { get; set; }
        [JsonProperty("deviceType")]
        public string? DeviceType { get; set; }
        [JsonProperty("environment")]
        public string? Environment { get; set; }
        [JsonProperty("deviceCapabilities")]
        public Device_Capabilities? DeviceCapabilities { get; set; }
    }

}
