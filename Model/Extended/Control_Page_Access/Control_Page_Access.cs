using System.Collections.Generic;

namespace Model
{
    public partial class Control_Page_Access
    {        
        //Property for database column ControlJson
        [Newtonsoft.Json.JsonProperty("control")]
        public IList<Control_Page_Access_Control>? Control
        {
            get
            {
                if (Extension.hasValue(Controljson) && Controljson != null)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<IList<Control_Page_Access_Control>>(Controljson);
                }
                return null;
            }
            set
            {
                this.Controljson = Newtonsoft.Json.JsonConvert.SerializeObject(value);
            }
        }

        //Property for database column ReportJson
        [Newtonsoft.Json.JsonProperty("report")]
        public IList<Report_Page_Access_Control>? Report
        {
            get
            {
                if (Extension.hasValue(Reportjson) && Reportjson != null)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<IList<Report_Page_Access_Control>>(Reportjson);
                }
                return null;
            }
            set
            {
                this.Reportjson = Newtonsoft.Json.JsonConvert.SerializeObject(value);
            }
        }
    }
}
