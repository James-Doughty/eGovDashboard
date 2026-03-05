using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Invoice_Group
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Group_Name
		[Newtonsoft.Json.JsonProperty("group_Name")]
		public string? Group_Name {get; set;}
		//Property for database column eMail_Address
		[Newtonsoft.Json.JsonProperty("eMail_Address")]
		public string? Email_Address {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonProperty("time_Stamp")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonProperty("user_Id_Stamp")]
		public int? User_Id_Stamp {get; set;}
	}
}
