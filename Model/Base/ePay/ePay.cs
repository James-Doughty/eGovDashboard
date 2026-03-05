using System;
using System.Collections.Generic;
namespace Model
{
	public partial class ePay
	{
		//Property for database column ePay_Document
		[Newtonsoft.Json.JsonProperty("ePay_Document")]
		public string? Epay_Document {get; set;}
	}
}
