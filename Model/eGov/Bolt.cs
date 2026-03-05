using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.eGov
{
    public class Bolt
    {
        [Newtonsoft.Json.JsonProperty("Token")]
        public string? Token { get; set; }
        [Newtonsoft.Json.JsonProperty("Name")]
        public string? Name { get; set; }
        [Newtonsoft.Json.JsonProperty("Number")]
        public string? Number { get; set; }
        [Newtonsoft.Json.JsonProperty("ExpDate")]
        public string? Expiration_Date { get; set; }
        [Newtonsoft.Json.JsonProperty("Merchant")]
        public string? Merchant { get; set; }
        [Newtonsoft.Json.JsonProperty("Product")]
        public string? Product { get; set; }
        [Newtonsoft.Json.JsonProperty("Phone")]
        public string? Phone { get; set; }
        [Newtonsoft.Json.JsonProperty("Terminal")]
        public string? Terminal { get; set; }
    }
}
