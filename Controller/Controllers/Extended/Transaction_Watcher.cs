using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using BusinessObjectLayer;

namespace Controller
{
    [Route("api")]
    [ApiController]
    public partial class Transaction_Watcher : ControllerBase
    {
        private readonly ITransaction_Queue _transactionProcessor;

        public Transaction_Watcher(ITransaction_Queue transactionProcessor)
        {
            _transactionProcessor = transactionProcessor;
        }

        [HttpPost, Route("[controller]/startMonitoring")]
        public async Task<IActionResult> StartMonitoringTransactions(string connection_Id)
        {
            return Ok(await _transactionProcessor.StartMonitoring(connection_Id));
        }

        [HttpPost, Route("[controller]/stopMonitoring")]
        public void StopMonitoringTransactions()
        {
            _transactionProcessor.StopMonitoring();
        }
    }
}

//using Controller;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Authorization;
//using BusinessObjectLayer;
//using Microsoft.AspNetCore.SignalR;
//using TableDependency.SqlClient.Base.Messages;

//namespace Controller
//{
//    [Route("api")]
//    [ApiController]
//    public partial class Transaction_Watcher: ControllerBase
//	{
//        private readonly ITransaction_Queue _transactionProcessor;
//        private readonly IHubContext<Transaction_Hub> hubContext;

//        public Transaction_Watcher(IHubContext<Transaction_Hub> hubContext, ITransaction_Queue transactionProcessor)
//        {
//            this.hubContext = hubContext;
//            _transactionProcessor = transactionProcessor;
//            _transactionProcessor.TransactionChanged += OnTransactionChanged;
//        }

//        [HttpPost, Route("[controller]/startMonitoring")]
//        public async Task<IActionResult> StartMonitoringTransactions(string connection_Id)
//        {
//            return Ok(await _transactionProcessor.StartMonitoring(connection_Id));
//        }

//        [HttpPost, Route("[controller]/stopMonitoring")]
//        public void StopMonitoringTransactions()
//        {
//            _transactionProcessor.StopMonitoring();
//        }

//        // Method to raise the TransactionChanged event
//        private void OnTransactionChanged(object? sender, Model.Extended.TransactionQueue.Transaction_Queue e)
//        {
//            var _data = Newtonsoft.Json.JsonConvert.SerializeObject(e.GridTransaction);
//            var connections = e.Connections;
//            if (connections != null) {
//                this.hubContext.Clients.Clients(connections).SendAsync("transactionNotification", _data);
//            }
//        }
//    }
//}

