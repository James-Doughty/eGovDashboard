using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Preference
    {
        [Newtonsoft.Json.JsonProperty("control")]
        public string? Control { get; set; }
        [Newtonsoft.Json.JsonProperty("columns")]
        public List<Preference_Column>? Columns { get; set; }
    }
}
