using System;
using System.Collections.Generic;
namespace Model
{
	public partial class GridMerchantTerminal
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column MID
		[Newtonsoft.Json.JsonProperty("mid")]
		public string? Mid {get; set;}
		//Property for database column Merchant_Name
		[Newtonsoft.Json.JsonProperty("merchant_Name")]
		public string? Merchant_Name {get; set;}
		//Property for database column Short_Name
		[Newtonsoft.Json.JsonProperty("short_Name")]
		public string? Short_Name {get; set;}
		//Property for database column State_Orginization
		[Newtonsoft.Json.JsonProperty("state_Orginization")]
		public string? State_Orginization {get; set;}
		//Property for database column RowNum
		[Newtonsoft.Json.JsonProperty("rowNum")]
		public long? Rownum {get; set;}
		//Property for database column TotalCount
		[Newtonsoft.Json.JsonProperty("totalCount")]
		public int? Totalcount {get; set;}
		//Property for database column Terminals_JSON
		[Newtonsoft.Json.JsonIgnore()]
		public string? Terminals_Json {get; set;}
		//Property for database column Other_Number
		[Newtonsoft.Json.JsonProperty("other_Number")]
		public string? Other_Number {get; set;}
	}
}
