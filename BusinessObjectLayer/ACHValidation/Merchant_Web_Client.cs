using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjectLayer.ACHValidation
{
    public class Merchant_Web_Client : IMerchant_Web_Client
    {
        /// <summary>
        /// Load merchant cert
        /// </summary>
        /// <param name="ThumbPrint"></param>
        /// <returns></returns>
        public X509Certificate2? GetCertificate(string ThumbPrint)
        {
            return LoadCertificateFromStore(ThumbPrint);
        }

        /// <summary>
        /// Load cert from cert store
        /// </summary>
        /// <param name="ThumbPrint"></param>
        /// <returns></returns>
        private X509Certificate2? LoadCertificateFromStore(string ThumbPrint)
        {
            using (var store = new X509Store(StoreName.My, StoreLocation.LocalMachine))
            {
                store.Open(OpenFlags.ReadOnly);

                foreach (var cert in store.Certificates)
                {
                    if (cert.Thumbprint.ToLower() == ThumbPrint.ToLower())
                    {
                        return cert;
                    }
                }
            }

            return null;
        }
    }
}
