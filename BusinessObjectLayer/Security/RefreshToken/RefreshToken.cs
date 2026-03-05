using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjectLayer.Security
{
    public class RefreshToken(IUserToken userToken,
          IHttpContextAccessor httpContextAccessor) : IRefreshToken
    {
        private readonly IUserToken userToken = userToken;
        private readonly IHttpContextAccessor httpContextAccessor = httpContextAccessor; // Accessor for HttpContext

        /// <summary>
        /// Generate a refresh token
        /// </summary>
        /// <returns></returns>
        public async Task<Model.UserToken> Generate()
        {
            Model.UserToken userToken = new(); // UserToken object to hold the result

            var _user = await this.userToken.GetUser();
            if (_user != null)
            {
                var token = await this.userToken.GenerateToken(_user);
                userToken.Expiration = token.expiration;
                if (httpContextAccessor.HttpContext != null)
                {
                    httpContextAccessor.HttpContext.Response.Headers.Append("Authorization", $"Bearer {token.token}"); // Add the token to the response headers
                    userToken.Valid = true;
                }
            }
            else
            {
                userToken.Valid = false;
                userToken.Message = "Error in generating Refresh Token";
            }

            return userToken;
        }

    }
}
