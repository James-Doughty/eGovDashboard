using System;
using System.Collections.Generic;
using System.Text;

namespace Model.Encryption
{
    public class KeyRingEntry
    {
        public string KeyName { get; set; } = string.Empty;
        public string Key { get; set; } = string.Empty;
        public string IV { get; set; } = string.Empty;

    }
}
