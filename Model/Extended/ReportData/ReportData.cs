namespace Model.ReportViewer
{
    public class ReportData
    {
        [Newtonsoft.Json.JsonProperty("token")]
        public string? Token { get; set; }
        [Newtonsoft.Json.JsonProperty("path")]
        public string? Path { get; set; }
        [Newtonsoft.Json.JsonProperty("parameters")]
        public string? Parameters { get; set; }
    }

}