
namespace DataAccessLayer
{
    public interface ITransactionChangedNotification
    {
        Model.Extended.TransactionQueue.Transaction_Queue ChangedTransaction { get; }
    }
}