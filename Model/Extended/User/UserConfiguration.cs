using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Model.UserInstance
{
    public class Configuration
    {
        [Newtonsoft.Json.JsonProperty("account")]
        public Account? Account { get; set; } = new Account();
    }
}
