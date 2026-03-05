using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Invoice_Group_Detail
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Group_Name
		[Newtonsoft.Json.JsonProperty("group_Name")]
		public string? Group_Name {get; set;}
		//Property for database column eMail_Address
		[Newtonsoft.Json.JsonProperty("eMail_Address")]
		public string? Email_Address {get; set;}
		//Property for database column Terminals_Json
		[Newtonsoft.Json.JsonIgnore()]
		public string? Terminals_Json {get; set;}
	}
}
