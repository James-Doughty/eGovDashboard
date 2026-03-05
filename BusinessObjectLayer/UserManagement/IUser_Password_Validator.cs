namespace BusinessObjectLayer.UserManagement
{
    public interface IUser_Password_Validator
    {
        Task<bool> Password_Used_Before(int? userId, string? password);
    }
}