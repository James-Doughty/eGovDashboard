namespace Model.UserInstance
{
    public class Microsoft
    {
        [Newtonsoft.Json.JsonProperty("tid")]
        public string? TID { get; set; }
        [Newtonsoft.Json.JsonProperty("oid")]
        public string? OID { get; set; }
        [Newtonsoft.Json.JsonProperty("email")]
        public string? Email { get; set; }
        [Newtonsoft.Json.JsonProperty("emailVerified")]
        public bool? EmailVerified { get; set; }

    }
}
