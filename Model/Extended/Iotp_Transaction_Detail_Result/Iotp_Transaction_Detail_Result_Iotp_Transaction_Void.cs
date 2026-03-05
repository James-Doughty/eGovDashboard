using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Iotp_Transaction_Detail_Result_Iotp_Transaction_Void
    {
        [Newtonsoft.Json.JsonProperty("iotptrans_Id")]
        public string? Iotptrans_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("voidableAmount")]
        public double? VoidableAmount { get; set; }
        [Newtonsoft.Json.JsonProperty("voidCancelable")]
        public bool? VoidCancelable { get; set; }
    }
}
