namespace Model.AuthenticationConfiguration
{
    public class Msal
    {
        [Newtonsoft.Json.JsonProperty("auth")]
        public Auth? Auth { get; set; }
        [Newtonsoft.Json.JsonProperty("cache")]
        public Cache? Cache { get; set; }
    }
}
