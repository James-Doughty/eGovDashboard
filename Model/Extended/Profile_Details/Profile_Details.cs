using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Profile_Details
	{
        [Newtonsoft.Json.JsonProperty("customer")]
        public Iotp_Customer? Customer
        {
            get
            {
                if (Extension.hasValue(Customerjson) && Customerjson != null)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<Iotp_Customer>(Customerjson);
                }
                return null;
            }
            set
            {
                this.Customerjson = Newtonsoft.Json.JsonConvert.SerializeObject(value);
            }
        }
        [Newtonsoft.Json.JsonProperty("card")]
        public Iotp_Transaction_Detail_Card? Card
        {
            get
            {
                if (Extension.hasValue(Cardjson) && Cardjson != null)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<Iotp_Transaction_Detail_Card>(Cardjson);
                }
                return null;
            }
            set
            {
                this.Cardjson = Newtonsoft.Json.JsonConvert.SerializeObject(value);
            }
        }
        [Newtonsoft.Json.JsonProperty("merchant_Access")]
        public IList<Profile_Details_Merchant>? Merchant_Access
        {
            get
            {
                if (Extension.hasValue(Merchant_Accessjson) && Merchant_Accessjson != null)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<IList<Profile_Details_Merchant>>(Merchant_Accessjson);
                }
                return [];
            }
            set
            {
                this.Merchant_Accessjson = Newtonsoft.Json.JsonConvert.SerializeObject(value);
            }
        }
    }
}
