using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Grid_Profile
	{
		//Property for database column CustomerJson
		[Newtonsoft.Json.JsonIgnore()]
		public string? Customerjson {get; set;}
		//Property for database column Number
		[Newtonsoft.Json.JsonProperty("number")]
		public string? Number {get; set;}
		//Property for database column ProfileId
		[Newtonsoft.Json.JsonProperty("profileId")]
		public string? Profileid {get; set;}
		//Property for database column Default_Account
		[Newtonsoft.Json.JsonProperty("default_Account")]
		public bool? Default_Account {get; set;}
	}
}
