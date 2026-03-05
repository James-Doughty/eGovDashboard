using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Iotp_Transaction_Comments
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Iotp_Transaction_Id
		[Newtonsoft.Json.JsonProperty("iotp_Transaction_Id")]
		public int? Iotp_Transaction_Id {get; set;}
		//Property for database column Comments
		[Newtonsoft.Json.JsonProperty("comments")]
		public string? Comments {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonProperty("time_Stamp")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonProperty("user_Id_Stamp")]
		public int? User_Id_Stamp {get; set;}
	}
}
