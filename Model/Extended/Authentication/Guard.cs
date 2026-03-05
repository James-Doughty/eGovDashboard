namespace Model.AuthenticationConfiguration
{
    public class Guard
    {
        [Newtonsoft.Json.JsonProperty("interactionType")]
        public string? InteractionType { get; set; }
        [Newtonsoft.Json.JsonProperty("authRequest")]
        public AuthRequest? AuthRequest { get; set; }
        [Newtonsoft.Json.JsonProperty("loginFailedRoute")]
        public string? LoginFailedRoute { get; set; }
    }
}
