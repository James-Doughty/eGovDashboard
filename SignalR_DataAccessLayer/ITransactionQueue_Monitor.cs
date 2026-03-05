
namespace SignalR_DataAccessLayer
{
    public interface ITransactionQueue_Monitor
    {
        event EventHandler<TransactionChangedEventArgs> TransactionChanged;

        void StartMonitoring();
        void StopMonitoring();
    }
}