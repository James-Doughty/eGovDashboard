using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Invoice_Group_Terminal
	{
		//Property for database column Terminal_Id
		[Newtonsoft.Json.JsonProperty("terminal_Id")]
		public int? Terminal_Id {get; set;}
		//Property for database column Invoice_Group_Id
		[Newtonsoft.Json.JsonProperty("invoice_Group_Id")]
		public int? Invoice_Group_Id {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonProperty("time_Stamp")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonProperty("user_Id_Stamp")]
		public int? User_Id_Stamp {get; set;}
	}
}
