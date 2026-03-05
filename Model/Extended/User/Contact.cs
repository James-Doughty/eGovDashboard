namespace Model.UserInstance
{
    public class Contact
    {
        [Newtonsoft.Json.JsonProperty("first")]
        public string? First { get; set; }
        [Newtonsoft.Json.JsonProperty("last")]
        public string? Last { get; set; }
        [Newtonsoft.Json.JsonProperty("email")]
        public string? Email { get; set; }
        [Newtonsoft.Json.JsonProperty("phone")]
        public string? Phone { get; set; }
        [Newtonsoft.Json.JsonProperty("fax")]
        public string? Fax { get; set; }
        [Newtonsoft.Json.JsonProperty("address")]
        public string? Address { get; set; }
        [Newtonsoft.Json.JsonProperty("address2")]
        public string? Address2 { get; set; }
        [Newtonsoft.Json.JsonProperty("city")]
        public string? City { get; set; }
        [Newtonsoft.Json.JsonProperty("state")]
        public string? State { get; set; }
        [Newtonsoft.Json.JsonProperty("zip")]
        public string? Zip { get; set; }
        [Newtonsoft.Json.JsonProperty("contact_Type_Id")]
        public int? Contact_Type_Id { get; set; }
    }
}
