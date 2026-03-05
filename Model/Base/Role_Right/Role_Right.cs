using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Role_Right
	{
		//Property for database column Role_Id
		[Newtonsoft.Json.JsonProperty("role_Id")]
		public int? Role_Id {get; set;}
		//Property for database column Right_Id
		[Newtonsoft.Json.JsonProperty("right_Id")]
		public int? Right_Id {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonIgnore()]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonIgnore()]
		public int? User_Id_Stamp {get; set;}
	}
}
