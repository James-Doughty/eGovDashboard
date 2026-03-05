using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Profile
    {
        [Newtonsoft.Json.JsonProperty("iotp_Trans_Id")]
        public string? Iotp_Trans_Id { get; set; }
    }
}
