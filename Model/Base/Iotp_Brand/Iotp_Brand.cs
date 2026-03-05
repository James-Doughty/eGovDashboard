using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Iotp_Brand
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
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
		//Property for database column Deposit_Location
		[Newtonsoft.Json.JsonProperty("deposit_Location")]
		public string? Deposit_Location {get; set;}
		//Property for database column Ticket_Number
		[Newtonsoft.Json.JsonProperty("ticket_Number")]
		public string? Ticket_Number {get; set;}
		//Property for database column Discount_Fee
		[Newtonsoft.Json.JsonProperty("discount_Fee")]
		public double? Discount_Fee {get; set;}
		//Property for database column Is_Credit_Card
		[Newtonsoft.Json.JsonProperty("is_Credit_Card")]
		public bool? Is_Credit_Card {get; set;}
		//Property for database column BrandId
		[Newtonsoft.Json.JsonProperty("brandId")]
		public string? Brandid {get; set;}
	}
}
