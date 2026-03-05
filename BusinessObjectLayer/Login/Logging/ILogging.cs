namespace BusinessObjectLayer.Login
{
    public interface ILogging
    {        
        Task<Model.Application_Message> Record_Failed_Attempt(Model.User user, string email);
        Task Record_LogIn_Attempt(bool valid, string? userName, string? password, int? userId);
    }
}