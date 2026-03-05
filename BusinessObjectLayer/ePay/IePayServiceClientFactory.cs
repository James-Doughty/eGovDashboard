using ePayServiceReference;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjectLayer
{
    public interface IePayServiceClientFactory
    {
        IePayServiceSoapClient CreateClient(string serviceUrl);
    }
}
