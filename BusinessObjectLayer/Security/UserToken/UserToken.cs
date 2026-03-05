using BusinessObjectLayer.Security.JWT;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjectLayer.Security
{
    public class UserToken(IJwtHandler jwtHandler,
        IHttpContextAccessor httpContextAccessor) : IUserToken
    {
        private readonly IJwtHandler jwtHandler = jwtHandler; // JWT handler for token generation
        private readonly IHttpContextAccessor httpContextAccessor = httpContextAccessor; // Dependency for accessing the current HTTP context

        private readonly string userId = "userId";

        /// <summary>
        /// Generate a encrypted token with the user model
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public async Task<(string? token, DateTime? expiration)> GenerateToken(Model.User user)
        {
            return await GenerateToken(user.Id, null);
        }

        /// <summary>
        /// Generate a encrypted token with the user id
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="lifetime"></param>
        /// <returns></returns>
        public async Task<(string? token, DateTime? expiration)> GenerateToken(int? userId, int? lifetime)
        {
            if (userId != null)
            {                
                return await this.jwtHandler.GenerateToken([new Claim(this.userId, ((int)userId).ToString())], lifetime);
            }
            return (null, DateTime.Now.AddDays(-1));
        }

        /// <summary>
        /// Validate the token
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<bool> ValidateToken(string token)
        {
            return await this.jwtHandler.ValidateToken(token);
        }

        /// <summary>
        /// Get the user from the http request
        /// </summary>
        /// <returns></returns>
        public async Task<Model.User?> GetUser()
        {
            Model.User? user = null; // initializes a nullable user variable

            if (this.httpContextAccessor.HttpContext == null)
            {
                return null;
            }
            if (this.httpContextAccessor.HttpContext.Request.Headers["Authorization"].ToString().Contains("Bearer"))
            {
                string token = this.httpContextAccessor.HttpContext.Request.Headers["Authorization"].ToString()["Bearer ".Length..];

                if (await this.ValidateToken(token))
                {
                    user = await this.GetUser(token);
                }
            }
            return user;
        }

        /// <summary>
        /// Get the user from the claims
        /// </summary>
        /// <param name="security_token"></param>
        /// <returns></returns>
        public async Task<Model.User?> GetUser(string security_token)
        {
            Model.User? user = null; // initializes a nullable user variable

            try // try to validate the token using the ValidateToken method
            {
                ClaimsPrincipal? claimsPrincipal = await this.jwtHandler.ParseToken(security_token);

                if (claimsPrincipal != null)
                {
                    // loops through the claims in the token
                    var _userClaim = claimsPrincipal.Claims.ToList().Find((c) => c.Type == userId);
                    if (_userClaim != null)
                    {
                        user = new Model.User
                        {
                            Id = int.Parse(_userClaim.Value)
                        };
                    }
                }
            }
            catch // if the validation fails, catch the exception and set user to null
            {
                user = null;
            }

            return user; // returns the user object (which may be null)
        }
    }
}
