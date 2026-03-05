using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Clear_Display
    {
        [JsonProperty("deviceSession")]
        public Session? Device_Session { get; set; }
        [JsonProperty("hsn")]
        public string? HSN { get; set; }
    }
}
