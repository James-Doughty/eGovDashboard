using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Confirmation_Read
    {
        [JsonProperty("confirmed")]
        public bool Confirmed { get; set; }
    }
}
