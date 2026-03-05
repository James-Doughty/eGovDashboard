using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public partial class Control_Page_Access_Control
    {
        //Property for database column Id
        [Newtonsoft.Json.JsonProperty("id")]
        public int? Id { get; set; }
        //Property for database column Friendly_Description
        [Newtonsoft.Json.JsonProperty("friendly_Description")]
        public string? friendly_Description { get; set; }
        //Property for database column Friendly_Description
        [Newtonsoft.Json.JsonProperty("control")]
        public string? Control { get; set; }
        //Property for database column Page_Access
        [Newtonsoft.Json.JsonProperty("access")]
        public bool? Access { get; set; }
    }
}
