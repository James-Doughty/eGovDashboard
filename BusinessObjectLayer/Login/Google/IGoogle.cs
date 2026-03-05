using Model;

namespace BusinessObjectLayer.Login
{
    public interface IGoogle
    {
        Task<Model.UserToken> Validate(Model.Google_Login login);
    }
}