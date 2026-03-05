using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Inactivity_Timeout
    {
        [Newtonsoft.Json.JsonProperty("timeout")]
        public int? Timeout { get; set; }
    }
}
