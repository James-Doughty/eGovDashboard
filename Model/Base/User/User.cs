using System;
using System.Collections.Generic;
namespace Model
{
	public partial class User
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Account_Configuration
		[Newtonsoft.Json.JsonProperty("account_Configuration")]
		public string? Account_Configuration {get; set;}
		//Property for database column Role_Id
		[Newtonsoft.Json.JsonProperty("role_Id")]
		public int? Role_Id {get; set;}
		//Property for database column User_Status_Id
		[Newtonsoft.Json.JsonProperty("user_Status_Id")]
		public int? User_Status_Id {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonProperty("time_Stamp")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonProperty("user_Id_Stamp")]
		public int? User_Id_Stamp {get; set;}
	}
}
