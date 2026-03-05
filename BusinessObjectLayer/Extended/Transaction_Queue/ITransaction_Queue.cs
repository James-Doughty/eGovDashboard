using System.Threading.Tasks;
using Model;

namespace BusinessObjectLayer
{
    public interface ITransaction_Queue
    {
        Task<Action_Result> StartMonitoring(string connection_Id);
        void StopMonitoring();
    }
}
