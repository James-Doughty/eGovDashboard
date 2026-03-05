using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Device_Input_Read
    {
        [JsonProperty("input")]
        public string? Input { get; set; }
    }
}
