using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.eGov
{
    public class Transaction
    {
        [Newtonsoft.Json.JsonProperty("IOTPTransId")]
        public string? IOTP_Transaction_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("IOTPTransType")]
        public string? IOTP_Transaction_Type { get; set; }
        [Newtonsoft.Json.JsonProperty("Brand")]
        public string? Brand { get; set; }
        [Newtonsoft.Json.JsonProperty("Amount")]
        public decimal? Amount { get; set; }
        [Newtonsoft.Json.JsonProperty("Card")]
        public Card? Card { get; set; }
        [Newtonsoft.Json.JsonProperty("ACHW")]
        public ACHW? ACHW { get; set; }
        [Newtonsoft.Json.JsonProperty("ACHP")]
        public ACHW? ACHP { get; set; }
        [Newtonsoft.Json.JsonProperty("Customer")]
        public Customer? Customer { get; set; }
        [Newtonsoft.Json.JsonProperty("Splits")]
        public List<Split>? Splits { get; set; }
    }
}
