using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    internal class Extension
    {
        public static bool hasValue(string? data)
        {
            if (data != null)
            {
                if (data != "")
                {
                    if (data != "[]")
                    {
                        if (data != "[{}]")
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }
    }
}
