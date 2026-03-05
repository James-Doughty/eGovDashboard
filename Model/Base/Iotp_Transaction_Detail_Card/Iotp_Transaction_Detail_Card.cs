using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Iotp_Transaction_Detail_Card
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Iotp_Transaction_Id
		[Newtonsoft.Json.JsonProperty("iotp_Transaction_Id")]
		public int? Iotp_Transaction_Id {get; set;}
		//Property for database column Number
		[Newtonsoft.Json.JsonProperty("number")]
		public string? Number {get; set;}
		//Property for database column Expiration
		[Newtonsoft.Json.JsonProperty("expiration")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Expiration {get; set;}
		//Property for database column Card_Holder_Name
		[Newtonsoft.Json.JsonProperty("card_Holder_Name")]
		public string? Card_Holder_Name {get; set;}
		//Property for database column Processor_Reference
		[Newtonsoft.Json.JsonProperty("processor_Reference")]
		public string? Processor_Reference {get; set;}
		//Property for database column Authorization_Code
		[Newtonsoft.Json.JsonProperty("authorization_Code")]
		public string? Authorization_Code {get; set;}
		//Property for database column Account_Type_Id
		[Newtonsoft.Json.JsonProperty("account_Type_Id")]
		public int? Account_Type_Id {get; set;}
		//Property for database column Settlement_Date
		[Newtonsoft.Json.JsonProperty("settlement_Date")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Settlement_Date {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonProperty("time_Stamp")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonProperty("user_Id_Stamp")]
		public int? User_Id_Stamp {get; set;}
		//Property for database column Token
		[Newtonsoft.Json.JsonProperty("token")]
		public string? Token {get; set;}
	}
}
