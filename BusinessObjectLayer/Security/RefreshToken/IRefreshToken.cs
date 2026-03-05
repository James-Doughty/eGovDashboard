namespace BusinessObjectLayer.Security
{
    public interface IRefreshToken
    {
        Task<Model.UserToken> Generate();
    }
}