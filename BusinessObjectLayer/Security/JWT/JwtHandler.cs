using System;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Sockets;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Logging;

namespace BusinessObjectLayer.Security.JWT
{
    public class JwtHandler : IJwtHandler
    {
        private readonly DataAccessLayer.IToken token; // IToken dependency injected in the constructor
        private readonly ILogger<JwtHandler> logger; // ILogger for logging

        public JwtHandler(DataAccessLayer.IToken token, ILogger<JwtHandler> logger)
        {
            this.token = token;
            this.logger = logger;
        }

        /// <summary>
        /// Get the token from the database
        /// </summary>
        /// <returns></returns>
        private async Task<Model.Token?> GetToken()
        {
            try
            {
                var _token = await token.Current(); // gets the current token using the IToken implementation
                return _token;
            }
            catch (Exception ex)
            {
                var _token = await token.Current(); // gets the current token using the IToken implementation
                logger.LogError(ex, "Error fetching the current token.");
                return null;
            }
        }

        /// <summary>
        /// Generate an encrypted token with the user model
        /// </summary>
        /// <param name="claims"></param>
        /// <param name="lifetime"></param>
        /// <returns></returns>
        public async Task<(string? token, DateTime? expiration)> GenerateToken(IEnumerable<Claim> claims, int? lifetime = null)
        {
            try
            {
                var token = await GetToken(); // gets the current token using the private GetTokenAsync method

                if (token != null)
                {
                    lifetime ??= token.Lifetime;

                    if (!string.IsNullOrEmpty(token.Key) && lifetime.HasValue)
                    {
                        var tokenHandler = new JwtSecurityTokenHandler(); // creates a new instance of the JWT security token handler
                        var key = Encoding.ASCII.GetBytes(token.Key); // encodes the token key into bytes
                        var secret = new SymmetricSecurityKey(key); // creates a new symmetric security key using the key bytes
                        var encryptingCredentials = new EncryptingCredentials(secret, JwtConstants.DirectKeyUseAlg, SecurityAlgorithms.Aes256CbcHmacSha512); // creates new encrypting credentials using the symmetric security key and encryption algorithm

                        var tokenDescriptor = new SecurityTokenDescriptor // creates a new security token descriptor for generating the JWT token
                        {
                            Audience = token.Audience, // sets the token audience to the one specified in the token object
                            Issuer = token.Issuer, // sets the token issuer to the one specified in the token object
                            Subject = new ClaimsIdentity(claims), // creates a new claims identity for the JWT token, adding a single claim with the serialized user object
                            Expires = DateTime.UtcNow.AddMinutes(lifetime.Value), // sets the expiration time of the token
                            SigningCredentials = new SigningCredentials(secret, SecurityAlgorithms.HmacSha256Signature), // sets the signing credentials for the JWT token, using the symmetric security key and the HMAC-SHA256 algorithm
                            EncryptingCredentials = encryptingCredentials // sets the encrypting credentials for the JWT token, using the encrypting credentials created earlier
                        };

                        var securityToken = tokenHandler.CreateJwtSecurityToken(tokenDescriptor); // creates a new JWT security token using the token descriptor
                        return (tokenHandler.WriteToken(securityToken), tokenDescriptor.Expires); // writes the JWT security token to a string and returns it
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogWarning("Exception {0}", ex.Message);
                return (null, null);
            }
            logger.LogWarning("Failed to generate token: token is null or token properties are missing.");
            return (null, null);
        }

        /// <summary>
        /// This method validates the JWT token using the specified token validation parameters
        /// and returns a ClaimsPrincipal object representing the token's claims.
        /// </summary>
        /// <param name="securityToken"></param>
        /// <param name="securityKey"></param>
        /// <param name="issuer"></param>
        /// <param name="audience"></param>
        /// <returns></returns>
        private static ClaimsPrincipal ValidateToken(string securityToken, string securityKey, string issuer, string audience)
        {
            if (securityToken.Contains("Bearer "))
            {
                securityToken = securityToken.Split("Bearer ")[1];
            }

            // Creates a new instance of the JWT security token handler
            var tokenHandler = new JwtSecurityTokenHandler();
            // Encodes the token key into bytes
            var key = Encoding.ASCII.GetBytes(securityKey);

            try
            {
                // Validates the JWT token using the token validation parameters
                // and stores the validated token in the out parameter.
                // Returns a ClaimsPrincipal object representing the token's claims.
                return tokenHandler.ValidateToken(securityToken, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true, // Sets whether or not to validate the issuer signing key
                    IssuerSigningKey = new SymmetricSecurityKey(key), // Sets the issuer signing key to the one specified in the token object
                    ValidateIssuer = true, // Sets whether or not to validate the issuer
                    ValidateAudience = true, // Sets whether or not to validate the audience
                    ValidIssuer = issuer, // Sets the valid issuer to the one specified in the token object
                    ValidAudience = audience, // Sets the valid audience to the one specified in the token object
                    ValidateLifetime = true, // Sets whether or not to validate the token's lifetime
                    ClockSkew = TimeSpan.Zero, // Sets the clock skew to zero
                    TokenDecryptionKey = new SymmetricSecurityKey(key) // Sets the decryption key to the one specified in the token object
                }, out _);
            }
            catch (Exception ex)
            {
                throw new SecurityTokenException("Token validation failed.", ex);
            }
        }

        /// <summary>
        /// Validate the user token
        /// </summary>
        /// <param name="securityToken"></param>
        /// <returns></returns>
        public async Task<bool> ValidateToken(string securityToken)
        {
            var token = await GetToken(); // gets the current token using the private GetTokenAsync method

            if (token != null) // if token is not null
            {
                if (!string.IsNullOrEmpty(token.Key) && !string.IsNullOrEmpty(token.Issuer) && !string.IsNullOrEmpty(token.Audience)) // if the token's key, issuer, and audience are not null
                {
                    try // try to validate the token using the ValidateToken method
                    {
                        ClaimsPrincipal claimsPrincipal = ValidateToken(securityToken, token.Key, token.Issuer, token.Audience);
                        return true; // if the validation succeeds, return true
                    }
                    catch (SecurityTokenException ex) // if the validation fails, catch the exception and return false
                    {
                        logger.LogWarning(ex, "Token validation failed.");
                        return false;
                    }
                }
            }

            logger.LogWarning("Token or its properties are null.");
            return false; // if the token or its properties are null, return false
        }

        /// <summary>
        /// Parse the user token
        /// </summary>
        /// <param name="securityToken"></param>
        /// <returns></returns>
        public async Task<ClaimsPrincipal?> ParseToken(string securityToken)
        {
            var token = await GetToken(); // gets the current token using the private GetTokenAsync method

            if (token != null) // if token is not null
            {
                if (!string.IsNullOrEmpty(token.Key) && !string.IsNullOrEmpty(token.Issuer) && !string.IsNullOrEmpty(token.Audience)) // if the token's key, issuer, and audience are not null
                {
                    try // try to validate the token using the ValidateToken method
                    {
                        return ValidateToken(securityToken, token.Key, token.Issuer, token.Audience);
                    }
                    catch (SecurityTokenException ex) // if the validation fails, catch the exception and return null
                    {
                        logger.LogWarning(ex, "Token parsing failed.");
                        return null;
                    }
                }
            }

            logger.LogWarning("Token or its properties are null.");
            return null; // if the token or its properties are null, return null
        }
    }
}
