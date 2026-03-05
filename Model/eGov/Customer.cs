using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.eGov
{
    public class Customer
    {
        [Newtonsoft.Json.JsonProperty("Company")]
        public string? Company { get; set; }
        [Newtonsoft.Json.JsonProperty("Prefix")]
        public string? Prefix { get; set; }
        [Newtonsoft.Json.JsonProperty("First")]
        public string? First { get; set; }
        [Newtonsoft.Json.JsonProperty("Middle")]
        public string? Middle { get; set; }
        [Newtonsoft.Json.JsonProperty("Last")]
        public string? Last { get; set; }
        [Newtonsoft.Json.JsonProperty("Suffix")]
        public string? Suffix { get; set; }
        [Newtonsoft.Json.JsonProperty("Line1")]
        public string? Address_Line1 { get; set; }
        [Newtonsoft.Json.JsonProperty("Line2")]
        public string? Address_Line2 { get; set; }
        [Newtonsoft.Json.JsonProperty("Line3")]
        public string? Address_Line3 { get; set; }
        [Newtonsoft.Json.JsonProperty("City")]
        public string? City { get; set; }
        [Newtonsoft.Json.JsonProperty("State_Providence")]
        public string? State_Providence { get; set; }
        [Newtonsoft.Json.JsonProperty("Postal")]
        public string? Postal { get; set; }
        [Newtonsoft.Json.JsonProperty("Zip")]
        public string? Zip { get; set; }
        [Newtonsoft.Json.JsonProperty("Country")]
        public string? Country { get; set; }
        [Newtonsoft.Json.JsonProperty("Email")]
        public string? Email { get; set; }
        [Newtonsoft.Json.JsonProperty("Phone")]
        public string? Phone { get; set; }
    }
}
