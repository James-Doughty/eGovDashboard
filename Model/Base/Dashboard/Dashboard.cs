using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Dashboard
	{
		//Property for database column Fiscal_Year
		[Newtonsoft.Json.JsonProperty("fiscal_Year")]
		public decimal? Fiscal_Year {get; set;}
		//Property for database column Month
		[Newtonsoft.Json.JsonProperty("month")]
		public decimal? Month {get; set;}
		//Property for database column TodayJson
		[Newtonsoft.Json.JsonProperty("todayJson")]
		public string? Todayjson {get; set;}
		//Property for database column Today_Refunds
		[Newtonsoft.Json.JsonProperty("today_Refunds")]
		public decimal? Today_Refunds {get; set;}
		//Property for database column Today_Voids
		[Newtonsoft.Json.JsonProperty("today_Voids")]
		public decimal? Today_Voids {get; set;}
		//Property for database column Previous_Day_SettlementJson
		[Newtonsoft.Json.JsonProperty("previous_Day_SettlementJson")]
		public string? Previous_Day_Settlementjson {get; set;}
	}
}
