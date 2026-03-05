using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public partial class User
    {
        private Model.UserInstance.Configuration? _configurationSettings = null;

        [JsonIgnore]
        public Model.UserInstance.Configuration? ConfigurationSettings
        {
            get {
                if (_configurationSettings == null)
                {
                    if (Account_Configuration != null)
                    {
                        if (Account_Configuration.Length > 0)
                        {
                            if (Account_Configuration != "{}")
                            {
                                _configurationSettings = Newtonsoft.Json.JsonConvert.DeserializeObject<Model.UserInstance.Configuration>(Account_Configuration);
                            }
                        }
                    }
                }
                return _configurationSettings;
            }
            set
            {
                _configurationSettings= value;                
            }
        }

        public void Serialize()
        {
            this.Account_Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(_configurationSettings, new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            });
        }

    }
}
