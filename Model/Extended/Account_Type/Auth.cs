namespace Model
{
    public class Auth
    {
        [Newtonsoft.Json.JsonProperty("includeSignature")]
        public string? includeSignature { get; set; }

        [Newtonsoft.Json.JsonProperty("signatureFormat")]
        public string? signatureFormat { get; set; }

        [Newtonsoft.Json.JsonProperty("gzipSignature")]
        public string? gzipSignature { get; set; }

        [Newtonsoft.Json.JsonProperty("signatureDimensions")]
        public string? signatureDimensions { get; set; }

        [Newtonsoft.Json.JsonProperty("signatureImageType")]
        public string? signatureImageType { get; set; }

        [Newtonsoft.Json.JsonProperty("includeAmountDisplay")]
        public bool? includeAmountDisplay { get; set; }

        [Newtonsoft.Json.JsonProperty("confirmAmount")]
        public bool? confirmAmount { get; set; }

        [Newtonsoft.Json.JsonProperty("beep")]
        public bool? beep { get; set; }

        [Newtonsoft.Json.JsonProperty("aid")]
        public bool? aid { get; set; }

        [Newtonsoft.Json.JsonProperty("includeAVS")]
        public string? includeAVS { get; set; }

        [Newtonsoft.Json.JsonProperty("capture")]
        public string? capture { get; set; }

        [Newtonsoft.Json.JsonProperty("clearDisplayDelay")]
        public string? clearDisplayDelay { get; set; }
    }
}
