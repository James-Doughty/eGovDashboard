namespace Model.AuthenticationConfiguration
{
    public class Cache
    {
        [Newtonsoft.Json.JsonProperty("cacheLocation")]
        public string? CacheLocation { get; set; }
        [Newtonsoft.Json.JsonProperty("storeAuthStateInCookie")]
        public bool? StoreAuthStateInCookie { get; set; }
    }
}
