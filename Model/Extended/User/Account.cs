namespace Model.UserInstance
{
    public class Account
    {
        [Newtonsoft.Json.JsonProperty("failedAttempts")]
        public int? FailedAttempts { get; set; }
        [Newtonsoft.Json.JsonProperty("forms")]
        public Forms? Forms { get; set; } = new Forms();
        [Newtonsoft.Json.JsonProperty("microsoft")]
        public Microsoft? Microsoft { get; set; } = new Microsoft();
        [Newtonsoft.Json.JsonProperty("google")]
        public Google? Google { get; set; } = new Google();
    }
}
