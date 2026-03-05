using Model;

namespace BusinessObjectLayer
{
    public interface IProfile
    {
        Task<Model.Action_Result?> Store(Model.Profile_Request profile_Request);
        Task<Model.Action_Result?> UnStore(string? profileId, int? accountId);
        Task<Model.Action_Result?> Make_Payment(Model.Profile_Payment_Request profile_Request);
    }
}