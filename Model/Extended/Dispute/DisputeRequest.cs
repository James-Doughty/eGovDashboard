using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class DisputeRequest
    {
        [Newtonsoft.Json.JsonProperty("mid")]
        public string? MID { get; set; }
        [Newtonsoft.Json.JsonProperty("tid")]
        public string? TID { get; set; }
        [Newtonsoft.Json.JsonProperty("disputeAmount")]
        public decimal? DisputeAmount { get; set; }
        [Newtonsoft.Json.JsonProperty("originalAmount")]
        public decimal? OriginalAmount { get; set; }
    }
}


