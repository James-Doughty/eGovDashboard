using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Application_Email_Sent
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column From
		[Newtonsoft.Json.JsonProperty("from")]
		public string? From {get; set;}
		//Property for database column To
		[Newtonsoft.Json.JsonProperty("to")]
		public string? To {get; set;}
		//Property for database column Subject
		[Newtonsoft.Json.JsonProperty("subject")]
		public string? Subject {get; set;}
		//Property for database column Message
		[Newtonsoft.Json.JsonProperty("message")]
		public string? Message {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonProperty("time_Stamp")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonProperty("user_Id_Stamp")]
		public int? User_Id_Stamp {get; set;}
	}
}
