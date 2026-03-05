using System;
using System.Collections.Generic;
namespace Model
{
	public partial class User_Connection
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column User_Id
		[Newtonsoft.Json.JsonProperty("user_Id")]
		public int? User_Id {get; set;}
		//Property for database column Connection_Id
		[Newtonsoft.Json.JsonProperty("connection_Id")]
		public string? Connection_Id {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonProperty("time_Stamp")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonProperty("user_Id_Stamp")]
		public int? User_Id_Stamp {get; set;}
	}
}
