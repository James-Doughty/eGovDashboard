using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Notification_Terminal
	{
		//Property for database column Notification_Id
		[Newtonsoft.Json.JsonProperty("notification_Id")]
		public int? Notification_Id {get; set;}
		//Property for database column Terminal_Id
		[Newtonsoft.Json.JsonProperty("terminal_Id")]
		public int? Terminal_Id {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonProperty("time_Stamp")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonProperty("user_Id_Stamp")]
		public int? User_Id_Stamp {get; set;}
	}
}
