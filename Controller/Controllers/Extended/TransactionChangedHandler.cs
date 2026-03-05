using MediatR;
using Microsoft.AspNetCore.SignalR;
using DataAccessLayer;

namespace Controller
{
    public class TransactionChangedHandler : INotificationHandler<TransactionChangedNotification>
    {
        private readonly IHubContext<Transaction_Hub> _hubContext;

        public TransactionChangedHandler(IHubContext<Transaction_Hub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task Handle(TransactionChangedNotification notification, CancellationToken cancellationToken)
        {
            var _data = Newtonsoft.Json.JsonConvert.SerializeObject(notification.ChangedTransaction.GridTransaction);
            var connections = notification.ChangedTransaction.Connections;
            if (connections != null)
            {
                await _hubContext.Clients.Clients(connections).SendAsync("transactionNotification", _data);
            }
        }
    }
}
