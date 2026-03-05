using Newtonsoft.Json;

namespace Model
{
    public partial class UserAccess_Payload
    {
        [Newtonsoft.Json.JsonProperty("navigationBar")]
        public IList<UserNavigationBar>? NavigationBar
        {
            get
            {
                if (Extension.hasValue(Pageaccessjson) && Pageaccessjson != null)
                {
                    return JsonConvert.DeserializeObject<List<Model.UserNavigationBar>>(Pageaccessjson);
                }
                return null;
            }
        }

        [Newtonsoft.Json.JsonProperty("merchant_Terminal_Access")]
        public IList<UserMerchant>? Merchant_Terminal_Access
        {
            get
            {
                if (Extension.hasValue(Usermerchantterminalsjson) && Usermerchantterminalsjson != null)
                {
                    return JsonConvert.DeserializeObject<List<Model.UserMerchant>>(Usermerchantterminalsjson);
                }
                return null;
            }
        }

        [Newtonsoft.Json.JsonProperty("userAccessControl")]
        public IList<UserAccessControl>? UserAccessControl
        {
            get
            {
                if (Extension.hasValue(Securityjson) && Securityjson != null)
                {
                    return Newtonsoft.Json.JsonConvert.DeserializeObject<IList<UserAccessControl>>(Securityjson);
                }
                return null;
            }
            set
            {
                Securityjson = Newtonsoft.Json.JsonConvert.SerializeObject(value);
            }
        }
    }
}