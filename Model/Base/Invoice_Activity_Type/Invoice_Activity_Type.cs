using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Invoice_Activity_Type
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Description
		[Newtonsoft.Json.JsonProperty("description")]
		public string? Description {get; set;}
		//Property for database column Order
		[Newtonsoft.Json.JsonProperty("order")]
		public int? Order {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonProperty("time_Stamp")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonProperty("user_Id_Stamp")]
		public int? User_Id_Stamp {get; set;}
	}
}
