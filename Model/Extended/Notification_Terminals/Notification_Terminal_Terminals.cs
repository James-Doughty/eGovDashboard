using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Notification_Terminal_Terminals
    {
        [Newtonsoft.Json.JsonProperty("id")]
        public int? Id { get; set; }
        [Newtonsoft.Json.JsonProperty("merchant_Id")]
        public int? Merchant_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("terminal_Name")]
        public string? Terminal_Name { get; set; }
    }
}
