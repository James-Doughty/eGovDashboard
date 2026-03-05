using Model;

namespace BusinessObjectLayer
{
    public interface IRefund
    {
        Task<RefundResponse?> Cancel(RefundCancelRequest request);
        Task<RefundResponses?> Process(RefundRequests request);
    }
}