using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Profile_Request
    {
        [Newtonsoft.Json.JsonProperty("iotp_Trans_Id")]
        public string? Iotp_Trans_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("profile_Id")]
        public string? Profile_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("default_Account")]
        public bool? Default_Account { get; set; } = false;
        [Newtonsoft.Json.JsonProperty("Account_Id")]
        public int? Account_Id { get; set; }
        [Newtonsoft.Json.JsonProperty("Customer")]
        public Iotp_Customer? Customer { get; set; }
        [Newtonsoft.Json.JsonProperty("Card")]
        public Iotp_Transaction_Detail_Card? Card { get; set; }
        [Newtonsoft.Json.JsonProperty("profile_Merchant_Terminal")]
        public IList<Model.Profile_Merchant>? Profile_Merchant_Terminal { get; set; }        
        [Newtonsoft.Json.JsonProperty("Returns")]
        public Profile_Returns? Returns { get; set; }
    }
}
