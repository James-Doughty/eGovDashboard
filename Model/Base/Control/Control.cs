using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Control
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Control
		[Newtonsoft.Json.JsonProperty("control")]
		public string? control {get; set;}
		//Property for database column Friendly_Description
		[Newtonsoft.Json.JsonProperty("friendly_Description")]
		public string? Friendly_Description {get; set;}
		//Property for database column Page_Access_Id
		[Newtonsoft.Json.JsonProperty("page_Access_Id")]
		public int? Page_Access_Id {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonProperty("time_Stamp")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonProperty("user_Id_Stamp")]
		public int? User_Id_Stamp {get; set;}
	}
}
