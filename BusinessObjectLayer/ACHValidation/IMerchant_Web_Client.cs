using System.Security.Cryptography.X509Certificates;

namespace BusinessObjectLayer.ACHValidation
{
    public interface IMerchant_Web_Client
    {
        X509Certificate2? GetCertificate(string ThumbPrint);
    }
}