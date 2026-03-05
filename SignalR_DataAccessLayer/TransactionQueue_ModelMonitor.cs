using Model;
using TableDependency.SqlClient;
using TableDependency.SqlClient.Base.Enums;
using TableDependency.SqlClient.Base.EventArgs;

namespace SignalR_DataAccessLayer
{
    // Define event arguments for transaction change events
    public class TransactionChangedEventArgs : EventArgs
    {
        // Include relevant data about the transaction change
        public Transaction_Queue ChangedTransaction { get; set; }

        public TransactionChangedEventArgs(Transaction_Queue changedTransaction)
        {
            ChangedTransaction = changedTransaction;
        }
    }

    public class TransactionQueue_Monitor : ITransactionQueue_Monitor
    {
        private readonly string _connectionString;
        private SqlTableDependency<Transaction_Queue>? _tableDependency = null;

        // Define event for transaction change notifications
        public event EventHandler<TransactionChangedEventArgs>? TransactionChanged;

        public TransactionQueue_Monitor()
        {
            _connectionString = "Data Source=d-egovsql11.dmz.ad,49100;Initial Catalog=eGov2;TrustServerCertificate=true;Integrated Security=False;User ID=eGovWebApplication;Password=Mbb2JdW89q2EN6jgcaqNkpCZaDXRkUJNyEtUWzZHozkEBvx6HDxkpoDqPo3NeD6Zw5dFqHpMyEGnCsojvP3z3o3vjwGskrNXKwsvLFzedWHo9TA9Btza7znDEW8ivjBX";
        }

        public void StartMonitoring()
        {
            _tableDependency = new SqlTableDependency<Transaction_Queue>(_connectionString);
            _tableDependency.OnChanged += TableDependency_OnChanged;
            _tableDependency.Start();
        }

        public void StopMonitoring()
        {
            if (_tableDependency != null)
            {
                _tableDependency.Stop();
                _tableDependency.Dispose();
            }
        }

        private void TableDependency_OnChanged(object sender, RecordChangedEventArgs<Transaction_Queue> e)
        {
            if (e.ChangeType != ChangeType.None)
            {
                // When a change occurs, raise the TransactionChanged event
                OnTransactionChanged(new TransactionChangedEventArgs(e.Entity));
            }
        }

        // Method to raise the TransactionChanged event
        protected virtual void OnTransactionChanged(TransactionChangedEventArgs e)
        {
            TransactionChanged?.Invoke(this, e);
        }
    }
}