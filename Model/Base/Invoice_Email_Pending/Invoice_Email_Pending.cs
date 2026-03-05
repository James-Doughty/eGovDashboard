using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Invoice_Email_Pending
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Invoice_Id
		[Newtonsoft.Json.JsonProperty("invoice_Id")]
		public int? Invoice_Id {get; set;}
		//Property for database column Subject
		[Newtonsoft.Json.JsonProperty("subject")]
		public string? Subject {get; set;}
		//Property for database column Message
		[Newtonsoft.Json.JsonProperty("message")]
		public string? Message {get; set;}
		//Property for database column Date_Added
		[Newtonsoft.Json.JsonProperty("date_Added")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Date_Added {get; set;}
		//Property for database column Sent
		[Newtonsoft.Json.JsonProperty("sent")]
		public bool? Sent {get; set;}
		//Property for database column Date_Sent
		[Newtonsoft.Json.JsonProperty("date_Sent")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Date_Sent {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonProperty("time_Stamp")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonProperty("user_Id_Stamp")]
		public int? User_Id_Stamp {get; set;}
	}
}
