using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Invoices
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Invoice_Number
		[Newtonsoft.Json.JsonProperty("invoice_Number")]
		public string? Invoice_Number {get; set;}
		//Property for database column Name
		[Newtonsoft.Json.JsonProperty("name")]
		public string? Name {get; set;}
	}
}
