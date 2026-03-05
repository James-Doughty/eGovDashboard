using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Account_Type
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Name
		[Newtonsoft.Json.JsonProperty("name")]
		public string? Name {get; set;}
		//Property for database column Configuration
		[Newtonsoft.Json.JsonProperty("configuration")]
		public string? Configuration {get; set;}
		//Property for database column Processor_Id
		[Newtonsoft.Json.JsonProperty("processor_Id")]
		public int? Processor_Id {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonIgnore()]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonIgnore()]
		public int? User_Id_Stamp {get; set;}
	}
}
