using System.Xml.Linq;

namespace BusinessObjectLayer.IotpProcessor
{
    public interface IPaymentProcessor
    {
        XDocument? Parse_XML(string data);
    }
}