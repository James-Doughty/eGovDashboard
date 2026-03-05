using Model.Iotp_Processor.Schema;
using System.Xml.Linq;

namespace BusinessObjectLayer.IotpProcessor
{
    public interface IXmlToJson
    {
        Iotp Convert(XDocument data);
    }
}