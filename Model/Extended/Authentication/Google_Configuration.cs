using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.AuthenticationConfiguration
{
    public class Google_Configuration
    {
        [Newtonsoft.Json.JsonProperty("recaptcha")]
        public string? Recaptcha { get; set; }
        [Newtonsoft.Json.JsonProperty("url")]
        public string? URL { get; set; }
        [Newtonsoft.Json.JsonProperty("score")]
        public decimal? Score { get; set; }
    }
}
