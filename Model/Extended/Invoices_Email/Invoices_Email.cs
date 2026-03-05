using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Invoices_Email
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("send")]
		public bool Send { get; set; } = false;
	}
}
