using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.AuthenticationConfiguration
{
    public class Authentication 
    {
        [Newtonsoft.Json.JsonProperty("forms_Configuration")]
        public Forms_Configuration Forms_Configuration { get; set; } = new Forms_Configuration();
        [Newtonsoft.Json.JsonProperty("azure_Configuration")]
        public Azure_Configuration Azure_Configuration { get; set; } = new Azure_Configuration();
        [Newtonsoft.Json.JsonProperty("google_Configuration")]
        public Google_Configuration Google_Configuration { get; set; } = new Google_Configuration();
    }
}
