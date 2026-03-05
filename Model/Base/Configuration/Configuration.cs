using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Configuration
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonIgnore()]
		public int? Id {get; set;}
		//Property for database column Name
		[Newtonsoft.Json.JsonIgnore()]
		public string? Name {get; set;}
		//Property for database column Value
		[Newtonsoft.Json.JsonProperty("value")]
		public string? Value {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonIgnore()]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonIgnore()]
		public int? User_Id_Stamp {get; set;}
	}
}
