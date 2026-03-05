using Model.Iotp_Processor;
using Model.Iotp_Processor.Schema;

namespace BusinessObjectLayer.IotpProcessor
{
    public interface IRevenue_Split
    {
        IList<Model.Iotp_Processor.Revenue_Split> Split(Iotp iotp);
    }
}