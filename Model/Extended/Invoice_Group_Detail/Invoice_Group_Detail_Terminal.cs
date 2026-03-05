using Newtonsoft.Json;
using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Invoice_Group_Detail_Terminal
	{
        [JsonProperty("terminal_Id")]
        public int? Terminal_Id { get; set; }

        [JsonProperty("tid")]
        public string? TID { get; set; }

        [JsonProperty("terminal_Name")]
        public string? Terminal_Name { get; set; }

        [JsonProperty("mid")]
        public string? MID { get; set; }

        [JsonProperty("merchant_Name")]
        public string? Merchant_Name { get; set; }

        [JsonProperty("merchant_Id")]
        public int? Merchant_Id { get; set; }

        [JsonProperty("charge")]
        public decimal? Charge { get; set; }

        [JsonProperty("invoice_Charge_Type_Description")]
        public string? Invoice_Charge_Type_Description { get; set; }

        [JsonProperty("invoice_Charge_Type_Id")]
        public int? Invoice_Charge_Type_Id { get; set; }

        [JsonProperty("service_Fee")]
        public bool? Service_Fee { get; set; }
    }
}
