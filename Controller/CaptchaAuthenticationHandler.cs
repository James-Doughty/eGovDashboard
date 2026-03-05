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
    public class CaptchaAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        #region Property  
        readonly IOptions<Model.AuthenticationConfiguration.Authentication> authentication;
        readonly IHttpClient httpClient;
        #endregion

        #region Constructor  
        public CaptchaAuthenticationHandler(
            IOptions<Model.AuthenticationConfiguration.Authentication> authentication,
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            IHttpClient httpClient,
            UrlEncoder encoder)
            : base(options, logger, encoder)
        {
            this.authentication = authentication;
            this.httpClient = httpClient;
        }
        //public CaptchaAuthenticationHandler(
        //    IOptions<Model.AuthenticationConfiguration.Authentication> authentication,
        //    IOptionsMonitor<AuthenticationSchemeOptions> options,
        //    ILoggerFactory logger,
        //    UrlEncoder encoder,
        //    ISystemClock clock)
        //    : base(options, logger, encoder, clock)
        //{
        //    this.authentication = authentication;
        //}
        #endregion

        public async Task<bool> VerifyRecaptcha(string url, decimal? score,string secretKey, string userResponse)
        {
            Log.Information("VerifyRecaptcha:" + $"{url}?secret={secretKey}&response={userResponse}");
            //authentication
            var response = await this.httpClient.GetAsync($"{url}?secret={secretKey}&response={userResponse}");
            
            if (response.IsSuccessStatusCode)
            {
                var responseData = await response.Content.ReadAsStringAsync();
                // Parse the response JSON to check if the reCAPTCHA was successful
                // The JSON format includes a "success" property indicating the verification status
                // Example: {"success": true, "score": 0.9, "action": "submit"}
                if (responseData != null)
                {
                    dynamic? json_Response = Newtonsoft.Json.JsonConvert.DeserializeObject(responseData);
                    if (json_Response != null)
                    {
                        return json_Response.success == "true" && json_Response.score >= score;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            else
            {
                // Handle API request failure
                // For example, log the error or return a default verification status
                return false;
            }
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            try
            {
                if (Context.Request.Host.Host.ToLower() == "localhost" && Request.Headers.ContainsKey("X-Swagger"))
                {
                    // Create authenticated user principal
                    var claims = new[] { new Claim(ClaimTypes.Name, "username") };
                    var identity = new ClaimsIdentity(claims, Scheme.Name);
                    var principal = new ClaimsPrincipal(identity);
                    var ticket = new AuthenticationTicket(principal, Scheme.Name);

                    // Return successful authentication result
                    return AuthenticateResult.Success(ticket);
                }

                if (Request.Headers.ContainsKey("X-Recaptcha-Token"))
                {
                    Log.Information("Validating Captcha");

                    // Extract the reCAPTCHA token
                    string recaptchaToken = Request.Headers["X-Recaptcha-Token"].ToString();

                    // Validate the reCAPTCHA token
                    bool isRecaptchaValid = false;

                    if (this.authentication.Value.Google_Configuration.URL != null && this.authentication.Value.Google_Configuration.Recaptcha != null)
                    {
                        isRecaptchaValid = await VerifyRecaptcha(url: this.authentication.Value.Google_Configuration.URL,
                        score: this.authentication.Value.Google_Configuration.Score,
                        secretKey: this.authentication.Value.Google_Configuration.Recaptcha,
                        userResponse: recaptchaToken);
                        Log.Information("Validated Captcha");
                    }

                    if (isRecaptchaValid)
                    {
                        Log.Information("Captcha Valid");
                        // Create authenticated user principal
                        var claims = new[] { new Claim(ClaimTypes.Name, "username") };
                        var identity = new ClaimsIdentity(claims, Scheme.Name);
                        var principal = new ClaimsPrincipal(identity);
                        var ticket = new AuthenticationTicket(principal, Scheme.Name);

                        // Return successful authentication result
                        return AuthenticateResult.Success(ticket);
                    }
                    else
                    {
                        Log.Information("Captcha inalid");
                    }
                }
                else
                {
                    Log.Information("No Captcha Token");
                }
                // Return unauthorized result if no valid bearer token or reCAPTCHA token found
                return AuthenticateResult.Fail("Unauthorized");
            }
            catch (Exception ex)
            {
                Log.Information("Error:" + ex.Message);
                // Return unauthorized result if no valid bearer token or reCAPTCHA token found
                return AuthenticateResult.Fail("Unauthorized");
            }
        }

    }
}