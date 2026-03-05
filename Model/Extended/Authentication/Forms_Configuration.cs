using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.AuthenticationConfiguration
{
    public class Forms_Configuration
    {
        [Newtonsoft.Json.JsonProperty("lockoutAttempts")]
        public int? LockoutAttempts { get; set; }
    }
}
