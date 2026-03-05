using Model;

namespace BusinessObjectLayer
{
    public interface IDispute
    {
        Task<DisputeResponse?> Cancel(DisputeCancelRequest request);
        Task<DisputeResponse?> Process(DisputeRequests request);
    }
}