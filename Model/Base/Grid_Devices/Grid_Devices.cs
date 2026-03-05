using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Grid_Devices
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Name
		[Newtonsoft.Json.JsonProperty("name")]
		public string? Name {get; set;}
		//Property for database column HSN
		[Newtonsoft.Json.JsonProperty("hsn")]
		public string? Hsn {get; set;}
		//Property for database column Reference Name
		[Newtonsoft.Json.JsonProperty("reference_Name")]
		public string? Reference_Name {get; set;}
	}
}
