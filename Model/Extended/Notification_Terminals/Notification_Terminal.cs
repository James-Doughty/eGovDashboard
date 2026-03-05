using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Notification_Terminals
	{
        private IList<Notification_Terminal_Terminals>? terminals = new List<Notification_Terminal_Terminals>();
        [Newtonsoft.Json.JsonProperty("terminals")]
        public IList<Notification_Terminal_Terminals>? Terminals
        {
            get
            {
                if (Extension.hasValue(Terminals_Json) && Terminals_Json != null)
                {
                    terminals = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Notification_Terminal_Terminals>>(Terminals_Json); ;
                }
                return terminals;
            }
            set
            {
                Terminals_Json = Newtonsoft.Json.JsonConvert.SerializeObject(value);
            }
        }        
    }
}
