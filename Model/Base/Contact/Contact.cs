using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Contact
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
		//Property for database column Phone
		[Newtonsoft.Json.JsonProperty("phone")]
		public string? Phone {get; set;}
		//Property for database column Fax
		[Newtonsoft.Json.JsonProperty("fax")]
		public string? Fax {get; set;}
		//Property for database column Address
		[Newtonsoft.Json.JsonProperty("address")]
		public string? Address {get; set;}
		//Property for database column City
		[Newtonsoft.Json.JsonProperty("city")]
		public string? City {get; set;}
		//Property for database column State
		[Newtonsoft.Json.JsonProperty("state")]
		public string? State {get; set;}
		//Property for database column Zip
		[Newtonsoft.Json.JsonProperty("zip")]
		public string? Zip {get; set;}
		//Property for database column Contact_Type_Id
		[Newtonsoft.Json.JsonProperty("contact_Type_Id")]
		public int? Contact_Type_Id {get; set;}
		//Property for database column User_Id
		[Newtonsoft.Json.JsonProperty("user_Id")]
		public int? User_Id {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonProperty("time_Stamp")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonProperty("user_Id_Stamp")]
		public int? User_Id_Stamp {get; set;}
	}
}
