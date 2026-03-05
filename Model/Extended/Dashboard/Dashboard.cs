using Model.Extended;
using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Dashboard
	{
        //Property for database column Fiscal_Year
        [Newtonsoft.Json.JsonProperty("today")]
        public IList<Dashboard_Brand>? Today
        {
            get
            {
                if (Extension.hasValue(Todayjson) && Todayjson != null)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<IList<Dashboard_Brand>>(Todayjson);
                }
                return null;
            }
        }

        //Property for database column Fiscal_Year
        [Newtonsoft.Json.JsonProperty("previous_Day_Settlement")]
        public IList<Dashboard_Brand>? Previous_Day_Settlement
        {
            get
            {
                if (Extension.hasValue(Previous_Day_Settlementjson) && Previous_Day_Settlementjson != null)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<IList<Dashboard_Brand>>(Previous_Day_Settlementjson);
                }
                return null;
            }
        }
    }
}
