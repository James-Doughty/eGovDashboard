using System;
using System.Collections.Generic;
namespace Model
{
	public partial class GridTransaction
	{
		//Property for database column RowNum
		[Newtonsoft.Json.JsonProperty("rowNum")]
		public long? Rownum {get; set;}
		//Property for database column TotalCount
		[Newtonsoft.Json.JsonProperty("totalCount")]
		public int? Totalcount {get; set;}
		//Property for database column TotalAmount
		[Newtonsoft.Json.JsonProperty("totalAmount")]
		public decimal? Totalamount {get; set;}
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Iotp_Transaction_JSON
		[Newtonsoft.Json.JsonIgnore()]
		public string? Iotp_Transaction_Json {get; set;}
		//Property for database column Iotp_Transaction_Detail_Card_JSON
		[Newtonsoft.Json.JsonIgnore()]
		public string? Iotp_Transaction_Detail_Card_Json {get; set;}
		//Property for database column Iotp_Transaction_Detail_Ach_JSON
		[Newtonsoft.Json.JsonIgnore()]
		public string? Iotp_Transaction_Detail_Ach_Json {get; set;}
		//Property for database column Iotp_Customer_JSON
		[Newtonsoft.Json.JsonIgnore()]
		public string? Iotp_Customer_Json {get; set;}
		//Property for database column Iotp_Trans_History_JSON
		[Newtonsoft.Json.JsonIgnore()]
		public string? Iotp_Trans_History_Json {get; set;}
		//Property for database column IOTP_Trans_Refund_JSON
		[Newtonsoft.Json.JsonIgnore()]
		public string? Iotp_Trans_Refund_Json {get; set;}
		//Property for database column IOTP_Trans_Void_JSON
		[Newtonsoft.Json.JsonIgnore()]
		public string? Iotp_Trans_Void_Json {get; set;}
		//Property for database column Merchant_Terminal_Split_JSON
		[Newtonsoft.Json.JsonIgnore()]
		public string? Merchant_Terminal_Split_Json {get; set;}
		//Property for database column Oasis_JSON
		[Newtonsoft.Json.JsonIgnore()]
		public string? Oasis_Json {get; set;}
		//Property for database column Comments_JSON
		[Newtonsoft.Json.JsonIgnore()]
		public string? Comments_Json {get; set;}
	}
}
