using System;

namespace DataAccessLayer
{
    public partial interface ITransaction_Queue
    {
        void StartMonitoring();
        void StopMonitoring();
    }
}