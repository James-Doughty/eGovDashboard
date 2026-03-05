using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Device_Display
    {
        [JsonProperty("deviceSession")]
        public Device_Session? Device_Session { get; set; }
        [JsonProperty("hsn")]
        public string? HSN { get; set; }
        [JsonProperty("text")]
        public string? Text { get; set; }
    }
}
