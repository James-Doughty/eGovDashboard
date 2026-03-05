using ePayServiceReference;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjectLayer
{
    public class ePayServiceClientFactory : IePayServiceClientFactory
    {
        public IePayServiceSoapClient CreateClient(string serviceUrl)
        {
            //Creates soap api client
            return new ePayServiceSoapClient(ePayServiceSoapClient.EndpointConfiguration.ePayServiceSoap, serviceUrl);
        }
    }
}
