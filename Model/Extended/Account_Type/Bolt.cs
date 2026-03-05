namespace Model
{
    public class Bolt
    {
        [Newtonsoft.Json.JsonProperty("processor")]
        public string? Processor { get; set; }

        [Newtonsoft.Json.JsonProperty("chargePrompt")]
        public string? ChargePrompt { get; set; }

        [Newtonsoft.Json.JsonProperty("Auth")]
        public Auth? Auth { get; set; }

        [Newtonsoft.Json.JsonProperty("authorization")]
        public string? Authorization { get; set; }        
    }
}
