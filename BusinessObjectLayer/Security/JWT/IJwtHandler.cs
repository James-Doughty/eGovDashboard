using System.Security.Claims;

namespace BusinessObjectLayer.Security.JWT
{
    public interface IJwtHandler
    {
        Task<bool> ValidateToken(string token);
        Task<ClaimsPrincipal?> ParseToken(string security_token);
        Task<(string? token, DateTime? expiration)> GenerateToken(IEnumerable<Claim> claims, int? lifetime);
    }
}