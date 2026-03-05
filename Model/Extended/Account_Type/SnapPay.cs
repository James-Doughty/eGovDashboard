namespace Model
{
    public class SnapPay
    {
        [Newtonsoft.Json.JsonProperty("AccountId")]
        public int? Account_Id { get; set; }

        [Newtonsoft.Json.JsonProperty("MerchantId")]
        public string? Merchant_Id { get; set; }

        [Newtonsoft.Json.JsonProperty("CompanyCode")]
        public string? Company_Code { get; set; }

        [Newtonsoft.Json.JsonProperty("UserId")]
        public string? User_Id { get; set; }

        [Newtonsoft.Json.JsonProperty("ApiUser")]
        public string? Api_User { get; set; }

        [Newtonsoft.Json.JsonProperty("apiPassword")]
        public string? Api_Password { get; set; }

        [Newtonsoft.Json.JsonProperty("authCode")]
        public string? AuthCode { get; set; }

        [Newtonsoft.Json.JsonProperty("currencyCode")]
        public string? CurrencyCode { get; set; }

        [Newtonsoft.Json.JsonProperty("transactionType")]
        public string? TransactionType { get; set; }

        [Newtonsoft.Json.JsonProperty("paymentMethod")]
        public string? PaymentMethod { get; set; }

        [Newtonsoft.Json.JsonProperty("cvvrequired")]
        public string? CVVRequired { get; set; }

        [Newtonsoft.Json.JsonProperty("language")]
        public string? Language { get; set; }

        [Newtonsoft.Json.JsonProperty("ecomind")]
        public string? EComind { get; set; }

        [Newtonsoft.Json.JsonProperty("openInIFrame")]
        public string? OpenInIFrame { get; set; }

        [Newtonsoft.Json.JsonProperty("processor")]
        public string? Processor { get; set; }

        [Newtonsoft.Json.JsonProperty("frameOrigin")]
        public string? FrameOrigin { get; set; }

        [Newtonsoft.Json.JsonProperty("origin")]
        public string? Origin { get; set; }

        [Newtonsoft.Json.JsonProperty("Bolt")]
        public Bolt? Bolt { get; set; }

    }
}
