using Model;

namespace BusinessObjectLayer
{
    public interface INewAccount
    {
        Task<New_User_Account?> Get_User();
        Task<Model.Action_Result> Save(New_User_Account newUserAccount);
        Task<UserToken> ValidateToken(string? token);
    }
}