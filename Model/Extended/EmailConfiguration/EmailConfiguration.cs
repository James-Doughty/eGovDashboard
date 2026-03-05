using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class EmailConfiguration
    {
        [Newtonsoft.Json.JsonProperty("from")]
        public string? From { get; set; }
        [Newtonsoft.Json.JsonProperty("smtpServer")]
        public string? SmtpServer { get; set; }
        [Newtonsoft.Json.JsonProperty("port")]
        public int Port { get; set; }
        [Newtonsoft.Json.JsonProperty("userName")]
        public string? UserName { get; set; }
        [Newtonsoft.Json.JsonProperty("password")]
        public string? Password { get; set; }
        [Newtonsoft.Json.JsonProperty("test")]
        public bool Test { get; set; } = false;
        [Newtonsoft.Json.JsonProperty("testdestination")]
        public string? TestDestination { get; set; }
    }
}
