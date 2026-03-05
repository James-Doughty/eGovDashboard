using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.eGov
{
    public class ACHP
    {
        [Newtonsoft.Json.JsonProperty("Header")]
        public string? Header { get; set; }
        [Newtonsoft.Json.JsonProperty("Name")]
        public string? Name { get; set; }
        [Newtonsoft.Json.JsonProperty("Participant_ID")]
        public string? Participant_ID { get; set; }
    }
}
