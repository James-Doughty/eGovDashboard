using System;

namespace Model
{
    public class GridTransaction_Search
    {
        [Newtonsoft.Json.JsonProperty("id")]
        public int? Id { get; set; }
        [Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
        [Newtonsoft.Json.JsonProperty("capture_Date_Start")]
        public DateTime? Capture_Date_Start { get; set; }
        [Newtonsoft.Json.JsonConverter(typeof(IsoDateTimeConverter))]
        [Newtonsoft.Json.JsonProperty("capture_Date_End")]
        public DateTime? Capture_Date_End { get; set; }
        [Newtonsoft.Json.JsonProperty("sort")]
        public string? Sort { get; set; }
        [Newtonsoft.Json.JsonProperty("page")]
        public int? Page { get; set; }
        [Newtonsoft.Json.JsonProperty("page_Size")]
        public int? Page_Size { get; set; }
        [Newtonsoft.Json.JsonProperty("merchant_Filter")]
        public string? Merchant_Filter { get; set; }
        [Newtonsoft.Json.JsonProperty("terminal_Filter")]
        public string? Terminal_Filter { get; set; }
        [Newtonsoft.Json.JsonProperty("data_Filter")]
        public string? Data_Filter { get; set; }
        [Newtonsoft.Json.JsonProperty("from_Amount")]
        public decimal? From_Amount { get; set; }
        [Newtonsoft.Json.JsonProperty("to_Amount")]
        public decimal? To_Amount { get; set; }
        [Newtonsoft.Json.JsonProperty("iotp_Transaction_Status_Id")]
        public string? Iotp_Transaction_Status_Id { get; set; }

    }
}
