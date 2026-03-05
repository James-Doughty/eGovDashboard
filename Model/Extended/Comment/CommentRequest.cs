using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class CommentRequest
    {
        [Newtonsoft.Json.JsonProperty("iotptrans_Id")]
        public string? Iotptrans_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("comments")]
        public string? Comments { get; set; }
        [Newtonsoft.Json.JsonProperty("iotp_Transaction_Id")]
        public int? Iotp_Transaction_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("id")]
        public int? Id { get; set; }

    }
}
