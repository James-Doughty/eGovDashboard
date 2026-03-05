using System;
using System.Collections.Generic;
namespace Model
{
	public partial class GridUser
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column First
		[Newtonsoft.Json.JsonProperty("first")]
		public string? First {get; set;}
		//Property for database column Last
		[Newtonsoft.Json.JsonProperty("last")]
		public string? Last {get; set;}
		//Property for database column Email
		[Newtonsoft.Json.JsonProperty("email")]
		public string? Email {get; set;}
		//Property for database column Status
		[Newtonsoft.Json.JsonProperty("status")]
		public string? Status {get; set;}
		//Property for database column Role
		[Newtonsoft.Json.JsonProperty("role")]
		public string? Role {get; set;}
		//Property for database column Last_Login
		[Newtonsoft.Json.JsonProperty("last_Login")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Last_Login {get; set;}
		//Property for database column TotalRecords
		[Newtonsoft.Json.JsonProperty("totalRecords")]
		public int? Totalrecords {get; set;}
	}
}
