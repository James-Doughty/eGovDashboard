using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Device
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Account_Type_Id
		[Newtonsoft.Json.JsonProperty("account_Type_Id")]
		public int? Account_Type_Id {get; set;}
		//Property for database column HSN
		[Newtonsoft.Json.JsonProperty("hsn")]
		public string? Hsn {get; set;}
		//Property for database column MerchantId
		[Newtonsoft.Json.JsonProperty("merchantId")]
		public int? Merchantid {get; set;}
		//Property for database column TerminalId
		[Newtonsoft.Json.JsonProperty("terminalId")]
		public int? Terminalid {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonIgnore()]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonIgnore()]
		public int? User_Id_Stamp {get; set;}
		//Property for database column Reference Name
		[Newtonsoft.Json.JsonProperty("reference_Name")]
		public string? Reference_Name {get; set;}
	}
}
