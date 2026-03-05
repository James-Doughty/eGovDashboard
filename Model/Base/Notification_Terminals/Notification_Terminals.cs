using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Notification_Terminals
	{
		//Property for database column Notification_Id
		[Newtonsoft.Json.JsonProperty("notification_Id")]
		public int? Notification_Id {get; set;}
		//Property for database column Configuration
		[Newtonsoft.Json.JsonProperty("configuration")]
		public string? Configuration {get; set;}
		//Property for database column Notification_Type_Id
		[Newtonsoft.Json.JsonProperty("notification_Type_Id")]
		public int? Notification_Type_Id {get; set;}
		//Property for database column Terminals_Json
		[Newtonsoft.Json.JsonIgnore()]
		public string? Terminals_Json {get; set;}
	}
}
