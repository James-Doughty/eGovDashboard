using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.eGov
{
    public class Split
    {
        [Newtonsoft.Json.JsonProperty("Merchant")]
        public string? Merchant { get; set; }
        [Newtonsoft.Json.JsonProperty("Terminal")]
        public string? Terminal { get; set; }
        [Newtonsoft.Json.JsonProperty("Amount")]
        public decimal? Amount { get; set; }
    }
}
