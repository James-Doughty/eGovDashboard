
namespace BusinessObjectLayer
{
    public interface IDelay
    {
        Task Wait(int millisecondsDelay);
        Task Wait(int millisecondsDelay, CancellationToken cancellationToken);
    }
}