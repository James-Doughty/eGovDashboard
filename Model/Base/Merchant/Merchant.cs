using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Merchant
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonIgnore()]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonIgnore()]
		public int? User_Id_Stamp {get; set;}
		//Property for database column MID
		[Newtonsoft.Json.JsonProperty("mid")]
		public string? Mid {get; set;}
		//Property for database column Merchant_Name
		[Newtonsoft.Json.JsonProperty("merchant_Name")]
		public string? Merchant_Name {get; set;}
		//Property for database column Short_Name
		[Newtonsoft.Json.JsonProperty("short_Name")]
		public string? Short_Name {get; set;}
		//Property for database column State_Orginization
		[Newtonsoft.Json.JsonProperty("state_Orginization")]
		public string? State_Orginization {get; set;}
		//Property for database column Other_Number
		[Newtonsoft.Json.JsonProperty("other_Number")]
		public string? Other_Number {get; set;}
		//Property for database column Address
		[Newtonsoft.Json.JsonProperty("address")]
		public string? Address {get; set;}
		//Property for database column Address2
		[Newtonsoft.Json.JsonProperty("address2")]
		public string? Address2 {get; set;}
		//Property for database column City
		[Newtonsoft.Json.JsonProperty("city")]
		public string? City {get; set;}
		//Property for database column State
		[Newtonsoft.Json.JsonProperty("state")]
		public string? State {get; set;}
		//Property for database column Zip
		[Newtonsoft.Json.JsonProperty("zip")]
		public string? Zip {get; set;}
	}
}
