namespace BusinessObjectLayer.Security
{
    public interface IUserToken
    {
        Task<(string? token, DateTime? expiration)> GenerateToken(int? userId, int? lifetime);
        Task<(string? token, DateTime? expiration)> GenerateToken(Model.User user);
        Task<Model.User?> GetUser(string security_token);
        Task<bool> ValidateToken(string token);
        Task<Model.User?> GetUser();
    }
}