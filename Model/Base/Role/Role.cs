using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Role
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Role
		[Newtonsoft.Json.JsonProperty("role")]
		public string? role {get; set;}
		//Property for database column External_Account
		[Newtonsoft.Json.JsonProperty("external_Account")]
		public bool? External_Account {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonIgnore()]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonIgnore()]
		public int? User_Id_Stamp {get; set;}
	}
}
