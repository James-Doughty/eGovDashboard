using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Device_Read_Input
    {
        [JsonProperty("deviceSession")]
        public Device_Session? Device_Session { get; set; }
        [JsonProperty("hsn")]
        public string? HSN { get; set; }
        [JsonProperty("prompt")]
        public string? Prompt { get; set; }
        [JsonProperty("format")]
        public string? Format { get; set; }
        [JsonProperty("beep")]
        public bool? Beep { get; set; }
    }
}

