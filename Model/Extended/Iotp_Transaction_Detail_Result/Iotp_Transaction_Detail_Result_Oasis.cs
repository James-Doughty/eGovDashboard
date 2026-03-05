using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Iotp_Transaction_Detail_Result_Oasis
    {
        [Newtonsoft.Json.JsonProperty("template_Type")]
        public string? Template_Type { get; set; }
        [Newtonsoft.Json.JsonProperty("file_Name")]
        public string? File_Name { get; set; }
        [Newtonsoft.Json.JsonProperty("date_Processed")]
        public DateTime? Date_Processed { get; set; }
        [Newtonsoft.Json.JsonProperty("cr_Number")]
        public string? CR_Number { get; set; }
        [Newtonsoft.Json.JsonProperty("re_Number")]
        public string? RE_Number { get; set; }
        [Newtonsoft.Json.JsonProperty("status")]
        public string? Status { get; set; }
        [Newtonsoft.Json.JsonProperty("iotptrans_Id")]
        public string? Iotptrans_Id { get; set; }
    }
}
