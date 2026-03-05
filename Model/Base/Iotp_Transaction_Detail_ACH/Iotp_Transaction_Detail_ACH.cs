using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Iotp_Transaction_Detail_ACH
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Iotp_Transaction_Id
		[Newtonsoft.Json.JsonProperty("iotp_Transaction_Id")]
		public int? Iotp_Transaction_Id {get; set;}
		//Property for database column ACH_Class
		[Newtonsoft.Json.JsonProperty("ach_Class")]
		public string? Ach_Class {get; set;}
		//Property for database column ACH_Header
		[Newtonsoft.Json.JsonProperty("ach_Header")]
		public string? Ach_Header {get; set;}
		//Property for database column Participant_Id
		[Newtonsoft.Json.JsonProperty("participant_Id")]
		public string? Participant_Id {get; set;}
		//Property for database column Name
		[Newtonsoft.Json.JsonProperty("name")]
		public string? Name {get; set;}
		//Property for database column Routing
		[Newtonsoft.Json.JsonProperty("routing")]
		public string? Routing {get; set;}
		//Property for database column Account
		[Newtonsoft.Json.JsonProperty("account")]
		public string? Account {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonProperty("time_Stamp")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonProperty("user_Id_Stamp")]
		public int? User_Id_Stamp {get; set;}
		//Property for database column Settlement_Date
		[Newtonsoft.Json.JsonProperty("settlement_Date")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Settlement_Date {get; set;}
		//Property for database column Account_Type_Id
		[Newtonsoft.Json.JsonProperty("account_Type_Id")]
		public int? Account_Type_Id {get; set;}
		//Property for database column Token
		[Newtonsoft.Json.JsonProperty("token")]
		public string? Token {get; set;}
	}
}
