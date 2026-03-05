using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    internal class Device_Terminal_Details
    {
        [JsonProperty("terminalDetails")]
        public List<Device_Terminal_Detail>? terminalDetails { get; set; }
    }
}
