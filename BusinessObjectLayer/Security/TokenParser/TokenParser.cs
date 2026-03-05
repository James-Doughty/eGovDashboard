using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjectLayer.Security.JWT
{
    public class TokenParser : ITokenParser
    {
        private readonly IOptions<Model.AuthenticationConfiguration.Authentication> configuration; // Configuration options for authentication
        private readonly IAzure_OpenId azure_OpenId;

        public TokenParser(IOptions<Model.AuthenticationConfiguration.Authentication> configuration, IAzure_OpenId azure_OpenId)
        {
            this.configuration = configuration;
            this.azure_OpenId= azure_OpenId;
        }

        public async Task<Model.Azure_Login> ParseAzure(string token)
        {
            Model.Azure_Login azure_Login = new();
            // Create a token handler
            var tokenHandler = this.azure_OpenId.JwtSecurityTokenHandler();

            // => use to retrieve the keys used by AAD to sign the token
            var config = await this.azure_OpenId.Create();

            var parameters = new TokenValidationParameters()
            {
                RequireAudience = true,
                RequireExpirationTime = true,
                ValidateAudience = true,
                ValidateIssuer = true,
                ValidateLifetime = true,
                // The Audience should be the requested resource => client_id and or resource identifier.
                // Refer to the "aud" claim in the token
                ValidAudiences = new[] { this.configuration.Value.Azure_Configuration.ClientId },
                // The issuer is the identity provider
                // Refer to the "iss" claim in the token
                ValidIssuers = new[] { $"https://login.microsoftonline.com/{this.configuration.Value.Azure_Configuration.TenantId}/v2.0" },
                IssuerSigningKeys = config.SigningKeys
            };

            // Read and validate the token
            var validatedToken = await tokenHandler.ValidateTokenAsync(token, parameters);

            if(validatedToken == null || !validatedToken.IsValid)
            {
                return azure_Login;
            }

            // Retrieve the claims from the validated token
            var claims = validatedToken.ClaimsIdentity.Claims;

            // You can access the individual claims and their values
            if (claims != null)
            {
                azure_Login = new Model.Azure_Login();
                foreach (var claim in claims)
                {
                    if (claim.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress")
                    {
                        azure_Login.Email = claim.Value;
                    }
                    if (claim.Type == "http://schemas.microsoft.com/identity/claims/objectidentifier")
                    {
                        azure_Login.OID = claim.Value;
                    }
                    if (claim.Type == "http://schemas.microsoft.com/identity/claims/tenantid")
                    {
                        azure_Login.TID = claim.Value;
                    }
                }
            }

            return azure_Login;
        }
    }
}
