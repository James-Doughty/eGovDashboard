using System.Collections.Generic;
using System.Xml.Linq;

namespace Model
{
    public partial class GridUser_Search
    {
        [Newtonsoft.Json.JsonProperty("pageNumber")]
        public int? PageNumber { get; set; }

        [Newtonsoft.Json.JsonProperty("pageSize")]
        public int? PageSize { get; set; }

        [Newtonsoft.Json.JsonProperty("sortColumn")]
        public string? SortColumn { get; set; }

        [Newtonsoft.Json.JsonProperty("sortDirection")]
        public string? SortDirection { get; set; }

        [Newtonsoft.Json.JsonProperty("filterFirst")]
        public string? FilterFirst { get; set; }

        [Newtonsoft.Json.JsonProperty("filterLast")]
        public string? FilterLast { get; set; }

        [Newtonsoft.Json.JsonProperty("filterEmail")]
        public string? FilterEmail { get; set; }

        [Newtonsoft.Json.JsonProperty("filterRole")]
        public int? FilterRole { get; set; }

        [Newtonsoft.Json.JsonProperty("filterStatus")]
        public int? FilterStatus { get; set; }

        [Newtonsoft.Json.JsonProperty("filterMerchant")]
        public int? FilterMerchant { get; set; }
        
        [Newtonsoft.Json.JsonProperty("userId")]
        public int? UserId { get; set; }
    }
}