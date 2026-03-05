using Model;

namespace BusinessObjectLayer
{
    public interface IVoid
    {
        Task<VoidResponse?> Cancel(VoidCancelRequest request);
        Task<VoidResponse?> Process(VoidRequest request);
    }
}