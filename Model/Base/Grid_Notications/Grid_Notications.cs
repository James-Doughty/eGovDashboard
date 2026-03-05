using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Grid_Notications
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Notification_Type_Id
		[Newtonsoft.Json.JsonProperty("notification_Type_Id")]
		public int? Notification_Type_Id {get; set;}
		//Property for database column Configuration
		[Newtonsoft.Json.JsonProperty("configuration")]
		public string? Configuration {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonProperty("time_Stamp")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonProperty("user_Id_Stamp")]
		public int? User_Id_Stamp {get; set;}
	}
}
