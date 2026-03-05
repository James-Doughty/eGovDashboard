using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Device_Pinged
    {
        [JsonProperty("connected")]
        public string? Connected { get; set; }
    }
}
