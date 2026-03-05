using System.Collections.Generic;

namespace Model
{
    public partial class GridMerchantTerminal
    {
        [Newtonsoft.Json.JsonProperty("terminals")]
        public IList<Terminal>? Terminals
        {
            get
            {
                if (Extension.hasValue(Terminals_Json) && Terminals_Json != null)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<List<Terminal>>(Terminals_Json); ;
                }
                return null;
            }
        }
    }
}