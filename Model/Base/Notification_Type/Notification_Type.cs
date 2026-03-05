using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Notification_Type
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Type
		[Newtonsoft.Json.JsonProperty("type")]
		public string? Type {get; set;}
		//Property for database column Configuration
		[Newtonsoft.Json.JsonProperty("configuration")]
		public string? Configuration {get; set;}
	}
}
