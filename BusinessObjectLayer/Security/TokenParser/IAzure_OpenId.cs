using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using System.IdentityModel.Tokens.Jwt;

namespace BusinessObjectLayer.Security.JWT
{
    public interface IAzure_OpenId
    {
        Task<OpenIdConnectConfiguration> Create();
        JwtSecurityTokenHandler JwtSecurityTokenHandler();
    }
}