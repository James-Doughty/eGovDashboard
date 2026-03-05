using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.eGov
{
    public class Profile
    {
        [Newtonsoft.Json.JsonProperty("Id")]
        public string? Id { get; set; }
        [Newtonsoft.Json.JsonProperty("Account")]
        public string? Account { get; set; }
        [Newtonsoft.Json.JsonProperty("DefaultAccount")]
        public string? DefaultAccount { get; set; }        
    }
}
