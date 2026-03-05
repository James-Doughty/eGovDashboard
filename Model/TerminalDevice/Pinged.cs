using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Pinged
    {
        [JsonProperty("connected")]
        public string? Connected { get; set; }
    }
}
