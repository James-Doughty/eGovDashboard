using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using BusinessObjectLayer.Login.JWT;
using BusinessObjectLayer.Login;
using System.Security.Claims;
using Microsoft.Owin.Security.OAuth;

namespace Controller
{
    [AttributeUsage(AttributeTargets.Method)]
    public class WebApiAuthentication : Attribute, IAuthorizationFilter
    {
        private readonly IJwtHandler jwtHandler;

        public WebApiAuthentication(IJwtHandler jwtHandler)
        {
            this.jwtHandler = jwtHandler;
        }

        /// <summary>  
        /// This will Authorize User  
        /// </summary>  
        /// <returns></returns>  
        public async void OnAuthorization(AuthorizationFilterContext filterContext)
        {
            if (filterContext != null)
            {
                if (filterContext == null)
                {
                    throw new ArgumentNullException(nameof(filterContext));
                }

                bool isAnonymous = filterContext.ActionDescriptor.EndpointMetadata
                                         .Any(em => em.GetType() == typeof(AllowAnonymousAttribute)); //< -- Here it is

                if (isAnonymous) return;


                Microsoft.Extensions.Primitives.StringValues authTokens;
                filterContext.HttpContext.Request.Headers.TryGetValue("Authorization", out authTokens);

                var _token = authTokens.FirstOrDefault();

                if (_token != null)
                {
                    string authToken = _token;
                    if (authToken != null)
                    {
                        if (await this.jwtHandler.ValidateToken(authToken))
                        {
                            //var user = this.jwtHandler.GetUser(authToken);
                            //this.jwtHandler.ValidateToken(authToken);
                            //filterContext.HttpContext.Response.Headers.Add("Authorization", authToken);
                            //filterContext.HttpContext.Response.Headers.Add("AuthStatus", "Authorized");

                            //filterContext.HttpContext.Response.Headers.Add("storeAccessiblity", "Authorized");

                            return;
                        }
                        else
                        {
                            filterContext.HttpContext.Response.Headers.Add("Authorization", authToken);
                            filterContext.HttpContext.Response.Headers.Add("AuthStatus", "NotAuthorized");

                            filterContext.HttpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                            filterContext.HttpContext.Response.HttpContext.Features.Get<IHttpResponseFeature>().ReasonPhrase = "Not Authorized";
                            filterContext.Result = new JsonResult("NotAuthorized")
                            {
                                Value = new
                                {
                                    Status = "Error",
                                    Message = "Invalid Token"
                                },
                            };
                        }

                    }

                }
                else
                {
                    filterContext.HttpContext.Response.StatusCode = (int)HttpStatusCode.ExpectationFailed;
                    filterContext.HttpContext.Response.HttpContext.Features.Get<IHttpResponseFeature>().ReasonPhrase = "Please Provide authToken";
                    filterContext.Result = new JsonResult("Please Provide authToken")
                    {
                        Value = new
                        {
                            Status = "Error",
                            Message = "Please Provide authToken"
                        },
                    };
                }
            }
            //try
            //{
            //    // Allow Anonymous skips all authorization
            //    if (context.Filters.Any(item => item is IAllowAnonymousFilter))
            //    {
            //        return;
            //    }

            //    string authHeader = context.HttpContext.Request.Headers["Authorization"];
            //    if (authHeader != null)
            //    {
            //        var authHeaderValue = AuthenticationHeaderValue.Parse(authHeader);
            //        //var User = await this.authenticated.User(authHeaderValue.Parameter);

            //        //if (User == null)
            //        //{
            //        //    ReturnUnauthorizedResult(context);
            //        //}
            //        //else if (User.Id == null)
            //        //{
            //        //    ReturnUnauthorizedResult(context);
            //        //}
            //        //else
            //        //{
            //        //    context.RouteData.Values.Add("userIdStamp", User.Id);
            //        //}

            //        return;
            //    }

            //    ReturnUnauthorizedResult(context);
            //}
            //catch (FormatException)
            //{
            //    ReturnUnauthorizedResult(context);
            //}
        }

        public bool IsValidToken(string authToken)
        {
            //validate Token here  
            return true;
        }

        private void ReturnUnauthorizedResult(AuthorizationFilterContext context)
        {
            // Return 401 and a basic authentication challenge (causes browser to show login dialog)
            context.Result = new UnauthorizedResult();
        }
    }


    public class APIAUTHORIZATIONSERVERPROVIDER : OAuthAuthorizationServerProvider
    {
        public override async Task ValidateClientAuthentication(OAuthValidateClientAuthenticationContext context)
        {
            context.Validated(); //   
        }
        public override async Task GrantResourceOwnerCredentials(OAuthGrantResourceOwnerCredentialsContext context)
        {
            var identity = new ClaimsIdentity(context.Options.AuthenticationType);
            if (context.UserName == "admin" && context.Password == "admin")
            {
                identity.AddClaim(new Claim(ClaimTypes.Role, "admin"));
                identity.AddClaim(new Claim("username", "admin"));
                identity.AddClaim(new Claim(ClaimTypes.Name, "Hi Admin"));
                context.Validated(identity);
            }
            else if (context.UserName == "user" && context.Password == "user")
            {
                identity.AddClaim(new Claim(ClaimTypes.Role, "user"));
                identity.AddClaim(new Claim("username", "user"));
                identity.AddClaim(new Claim(ClaimTypes.Name, "Hi User"));
                context.Validated(identity);
            }
            else
            {
                context.SetError("invalid_grant", "Provided username and password is incorrect");
                return;
            }
        }
    }
}
