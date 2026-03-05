using System;
using System.Collections.Generic;
namespace Model
{
	public partial class User_Password
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column User_ID
		[Newtonsoft.Json.JsonProperty("user_ID")]
		public int? User_Id {get; set;}
		//Property for database column Password
		[Newtonsoft.Json.JsonProperty("password")]
		public string? Password {get; set;}
		//Property for database column DateAdded
		[Newtonsoft.Json.JsonProperty("dateAdded")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Dateadded {get; set;}
	}
}
