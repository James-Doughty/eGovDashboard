using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Invoice_Group_Detail
	{
        [Newtonsoft.Json.JsonProperty("terminals")]
        public IList<Invoice_Group_Detail_Terminal>? Terminals { 
            get 
            {
                if (Extension.hasValue(Terminals_Json) && Terminals_Json != null)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<List<Invoice_Group_Detail_Terminal>>(Terminals_Json);
                }
                return null;
            }
            set
            {
                Terminals_Json = Newtonsoft.Json.JsonConvert.SerializeObject(value);
            }
        }
    }
}
