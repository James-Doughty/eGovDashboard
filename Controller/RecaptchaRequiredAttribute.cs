//using System;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.Controllers;
//using Microsoft.AspNetCore.Mvc.Filters;
//using Microsoft.Extensions.Options;
//using System.Threading.Tasks;

//namespace Controller
//{
//    //public class WebApiAuthentication : Attribute, IAuthorizationFilter
//    [AttributeUsage(AttributeTargets.Method)]
//    public class RecaptchaRequiredAttribute : Attribute, IAuthorizationFilter
//    {
//        readonly IOptions<Model.AuthenticationConfiguration.Authentication> authentication;

//        public RecaptchaRequiredAttribute(IOptions<Model.AuthenticationConfiguration.Authentication> authentication)
//        {
//            this.authentication = authentication;
//        }


//        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
//        {
//            // Perform reCAPTCHA validation
//            bool isRecaptchaValid = await ValidateRecaptchaAsync(context.HttpContext.Request);

//            if (!isRecaptchaValid)
//            {
//                context.Result = new StatusCodeResult(StatusCodes.Status403Forbidden);
//                return;
//            }
//        }

//        private async Task<bool> ValidateRecaptchaAsync(HttpRequest request)
//        {
//            Microsoft.Extensions.Primitives.StringValues recaptchaTokens;
//            request.Headers.TryGetValue("X-Recaptcha-Token", out recaptchaTokens);

//            return await VerifyRecaptcha(url: this.authentication.Value.Google_Configuration.url,
//                score: this.authentication.Value.Google_Configuration.score,
//                secretKey: this.authentication.Value.Google_Configuration.recaptcha,
//                userResponse: recaptchaTokens);
//        }

//        public async Task<bool> VerifyRecaptcha(string url, decimal score, string secretKey, string userResponse)
//        {
//            using (var httpClient = new HttpClient())
//            {
//                //authentication
//                var response = await httpClient.GetAsync($"{url}?secret={secretKey}&response={userResponse}");

//                if (response.IsSuccessStatusCode)
//                {
//                    var responseData = await response.Content.ReadAsStringAsync();
//                    // Parse the response JSON to check if the reCAPTCHA was successful
//                    // The JSON format includes a "success" property indicating the verification status
//                    // Example: {"success": true, "score": 0.9, "action": "submit"}
//                    dynamic jsonResponse = Newtonsoft.Json.JsonConvert.DeserializeObject(responseData);
//                    return jsonResponse.success == "true" && jsonResponse.score >= score;
//                }
//                else
//                {
//                    // Handle API request failure
//                    // For example, log the error or return a default verification status
//                    return false;
//                }
//            }
//        }

//    }
//}
