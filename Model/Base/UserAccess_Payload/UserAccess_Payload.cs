using System;
using System.Collections.Generic;
namespace Model
{
	public partial class UserAccess_Payload
	{
		//Property for database column UserMerchantTerminalsJson
		[Newtonsoft.Json.JsonIgnore()]
		public string? Usermerchantterminalsjson {get; set;}
		//Property for database column PageAccessJson
		[Newtonsoft.Json.JsonIgnore()]
		public string? Pageaccessjson {get; set;}
		//Property for database column SecurityJson
		[Newtonsoft.Json.JsonIgnore()]
		public string? Securityjson {get; set;}
		//Property for database column Password_Expired
		[Newtonsoft.Json.JsonProperty("password_Expired")]
		public bool? Password_Expired {get; set;}
	}
}
