using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Iotp_Customer
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Iotp_Country_Id
		[Newtonsoft.Json.JsonProperty("iotp_Country_Id")]
		public int? Iotp_Country_Id {get; set;}
		//Property for database column Company
		[Newtonsoft.Json.JsonProperty("company")]
		public string? Company {get; set;}
		//Property for database column Prefix
		[Newtonsoft.Json.JsonProperty("prefix")]
		public string? Prefix {get; set;}
		//Property for database column First_Name
		[Newtonsoft.Json.JsonProperty("first_Name")]
		public string? First_Name {get; set;}
		//Property for database column Middle_Name
		[Newtonsoft.Json.JsonProperty("middle_Name")]
		public string? Middle_Name {get; set;}
		//Property for database column Last_Name
		[Newtonsoft.Json.JsonProperty("last_Name")]
		public string? Last_Name {get; set;}
		//Property for database column Suffix
		[Newtonsoft.Json.JsonProperty("suffix")]
		public string? Suffix {get; set;}
		//Property for database column Address_1
		[Newtonsoft.Json.JsonProperty("address_1")]
		public string? Address_1 {get; set;}
		//Property for database column Address_2
		[Newtonsoft.Json.JsonProperty("address_2")]
		public string? Address_2 {get; set;}
		//Property for database column Address_3
		[Newtonsoft.Json.JsonProperty("address_3")]
		public string? Address_3 {get; set;}
		//Property for database column City
		[Newtonsoft.Json.JsonProperty("city")]
		public string? City {get; set;}
		//Property for database column State
		[Newtonsoft.Json.JsonProperty("state")]
		public string? State {get; set;}
		//Property for database column Zip
		[Newtonsoft.Json.JsonProperty("zip")]
		public string? Zip {get; set;}
		//Property for database column Email
		[Newtonsoft.Json.JsonProperty("email")]
		public string? Email {get; set;}
		//Property for database column Phone
		[Newtonsoft.Json.JsonProperty("phone")]
		public string? Phone {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonIgnore()]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonIgnore()]
		public int? User_Id_Stamp {get; set;}
	}
}
