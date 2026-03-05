namespace Model
{
    public class CardConnect
    {
        [Newtonsoft.Json.JsonProperty("AccountName")]
        public string? AccountName { get; set; }

        [Newtonsoft.Json.JsonProperty("Password")]
        public string? Password { get; set; }

        [Newtonsoft.Json.JsonProperty("MerchantIdentifier")]
        public string? MerchantIdentifier { get; set; }

        [Newtonsoft.Json.JsonProperty("Processor")]
        public string? Processor { get; set; }

        [Newtonsoft.Json.JsonProperty("Origin")]
        public string? Origin { get; set; }

        [Newtonsoft.Json.JsonProperty("Bolt")]
        public Bolt? Bolt { get; set; }
    }
}
