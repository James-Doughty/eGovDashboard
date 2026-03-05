using System;
using System.Collections.Generic;
namespace Model
{
	public partial class User_Login
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column User_Name
		[Newtonsoft.Json.JsonProperty("user_Name")]
		public string? User_Name {get; set;}
		//Property for database column Password
		[Newtonsoft.Json.JsonProperty("password")]
		public string? Password {get; set;}
		//Property for database column LoginDate
		[Newtonsoft.Json.JsonProperty("loginDate")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Logindate {get; set;}
		//Property for database column IP
		[Newtonsoft.Json.JsonProperty("ip")]
		public string? Ip {get; set;}
		//Property for database column Correct
		[Newtonsoft.Json.JsonProperty("correct")]
		public bool? Correct {get; set;}
		//Property for database column User_Id
		[Newtonsoft.Json.JsonProperty("user_Id")]
		public int? User_Id {get; set;}
	}
}
