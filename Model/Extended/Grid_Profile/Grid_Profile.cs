using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Grid_Profile
	{

        [Newtonsoft.Json.JsonProperty("customer")]
        public Iotp_Transaction_Detail_Result_Iotp_Customer? Customer
        {
            get
            {
                if (Extension.hasValue(Customerjson) && Customerjson != null)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<Iotp_Transaction_Detail_Result_Iotp_Customer>(Customerjson);
                }
                return null;
            }
            set
            {
                this.Customerjson = Newtonsoft.Json.JsonConvert.SerializeObject(value);
            }
        }
    }
}
