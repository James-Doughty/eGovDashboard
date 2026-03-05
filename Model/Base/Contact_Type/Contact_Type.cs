using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Contact_Type
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Contact_Description
		[Newtonsoft.Json.JsonProperty("contact_Description")]
		public string? Contact_Description {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonIgnore()]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonIgnore()]
		public int? User_Id_Stamp {get; set;}
	}
}
