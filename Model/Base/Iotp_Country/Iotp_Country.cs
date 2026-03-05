using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Iotp_Country
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Name
		[Newtonsoft.Json.JsonProperty("name")]
		public string? Name {get; set;}
		//Property for database column Alpha2Code
		[Newtonsoft.Json.JsonProperty("alpha2Code")]
		public string? Alpha2code {get; set;}
		//Property for database column Alpha3Code
		[Newtonsoft.Json.JsonProperty("alpha3Code")]
		public string? Alpha3code {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonProperty("time_Stamp")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonProperty("user_Id_Stamp")]
		public int? User_Id_Stamp {get; set;}
	}
}
