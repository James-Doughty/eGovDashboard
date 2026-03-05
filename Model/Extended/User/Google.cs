namespace Model.UserInstance
{
    public class Google
    {
        [Newtonsoft.Json.JsonProperty("userId")]
        public string? UserId { get; set; }
        [Newtonsoft.Json.JsonProperty("email")]
        public string? Email { get; set; }
        [Newtonsoft.Json.JsonProperty("emailVerified")]
        public bool? EmailVerified { get; set; }
    }
}
