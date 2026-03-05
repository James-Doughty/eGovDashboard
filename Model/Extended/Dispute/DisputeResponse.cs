using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class DisputeResponse
    {
        [Newtonsoft.Json.JsonProperty("statusType")]
        public string? StatusType { get; set; }
        [Newtonsoft.Json.JsonProperty("processState")]
        public string? ProcessState { get; set; }
        [Newtonsoft.Json.JsonProperty("completionCode")]
        public string? CompletionCode { get; set; }
        [Newtonsoft.Json.JsonProperty("statusDesc")]
        public string? StatusDesc { get; set; }
    }
}
