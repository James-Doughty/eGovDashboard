using Model;

namespace BusinessObjectLayer
{
    public interface IProfile_XML
    {
        Task<Action_Result?> Make_PaymentXml(Profile_Payment_Request profile_Request);
        Task<Action_Result?> ProcessStoreXml(Profile_Request profile_Request);
        Task<Action_Result?> ProcessUnStoreXml(string? profileId, int? accountId);
    }
}