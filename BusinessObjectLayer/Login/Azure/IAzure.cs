using Model;

namespace BusinessObjectLayer.Login
{
    public interface IAzure
    {
        Task<Model.UserToken> Validate();
    }
}