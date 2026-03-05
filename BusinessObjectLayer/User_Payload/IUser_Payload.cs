using Model;

namespace BusinessObjectLayer.UserAccount
{
    public interface IUser_Payload
    {
        Task<Model.UserAccess_Payload> GetUser();
        Task<Model.UserAccess_Payload> GetUser(int userId);
        Task<Model.Action_Result> Save(Model.UserNavigationBar? userNavigationBar);
    }
}