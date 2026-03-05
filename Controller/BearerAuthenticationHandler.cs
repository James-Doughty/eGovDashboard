using BusinessObjectLayer.Login;
using BusinessObjectLayer.Security;
using Google.Apis.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Serilog;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace Controller
{
    public class BearerAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        #region Property  
        readonly IUserToken userToken;
        #endregion

        #region Constructor  
        public BearerAuthenticationHandler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            IUserToken userToken,
            UrlEncoder encoder)
            : base(options, logger, encoder)
        {
            this.userToken = userToken;
        }

        //public BearerAuthenticationHandler(
        //    IOptionsMonitor<AuthenticationSchemeOptions> options,
        //    ILoggerFactory logger,
        //    IUserToken userToken,
        //    UrlEncoder encoder,
        //    ISystemClock clock)
        //    : base(options, logger, encoder, clock)
        //{
        //    this.userToken = userToken;
        //}
        #endregion

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (Context.Request.Host.Host.ToLower() == "localhost" && Request.Headers.ContainsKey("X-Swagger"))
            {
                Log.Information("Local host/swagger");
                // Create authenticated user principal
                var claims = new[] { new Claim(ClaimTypes.Name, "") };
                var identity = new ClaimsIdentity(claims, Scheme.Name);
                var principal = new ClaimsPrincipal(identity);
                var ticket = new AuthenticationTicket(principal, Scheme.Name);

                // Return successful authentication result
                return AuthenticateResult.Success(ticket);
            }
            // Check if the request has a bearer token
            if (Request.Headers.ContainsKey("Authorization") && Request.Headers["Authorization"].ToString().StartsWith("Bearer "))
            {
                // Extract the bearer token
                string token = Request.Headers["Authorization"].ToString()["Bearer ".Length..];
                Log.Information("Bearer:", token);

                // Validate the bearer token
                bool isValid = await ValidateBearerToken(token);

                if (isValid)
                {
                    Log.Information("Bearer Valid");
                    // Create authenticated user principal
                    var claims = new[] { new Claim(ClaimTypes.Name, "") };
                    var identity = new ClaimsIdentity(claims, Scheme.Name);
                    var principal = new ClaimsPrincipal(identity);
                    var ticket = new AuthenticationTicket(principal, Scheme.Name);

                    // Return successful authentication result
                    return AuthenticateResult.Success(ticket);
                }
                else
                {
                    Log.Information("Bearer Invalid");
                }
            }
            else
            {
                Log.Information("Missing Header");
            }

            // Return unauthorized result if no valid bearer token or reCAPTCHA token found
            return AuthenticateResult.Fail("Unauthorized");
        }

        private async Task<bool> ValidateBearerToken(string token)
        {
            if (token != null)
            {
                return await this.userToken.ValidateToken(token);
            }
            return false;
        }

    }
}