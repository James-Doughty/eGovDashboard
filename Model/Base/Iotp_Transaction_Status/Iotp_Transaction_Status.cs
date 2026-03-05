using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Iotp_Transaction_Status
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Transaction_State
		[Newtonsoft.Json.JsonProperty("transaction_State")]
		public string? Transaction_State {get; set;}
		//Property for database column Status_Description
		[Newtonsoft.Json.JsonProperty("status_Description")]
		public string? Status_Description {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonProperty("time_Stamp")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonProperty("user_Id_Stamp")]
		public int? User_Id_Stamp {get; set;}
	}
}
