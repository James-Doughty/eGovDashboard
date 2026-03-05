using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Invoice_Detail
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Invoice_Id
		[Newtonsoft.Json.JsonProperty("invoice_Id")]
		public int? Invoice_Id {get; set;}
		//Property for database column Invoice_Activity_Type_Id
		[Newtonsoft.Json.JsonProperty("invoice_Activity_Type_Id")]
		public int? Invoice_Activity_Type_Id {get; set;}
		//Property for database column Transactions_Processed
		[Newtonsoft.Json.JsonProperty("transactions_Processed")]
		public int? Transactions_Processed {get; set;}
		//Property for database column Total_Revenue
		[Newtonsoft.Json.JsonProperty("total_Revenue")]
		public decimal? Total_Revenue {get; set;}
		//Property for database column Cost_Per_Transaction
		[Newtonsoft.Json.JsonProperty("cost_Per_Transaction")]
		public decimal? Cost_Per_Transaction {get; set;}
		//Property for database column Discount_Fee
		[Newtonsoft.Json.JsonProperty("discount_Fee")]
		public decimal? Discount_Fee {get; set;}
		//Property for database column Amount_Due
		[Newtonsoft.Json.JsonProperty("amount_Due")]
		public decimal? Amount_Due {get; set;}
		//Property for database column Convience_Fee_Collected
		[Newtonsoft.Json.JsonProperty("convience_Fee_Collected")]
		public decimal? Convience_Fee_Collected {get; set;}
		//Property for database column Amount_Owed
		[Newtonsoft.Json.JsonProperty("amount_Owed")]
		public decimal? Amount_Owed {get; set;}
		//Property for database column Description
		[Newtonsoft.Json.JsonProperty("description")]
		public string? Description {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonIgnore()]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonIgnore()]
		public int? User_Id_Stamp {get; set;}
	}
}
