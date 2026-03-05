using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Token
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Key
		[Newtonsoft.Json.JsonProperty("key")]
		public string? Key {get; set;}
		//Property for database column Active
		[Newtonsoft.Json.JsonProperty("active")]
		public bool? Active {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonProperty("time_Stamp")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column DeActivated
		[Newtonsoft.Json.JsonProperty("deActivated")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Deactivated {get; set;}
		//Property for database column Issuer
		[Newtonsoft.Json.JsonProperty("issuer")]
		public string? Issuer {get; set;}
		//Property for database column Audience
		[Newtonsoft.Json.JsonProperty("audience")]
		public string? Audience {get; set;}
		//Property for database column Lifetime
		[Newtonsoft.Json.JsonProperty("lifetime")]
		public int? Lifetime {get; set;}
	}
}
