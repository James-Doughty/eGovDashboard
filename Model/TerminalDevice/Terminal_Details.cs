using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Terminal_Details
    {
        [JsonProperty("terminalDetails")]
        public List<Terminal_Detail>? terminalDetails { get; set; }
    }
}
