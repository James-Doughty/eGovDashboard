using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Invoices_Email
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
		//Property for database column Subject
		[Newtonsoft.Json.JsonProperty("subject")]
		public string? Subject {get; set;}
		//Property for database column Message
		[Newtonsoft.Json.JsonProperty("message")]
		public string? Message {get; set;}
		//Property for database column eMail_Address
		[Newtonsoft.Json.JsonProperty("eMail_Address")]
		public string? Email_Address {get; set;}
	}
}
