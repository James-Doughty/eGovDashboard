using System;

namespace Model.UserInstance
{
    public class Forms
    {
        [Newtonsoft.Json.JsonProperty("userName")]
        public string? UserName { get; set; }
        [Newtonsoft.Json.JsonProperty("password")]
        public string? Password { get; set; }
        [Newtonsoft.Json.JsonProperty("passwordExpiration")]
        public DateTime? PasswordExpiration { get; set; }
        [Newtonsoft.Json.JsonProperty("passwordExpired")]
        public bool? PasswordExpired { get; set; }
        [Newtonsoft.Json.JsonProperty("accountVerified")]
        public bool? AccountVerified { get; set; }
        [Newtonsoft.Json.JsonProperty("two_Factor_Authentication")]
        public string? Two_Factor_Authentication { get; set; }
    }
}
