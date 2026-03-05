using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Iotp_Transaction_Detail_Result_Comment
    {
        [Newtonsoft.Json.JsonProperty("id")]
        public int? Id { get; set; }
        [Newtonsoft.Json.JsonProperty("comments")]
        public string? Comments { get; set; }
        [Newtonsoft.Json.JsonProperty("time_Stamp")]
        public DateTime? Time_Stamp { get; set; }

        [Newtonsoft.Json.JsonProperty("user_Stamp")]
        public string? User_Stamp { get; set; }
    }
}
