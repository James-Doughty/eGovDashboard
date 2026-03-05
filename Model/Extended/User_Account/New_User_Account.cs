using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class New_User_Account
    {
        [Newtonsoft.Json.JsonProperty("id")]
        public int? Id { get; set; }

        [Newtonsoft.Json.JsonProperty("firstName")]
        public string? FirstName { get; set; }

        [Newtonsoft.Json.JsonProperty("lastName")]
        public string? LastName { get; set; }
        [Newtonsoft.Json.JsonProperty("password")]
        public string? Password { get; set; }
        [Newtonsoft.Json.JsonProperty("OID")]
        public string? OID { get; set; }
        [Newtonsoft.Json.JsonProperty("TID")]
        public string? TID { get; set; }
        [Newtonsoft.Json.JsonProperty("email")]
        public string? Email { get; set; }
        [Newtonsoft.Json.JsonProperty("userId")]
        public string? UserId { get; set; }

    }
}
