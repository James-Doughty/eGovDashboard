using System;
using System.Collections.Generic;
namespace Model
{
	public partial class User_Password_Reset
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column User_ID
		[Newtonsoft.Json.JsonProperty("user_ID")]
		public int? User_Id {get; set;}
		//Property for database column Date_Added
		[Newtonsoft.Json.JsonProperty("date_Added")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Date_Added {get; set;}
		//Property for database column Reset_UID
		[Newtonsoft.Json.JsonProperty("reset_UID")]
		public string? Reset_Uid {get; set;}
		//Property for database column Active
		[Newtonsoft.Json.JsonProperty("active")]
		public bool? Active {get; set;}
		//Property for database column Date_Changed
		[Newtonsoft.Json.JsonProperty("date_Changed")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Date_Changed {get; set;}
		//Property for database column Date_Expired
		[Newtonsoft.Json.JsonProperty("date_Expired")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Date_Expired {get; set;}
	}
}
