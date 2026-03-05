using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Iotp_Transaction_Detail_Result_Iotp_Customer
    {
        [Newtonsoft.Json.JsonProperty("company")]
        public string? Company { get; set; }
        [Newtonsoft.Json.JsonProperty("first_Name")]
        public string? First_Name { get; set; }
        [Newtonsoft.Json.JsonProperty("last_Name")]
        public string? Last_Name { get; set; }
        [Newtonsoft.Json.JsonProperty("address_1")]
        public string? Address_1 { get; set; }
        [Newtonsoft.Json.JsonProperty("address_2")]
        public string? Address_2 { get; set; }
        [Newtonsoft.Json.JsonProperty("address_3")]
        public string? Address_3 { get; set; }
        [Newtonsoft.Json.JsonProperty("city")]
        public string? City { get; set; }
        [Newtonsoft.Json.JsonProperty("state")]
        public string? State { get; set; }
        [Newtonsoft.Json.JsonProperty("zip")]
        public string? Zip { get; set; }
        [Newtonsoft.Json.JsonProperty("email")]
        public string? Email { get; set; }
        [Newtonsoft.Json.JsonProperty("phone")]
        public string? Phone { get; set; }
        [Newtonsoft.Json.JsonProperty("country")]
        public string? Country { get; set; }
    }
}
