using System;
using System.Collections.Generic;
namespace Model
{
	public partial class User_Merchant
	{
		//Property for database column Merchant_Id
		[Newtonsoft.Json.JsonProperty("merchant_Id")]
		public int? Merchant_Id {get; set;}
		//Property for database column User_ID
		[Newtonsoft.Json.JsonProperty("user_ID")]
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
