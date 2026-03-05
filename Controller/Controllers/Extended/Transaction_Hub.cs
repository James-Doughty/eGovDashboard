using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using BusinessObjectLayer;
using Model;
using Microsoft.AspNetCore.SignalR;
using TableDependency.SqlClient.Base.Messages;

namespace Controller
{
    public class Transaction_Hub : Hub
    {
        public async Task SendMessage( string message)
        {
            // Send transaction update to clients
            await Clients.All.SendAsync("ReceiveMessage", message);
        }
    }
}

