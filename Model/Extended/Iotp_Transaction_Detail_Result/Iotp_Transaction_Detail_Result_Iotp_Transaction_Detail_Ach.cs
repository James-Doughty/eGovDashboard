using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Iotp_Transaction_Detail_Result_Iotp_Transaction_Detail_Ach
    {
        [Newtonsoft.Json.JsonProperty("ach_Class")]
        public string? ACH_Class { get; set; }
        [Newtonsoft.Json.JsonProperty("ach_Header")]
        public string? ACH_Header { get; set; }
        [Newtonsoft.Json.JsonProperty("participant_Id")]
        public string? Participant_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("iotp_Transaction_Id")]
        public int? Iotp_Transaction_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("routing")]
        public string? Routing { get; set; }
        [Newtonsoft.Json.JsonProperty("account")]
        public string? Account { get; set; }
    }
}
