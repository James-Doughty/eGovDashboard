using Microsoft.Extensions.Options;
using System;
using TableDependency.SqlClient;
using TableDependency.SqlClient.Base.Enums;
using TableDependency.SqlClient.Base.EventArgs;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using System.Threading;
using System.Security.Claims;
using MediatR;

namespace DataAccessLayer
{
    public partial class Transaction_Queue : ITransaction_Queue
    {
        #region injection
        public IConnection __connection;
        #endregion


        #region constructor
        public Transaction_Queue(
        IConnection __connection)
        {
            this.__connection = __connection;
        }
        #endregion

        private SqlTableDependency<Model.Extended.TransactionQueue.Transaction_Queue>? _tableDependency;
        private readonly IServiceScopeFactory? _serviceScopeFactory;

        public Transaction_Queue(
            IServiceScopeFactory serviceScopeFactory,
            IConnection __connection)
        {
            this.__connection = __connection;
            _serviceScopeFactory = serviceScopeFactory;
        }

        public void StartMonitoring()
        {
            _tableDependency = new SqlTableDependency<Model.Extended.TransactionQueue.Transaction_Queue>(this.__connection.__databaseConfiguration.Value.SQLServer, "Transaction_Queue", null, null, null, null, DmlTriggerType.Insert, false);
            _tableDependency.OnChanged += TableDependency_OnChanged;
            _tableDependency.Start();           
        }

        public void StopMonitoring()
        {
            _tableDependency?.Stop();
            _tableDependency?.Dispose();
        }

        private async void TableDependency_OnChanged(object sender, RecordChangedEventArgs<Model.Extended.TransactionQueue.Transaction_Queue> e)
        {
            if (e.ChangeType != ChangeType.None)
            {
                // Publish MediatR notification
                // Recommended way: create a new scope
                using var scope = _serviceScopeFactory?.CreateScope();
                var mediator = scope?.ServiceProvider.GetRequiredService<IMediator>();

                //// pass only Ids to the handler
                await mediator!.Publish(new TransactionChangedNotification(e.Entity));                
            }
        }
    }
}
