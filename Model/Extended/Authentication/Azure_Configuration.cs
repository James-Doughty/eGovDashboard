using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.AuthenticationConfiguration
{
    public class Azure_Configuration
    {
        [Newtonsoft.Json.JsonProperty("instance")]
        public string? Instance { get; set; }
        [Newtonsoft.Json.JsonProperty("tenantId")]
        public string? TenantId { get; set; }
        [Newtonsoft.Json.JsonProperty("clientId")]
        public string? ClientId { get; set; }
    }
}
