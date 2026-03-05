using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class RefundRequest
    {
        [Newtonsoft.Json.JsonProperty("mid")]
        public string? MID { get; set; }
        [Newtonsoft.Json.JsonProperty("tid")]
        public string? TID { get; set; }
        [Newtonsoft.Json.JsonProperty("refundAmount")]
        public decimal? RefundAmount { get; set; }
        [Newtonsoft.Json.JsonProperty("originalAmount")]
        public decimal? OriginalAmount { get; set; }
    }
}


