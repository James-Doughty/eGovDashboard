using System;
using System.Collections.Generic;
namespace Model
{
	public partial class Account_Type
	{
        [Newtonsoft.Json.JsonProperty("processor")]
        public Account_Type_Processor? Processor
        {
            get
            {
                if (Extension.hasValue(Configuration) && Configuration != null)
                {
                    var account_type_processor = Newtonsoft.Json.JsonConvert.DeserializeObject<Account_Type_Processor>(Configuration);
                    if (account_type_processor != null)
                    {
                        account_type_processor.Account_Type = this.Id;
                        return account_type_processor;
                    }
                }
                return null;
            }
            set
            {
                if (value != null)
                {
                    Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(value);
                }
                else
                {
                    Configuration = null;
                }
            }
        }
    }
}
