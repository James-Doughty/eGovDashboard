namespace BusinessObjectLayer.Login
{
    public interface IPasswordReset
    {
        Task<Model.UserToken> Reset(string? account);
        Task<Model.UserToken> ValidateToken(string? token);
        Task<bool> Password_Used_Before(string? password);
        Task<Model.UserToken> Update_Password(string new_password);
        Task<Model.UserToken> InvalidateToken(string? token);
    }
}