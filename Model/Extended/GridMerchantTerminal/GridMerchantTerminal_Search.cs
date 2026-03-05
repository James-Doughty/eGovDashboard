using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class GridMerchantTerminal_Search
    {
        [Newtonsoft.Json.JsonProperty("page")]
        public int? Page { get; set; }

        [Newtonsoft.Json.JsonProperty("page_Size")]
        public int? Page_Size { get; set; }

        [Newtonsoft.Json.JsonProperty("sort")]
        public string? Sort { get; set; }

        [Newtonsoft.Json.JsonProperty("sort_Order")]
        public string? Sort_Order { get; set; }

        [Newtonsoft.Json.JsonProperty("mid")]
        public string? Mid { get; set; }

        [Newtonsoft.Json.JsonProperty("merchant_Name")]
        public string? Merchant_Name { get; set; }

        [Newtonsoft.Json.JsonProperty("short_Name")]
        public string? Short_Name { get; set; }

        [Newtonsoft.Json.JsonProperty("state_Orginization")]
        public string? State_Orginization { get; set; }

        [Newtonsoft.Json.JsonProperty("id")]
        public int? Id { get; set; }
    }
}