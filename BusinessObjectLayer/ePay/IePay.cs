using Model;

namespace BusinessObjectLayer
{
    public interface IePay
    {
        Task<Action_Result> Process_Profile(string? id);
        Task<Action_Result> Generate_ePay_Link(Model.Profile_Payment profilePayment);
    }
}