using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Preference_Column
    {
        [Newtonsoft.Json.JsonProperty("field")]
        public string? Field { get; set; }
        [Newtonsoft.Json.JsonProperty("friendly_description")]
        public string? Friendly_Description { get; set; }        
        [Newtonsoft.Json.JsonProperty("display")]
        public bool? Display { get; set; }
        [Newtonsoft.Json.JsonProperty("order")]
        public int? Order { get; set; }
    }
}
