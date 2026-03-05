namespace BusinessObjectLayer.Login
{
    public interface IForms
    {        
        Task<Model.UserToken> Validate(Model.Forms_Login login);
    }
}