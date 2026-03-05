using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Processor
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Processor
		[Newtonsoft.Json.JsonProperty("processor")]
		public string? processor {get; set;}
		//Property for database column Configuration
		[Newtonsoft.Json.JsonProperty("configuration")]
		public string? Configuration {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonIgnore()]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonIgnore()]
		public int? User_Id_Stamp {get; set;}
	}
}
