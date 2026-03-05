using System;
using System.Collections.Generic;
using System.Text;
using MediatR;

namespace DataAccessLayer
{
    public class TransactionChangedNotification : MediatR.INotification, ITransactionChangedNotification
    {
        public Model.Extended.TransactionQueue.Transaction_Queue ChangedTransaction { get; }

        public TransactionChangedNotification(Model.Extended.TransactionQueue.Transaction_Queue changedTransaction)
        {
            ChangedTransaction = changedTransaction;
        }
    }
}
