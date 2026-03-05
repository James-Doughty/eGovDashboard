namespace BusinessObjectLayer.Login
{
    public interface ILogin
    {
        Task<Model.UserToken> ValidateForms(Model.Forms_Login login);
        Task<Model.UserToken> ValidateAzure();
        Task<Model.UserToken> ValidateGoogle(Model.Google_Login login);
    }
}