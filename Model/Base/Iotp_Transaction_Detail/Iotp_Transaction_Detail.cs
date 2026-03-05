using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Iotp_Transaction_Detail
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Iotp_Transaction
		[Newtonsoft.Json.JsonProperty("iotp_Transaction")]
		public string? Iotp_Transaction {get; set;}
		//Property for database column Iotp_Transaction_Detail_Card
		[Newtonsoft.Json.JsonProperty("iotp_Transaction_Detail_Card")]
		public string? Iotp_Transaction_Detail_Card {get; set;}
		//Property for database column Iotp_Transaction_Detail_Ach
		[Newtonsoft.Json.JsonProperty("iotp_Transaction_Detail_Ach")]
		public string? Iotp_Transaction_Detail_Ach {get; set;}
		//Property for database column Iotp_Customer
		[Newtonsoft.Json.JsonProperty("iotp_Customer")]
		public string? Iotp_Customer {get; set;}
		//Property for database column Iotp_Trans_History
		[Newtonsoft.Json.JsonProperty("iotp_Trans_History")]
		public string? Iotp_Trans_History {get; set;}
		//Property for database column IOTP_Trans_Refund
		[Newtonsoft.Json.JsonProperty("iotp_Trans_Refund")]
		public string? Iotp_Trans_Refund {get; set;}
		//Property for database column Merchant_Terminal_Split
		[Newtonsoft.Json.JsonProperty("merchant_Terminal_Split")]
		public string? Merchant_Terminal_Split {get; set;}
		//Property for database column Oasis
		[Newtonsoft.Json.JsonProperty("oasis")]
		public string? Oasis {get; set;}
		//Property for database column Comments
		[Newtonsoft.Json.JsonProperty("comments")]
		public string? Comments {get; set;}
	}
}
