using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Report_Role
	{
		//Property for database column Report_Id
		[Newtonsoft.Json.JsonProperty("report_Id")]
		public int? Report_Id {get; set;}
		//Property for database column Role_Id
		[Newtonsoft.Json.JsonProperty("role_Id")]
		public int? Role_Id {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonProperty("time_Stamp")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonProperty("user_Id_Stamp")]
		public int? User_Id_Stamp {get; set;}
	}
}
