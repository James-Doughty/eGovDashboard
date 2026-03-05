using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Grid_Invoice_Group_Terminal
    {
		//Property for database column Id
		[Newtonsoft.Json.JsonProperty("id")]
		public int? Id {get; set;}
        //Property for database column Terminal_Name
        [Newtonsoft.Json.JsonProperty("terminal_Name")]
		public string? Terminal_Name { get; set;}
        //Property for database column TID
        [Newtonsoft.Json.JsonProperty("tid")]
		public string? TID { get; set;}
        //Property for database column Charge
        [Newtonsoft.Json.JsonProperty("charge")]
		public decimal? Charge { get; set;}
        [Newtonsoft.Json.JsonProperty("charge_Type")]
        public string? Charge_Type { get; set; }
        [Newtonsoft.Json.JsonProperty("service_Fee")]
        public bool? Service_Fee { get; set; }
    }
}
