using System;
using System.Collections.Generic;
namespace Model
{
	public partial class GridTerminal
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Merchant_Id
		[Newtonsoft.Json.JsonProperty("merchant_Id")]
		public int? Merchant_Id {get; set;}
		//Property for database column TID
		[Newtonsoft.Json.JsonProperty("tid")]
		public string? Tid {get; set;}
		//Property for database column Account_Type_Id
		[Newtonsoft.Json.JsonIgnore()]
		public int? Account_Type_Id {get; set;}
		//Property for database column Terminal_Name
		[Newtonsoft.Json.JsonProperty("terminal_Name")]
		public string? Terminal_Name {get; set;}
		//Property for database column Deposit_Type
		[Newtonsoft.Json.JsonProperty("deposit_Type")]
		public bool? Deposit_Type {get; set;}
		//Property for database column Lock_CC
		[Newtonsoft.Json.JsonProperty("lock_CC")]
		public bool? Lock_Cc {get; set;}
		//Property for database column Lock_Ach
		[Newtonsoft.Json.JsonProperty("lock_Ach")]
		public bool? Lock_Ach {get; set;}
		//Property for database column Fund
		[Newtonsoft.Json.JsonProperty("fund")]
		public string? Fund {get; set;}
		//Property for database column Org
		[Newtonsoft.Json.JsonProperty("org")]
		public string? Org {get; set;}
		//Property for database column Activity
		[Newtonsoft.Json.JsonProperty("activity")]
		public string? Activity {get; set;}
		//Property for database column Source
		[Newtonsoft.Json.JsonProperty("source")]
		public string? Source {get; set;}
		//Property for database column Project
		[Newtonsoft.Json.JsonProperty("project")]
		public string? Project {get; set;}
		//Property for database column Grant_Id
		[Newtonsoft.Json.JsonProperty("grant_Id")]
		public string? Grant_Id {get; set;}
		//Property for database column Serial
		[Newtonsoft.Json.JsonProperty("serial")]
		public string? Serial {get; set;}
		//Property for database column Accounting_Template
		[Newtonsoft.Json.JsonProperty("accounting_Template")]
		public string? Accounting_Template {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonProperty("time_Stamp")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonProperty("user_Id_Stamp")]
		public int? User_Id_Stamp {get; set;}
		//Property for database column Service_Fee
		[Newtonsoft.Json.JsonProperty("service_Fee")]
		public bool? Service_Fee {get; set;}
		//Property for database column Name
		[Newtonsoft.Json.JsonProperty("name")]
		public string? Name {get; set;}
	}
}
