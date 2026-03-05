using System.Collections.Generic;

namespace Model.AuthenticationConfiguration
{
    public class Interceptor
    {
        [Newtonsoft.Json.JsonProperty("interactionType")]
        public string? InteractionType { get; set; }
        [Newtonsoft.Json.JsonProperty("protectedResourceMap")]
        public List<List<object>>? ProtectedResourceMap { get; set; }
    }
}
