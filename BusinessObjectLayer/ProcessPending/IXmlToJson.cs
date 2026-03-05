using Model.Iotp_Processor;
using Model.ProcessPending.Schema;
using System.Xml.Linq;

namespace BusinessObjectLayer.ProcessPending
{
    public interface IXmlToJson
    {
        Iotp Convert(XDocument data);
    }
}