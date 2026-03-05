using Newtonsoft.Json;

namespace Model.AuthenticationConfiguration
{
    public class Auth
    {
        [JsonProperty("clientId")]
        public string? ClientId { get; set; }
        [JsonProperty("authority")]
        public string? Authority { get; set; }
        [JsonProperty("redirectUri")]
        public string? RedirectUri { get; set; }
        [JsonProperty("postLogoutRedirectUri")]
        public string? PostLogoutRedirectUri { get; set; }
        [JsonProperty("navigateToLoginRequestUrl")]
        public bool NavigateToLoginRequestUrl { get; set; }
    }
}
