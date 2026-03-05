using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Profile_Details_Merchant
    {
        [Newtonsoft.Json.JsonProperty("id")]
        public int? Id { get; set; }

        [Newtonsoft.Json.JsonProperty("merchant_Name")]
        public string? Merchant_Name { get; set; }

        [Newtonsoft.Json.JsonProperty("mid")]
        public string? MID { get; set; }

    }
}
