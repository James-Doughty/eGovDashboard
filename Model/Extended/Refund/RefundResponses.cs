using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class RefundResponses
    {
        [Newtonsoft.Json.JsonProperty("response")]
        public IList<RefundResponse> Response { get; set; } = new List<RefundResponse>();
    }
}
