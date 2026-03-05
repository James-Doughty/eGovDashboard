using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Grid_Invoice_Group
	{
		//Property for database column Terminals
		[Newtonsoft.Json.JsonProperty("terminals")]
		public IList<Grid_Invoice_Group_Terminal>? Terminals { 
			get {
                if (Extension.hasValue(this.Terminals_Json) && Terminals_Json != null)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<List<Grid_Invoice_Group_Terminal>>(Terminals_Json);
                }
                return null;
            }
        }
	}
}
