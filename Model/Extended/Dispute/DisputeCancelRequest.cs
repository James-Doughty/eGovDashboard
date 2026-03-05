using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class DisputeCancelRequest
    {
        [Newtonsoft.Json.JsonProperty("iotp_Transaction_Id")]
        public int? Iotp_Transaction_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("mid")]
        public string? MID { get; set; }
        [Newtonsoft.Json.JsonProperty("tid")]
        public string? TID { get; set; }
        [Newtonsoft.Json.JsonProperty("iotptrans_Id")]
        public string? Iotptrans_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("comments")]
        public string? Comments { get; set; }
    }
}


