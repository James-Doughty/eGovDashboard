using Model.UserInstance;
using System.Collections.Generic;

namespace Model
{
    public class User_Account
    {
        [Newtonsoft.Json.JsonProperty("id")]
        public int? Id { get; set; }

        [Newtonsoft.Json.JsonProperty("firstName")]
        public string? FirstName { get; set; }

        [Newtonsoft.Json.JsonProperty("lastName")]
        public string? LastName { get; set; }

        [Newtonsoft.Json.JsonProperty("phone")]
        public string? Phone { get; set; }

        [Newtonsoft.Json.JsonProperty("email")]
        public string? Email { get; set; }

        [Newtonsoft.Json.JsonProperty("contactTypeId")]
        public int? ContactTypeId { get; set; }

        [Newtonsoft.Json.JsonProperty("roleId")]
        public int? RoleId { get; set; }

        [Newtonsoft.Json.JsonProperty("merchant_Terminal_Access")]
        public IList<Model.UserMerchant>? Merchant_Terminal_Access { get; set; }

        [Newtonsoft.Json.JsonProperty("user_Status_Id")]
        public int? User_Status_Id { get; set; }

        [Newtonsoft.Json.JsonProperty("forms")]
        public Forms? Forms { get; set; } = new Forms();
        [Newtonsoft.Json.JsonProperty("microsoft")]
        public Model.UserInstance.Microsoft? Microsoft { get; set; } = new Model.UserInstance.Microsoft();
        [Newtonsoft.Json.JsonProperty("google")]
        public Google? Google { get; set; } = new Google();
    }
}