using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class RefundRequests
    {
        [Newtonsoft.Json.JsonProperty("refund")]
        public IList<RefundRequest>? Refund { get; set; }
        [Newtonsoft.Json.JsonProperty("iotptrans_Id")]
        public string? Iotptrans_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("preventBankTransmit")]
        public bool? PreventBankTransmit { get; set; }
        [Newtonsoft.Json.JsonProperty("pullOff")]
        public bool? PullOff { get; set; }
        [Newtonsoft.Json.JsonProperty("return")]
        public bool? Return { get; set; }
        [Newtonsoft.Json.JsonProperty("comments")]
        public string? Comments { get; set; }
        [Newtonsoft.Json.JsonProperty("iotp_Transaction_Id")]
        public int? Iotp_Transaction_Id { get; set; }

    }
}
