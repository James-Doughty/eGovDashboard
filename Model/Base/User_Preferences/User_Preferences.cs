using System;
using System.Collections.Generic;
namespace Model
{
	public partial class User_Preferences
	{
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
		//Property for database column User_Id
		[Newtonsoft.Json.JsonProperty("user_Id")]
		public int? User_Id {get; set;}
		//Property for database column Page_Access_ID
		[Newtonsoft.Json.JsonProperty("page_Access_ID")]
		public int? Page_Access_Id {get; set;}
		//Property for database column Preferences
		[Newtonsoft.Json.JsonProperty("preferences")]
		public string? Preferences {get; set;}
	}
}
