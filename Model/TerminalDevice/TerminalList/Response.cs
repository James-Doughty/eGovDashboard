using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model.TerminalList
{
    public class Response
    {
        [JsonProperty("terminals")]
        public List<string>? Terminal { get; set; }
    }
}
