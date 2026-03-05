using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Profile_Details
	{
		//Property for database column CustomerJSON
		[Newtonsoft.Json.JsonIgnore()]
		public string? Customerjson {get; set;}
		//Property for database column CardJSON
		[Newtonsoft.Json.JsonIgnore()]
		public string? Cardjson {get; set;}
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column ProfileId
		[Newtonsoft.Json.JsonProperty("profileId")]
		public string? Profileid {get; set;}
		//Property for database column Account_Id
		[Newtonsoft.Json.JsonProperty("account_Id")]
		public int? Account_Id {get; set;}
		//Property for database column Default_Account
		[Newtonsoft.Json.JsonProperty("default_Account")]
		public bool? Default_Account {get; set;}
		//Property for database column Brand_Id
		[Newtonsoft.Json.JsonProperty("brand_Id")]
		public int? Brand_Id {get; set;}
		//Property for database column Merchant_AccessJson
		[Newtonsoft.Json.JsonIgnore()]
		public string? Merchant_Accessjson {get; set;}
	}
}
