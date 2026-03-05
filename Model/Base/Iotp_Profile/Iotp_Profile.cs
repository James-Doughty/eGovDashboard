using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Iotp_Profile
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Iotp_Customer_Id
		[Newtonsoft.Json.JsonProperty("iotp_Customer_Id")]
		public int? Iotp_Customer_Id {get; set;}
		//Property for database column ProfileId
		[Newtonsoft.Json.JsonProperty("profileId")]
		public string? Profileid {get; set;}
		//Property for database column Account_Id
		[Newtonsoft.Json.JsonProperty("account_Id")]
		public int? Account_Id {get; set;}
		//Property for database column Default_Account
		[Newtonsoft.Json.JsonProperty("default_Account")]
		public bool? Default_Account {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonProperty("time_Stamp")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonProperty("user_Id_Stamp")]
		public int? User_Id_Stamp {get; set;}
	}
}
