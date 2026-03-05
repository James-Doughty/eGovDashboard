using System.Collections.Generic;

namespace Model.AuthenticationConfiguration
{
    public class AuthRequest
    {
        [Newtonsoft.Json.JsonProperty("scopes")]
        public List<string>? Scopes { get; set; }
    }
}
