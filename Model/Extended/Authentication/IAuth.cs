namespace Model.AuthenticationConfiguration
{
    public interface IAuth
    {
        [Newtonsoft.Json.JsonProperty("Authority")]
        string Authority { get; set; }
        [Newtonsoft.Json.JsonProperty("ClientId")]
        string ClientId { get; set; }
        [Newtonsoft.Json.JsonProperty("navigateToLoginRequestUrl")]
        bool NavigateToLoginRequestUrl { get; set; }
        [Newtonsoft.Json.JsonProperty("postLogoutRedirectUri")]
        string PostLogoutRedirectUri { get; set; }
        [Newtonsoft.Json.JsonProperty("redirectUri")]
        string RedirectUri { get; set; }
    }
}