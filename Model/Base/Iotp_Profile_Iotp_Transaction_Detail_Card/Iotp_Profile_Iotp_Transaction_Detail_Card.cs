using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Iotp_Profile_Iotp_Transaction_Detail_Card
	{
		//Property for database column Iotp_Profile_Id
		[Newtonsoft.Json.JsonProperty("iotp_Profile_Id")]
		public int? Iotp_Profile_Id {get; set;}
		//Property for database column Iotp_Transaction_Detail_Card_Id
		[Newtonsoft.Json.JsonProperty("iotp_Transaction_Detail_Card_Id")]
		public int? Iotp_Transaction_Detail_Card_Id {get; set;}
		//Property for database column Active
		[Newtonsoft.Json.JsonProperty("active")]
		public bool? Active {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonProperty("time_Stamp")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonProperty("user_Id_Stamp")]
		public int? User_Id_Stamp {get; set;}
	}
}
