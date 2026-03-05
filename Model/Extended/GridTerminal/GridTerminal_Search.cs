namespace Model
{
    public partial class GridTerminal_Search
    {
        [Newtonsoft.Json.JsonProperty("sort")]
        public string? Sort { get; set; }

        [Newtonsoft.Json.JsonProperty("sort_Order")]
        public string? Sort_Order { get; set; }

        [Newtonsoft.Json.JsonProperty("tid")]
        public string? TID { get; set; }

        [Newtonsoft.Json.JsonProperty("terminal_Name")]
        public string? Terminal_Name { get; set; }

        [Newtonsoft.Json.JsonProperty("accounting_Template")]
        public string? Accounting_Template { get; set; }

        [Newtonsoft.Json.JsonProperty("merchant_Id")]
        public int? Merchant_Id { get; set; }
    }
}