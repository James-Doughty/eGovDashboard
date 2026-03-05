using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Password_Expiration
	{
		//Property for database column Expiration
		[Newtonsoft.Json.JsonProperty("expiration")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Expiration {get; set;}
	}
}
