using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Iotp_Transaction
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column Iotp_Transaction_Status_Id
		[Newtonsoft.Json.JsonProperty("iotp_Transaction_Status_Id")]
		public int? Iotp_Transaction_Status_Id {get; set;}
		//Property for database column Iotp_Brand_Id
		[Newtonsoft.Json.JsonProperty("iotp_Brand_Id")]
		public int? Iotp_Brand_Id {get; set;}
		//Property for database column Iotptrans_Id
		[Newtonsoft.Json.JsonProperty("iotptrans_Id")]
		public string? Iotptrans_Id {get; set;}
		//Property for database column Iotp_Transaction_Type_Id
		[Newtonsoft.Json.JsonProperty("iotp_Transaction_Type_Id")]
		public int? Iotp_Transaction_Type_Id {get; set;}
		//Property for database column Iotp_Customer_Id
		[Newtonsoft.Json.JsonProperty("iotp_Customer_Id")]
		public int? Iotp_Customer_Id {get; set;}
		//Property for database column Amount
		[Newtonsoft.Json.JsonProperty("amount")]
		public decimal? Amount {get; set;}
		//Property for database column Currency
		[Newtonsoft.Json.JsonProperty("currency")]
		public string? Currency {get; set;}
		//Property for database column Capture_Date
		[Newtonsoft.Json.JsonProperty("capture_Date")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Capture_Date {get; set;}
		//Property for database column Settle_Date
		[Newtonsoft.Json.JsonProperty("settle_Date")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Settle_Date {get; set;}
		//Property for database column Refund_Date
		[Newtonsoft.Json.JsonProperty("refund_Date")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Refund_Date {get; set;}
		//Property for database column Void_Date
		[Newtonsoft.Json.JsonProperty("void_Date")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Void_Date {get; set;}
		//Property for database column Iotp_Result_Id
		[Newtonsoft.Json.JsonProperty("iotp_Result_Id")]
		public int? Iotp_Result_Id {get; set;}
		//Property for database column Time_Stamp
		[Newtonsoft.Json.JsonProperty("time_Stamp")]
		[Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
		public DateTime? Time_Stamp {get; set;}
		//Property for database column User_Id_Stamp
		[Newtonsoft.Json.JsonProperty("user_Id_Stamp")]
		public int? User_Id_Stamp {get; set;}
		//Property for database column Iotp_Transaction_Id
		[Newtonsoft.Json.JsonProperty("iotp_Transaction_Id")]
		public int? Iotp_Transaction_Id {get; set;}
		//Property for database column UPDATE_USERID
		[Newtonsoft.Json.JsonProperty("update_USERID")]
		public string? Update_Userid {get; set;}
		//Property for database column Payment_Type_Id
		[Newtonsoft.Json.JsonProperty("payment_Type_Id")]
		public int? Payment_Type_Id {get; set;}
	}
}
