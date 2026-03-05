using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Control_Page_Access
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Friendly_Name
		[Newtonsoft.Json.JsonProperty("friendly_Name")]
		public string? Friendly_Name {get; set;}
		//Property for database column ControlJson
		[Newtonsoft.Json.JsonIgnore()]
		public string? Controljson {get; set;}
		//Property for database column ReportJson
		[Newtonsoft.Json.JsonIgnore()]
		public string? Reportjson {get; set;}
		//Property for database column Access
		[Newtonsoft.Json.JsonProperty("access")]
		public bool? Access {get; set;}
		//Property for database column Parent_Id
		[Newtonsoft.Json.JsonProperty("parent_Id")]
		public int? Parent_Id {get; set;}
		//Property for database column Navigatable
		[Newtonsoft.Json.JsonProperty("navigatable")]
		public bool? Navigatable {get; set;}
	}
}
