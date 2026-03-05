//using NUnit.Framework;
//using Moq;
//using Microsoft.Extensions.Options;
//using Microsoft.IdentityModel.Tokens;
//using System.Collections.Generic;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Threading.Tasks;
//using BusinessObjectLayer.Security.JWT;
//using System;
//using System.Text;
//using Microsoft.IdentityModel.Protocols.OpenIdConnect;
//using Microsoft.IdentityModel.Protocols;

//namespace BusinessObjectLayer.Tests.Security.JWT
//{
//    [TestFixture]
//    public class TokenParser_Tests
//    {
//        private Mock<IOptions<Model.AuthenticationConfiguration.Authentication>> mockOptions;
//        private TokenParser tokenParser;
//        private Mock<IAzure_OpenId> mockAzureOpenId;
//        private String Key = "[&HlwXO%?JB_m4doznQIYrWe3FV>xVn\"1Iy:jJ,Kro)_a+/sDU![-B_QQmgE+suz??HCK)HLDFK[seddo-tSlHLJ}%zRMmaV&=R5AYpkD69}09x:-I;@=>vh9u,*eojR";
//        private Mock<JwtSecurityTokenHandler> jwtSecurityTokenHandler;

//        [SetUp]
//        public void SetUp()
//        {
//            mockOptions = new Mock<IOptions<Model.AuthenticationConfiguration.Authentication>>();
//            mockOptions.Setup(o => o.Value).Returns(new Model.AuthenticationConfiguration.Authentication
//            {
//                Azure_Configuration = new Model.AuthenticationConfiguration.Azure_Configuration
//                {
//                    TenantId = "your-tenant-id",
//                    ClientId = "your-client-id"
//                }
//            });

//            var openIdConfig = new OpenIdConnectConfiguration
//            {
//                //SigningKeys = new List<SecurityKey> { new SymmetricSecurityKey(Guid.NewGuid().ToByteArray()) }
//            };

//            mockAzureOpenId = new Mock<IAzure_OpenId>();
//            mockAzureOpenId.Setup(m => m.Create())
//                                 .ReturnsAsync(openIdConfig);            
//            mockAzureOpenId.Setup(m => m.JwtSecurityTokenHandler()).Returns(new JwtSecurityTokenHandler());
            
//            tokenParser = new TokenParser(mockOptions.Object, mockAzureOpenId.Object);

//            jwtSecurityTokenHandler = new Mock<JwtSecurityTokenHandler>();
//        }

//        [Test]
//        public async Task ParseAzure_ShouldReturnAzureLogin_WithValidClaims()
//        {
//            var email = "test@example.com";
//            var oid = "object-id";
//            var tid = "tenant-id";

//            var claims = new List<Claim>
//            {
//                new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress", email),
//                new Claim("http://schemas.microsoft.com/identity/claims/objectidentifier", oid),
//                new Claim("http://schemas.microsoft.com/identity/claims/tenantid", tid)
//            };
//            var parameters = new TokenValidationParameters()
//            {
//                RequireAudience = false,
//                RequireExpirationTime = false,
//                ValidateAudience = false,
//                ValidateIssuer = false,
//                ValidateLifetime = false,
//                // The Audience should be the requested resource => client_id and or resource identifier.
//                // Refer to the "aud" claim in the token
//                ValidAudiences = new[] { "azure" },
//                // The issuer is the identity provider
//                // Refer to the "iss" claim in the token
//                ValidIssuers = new[] { $"https://login.microsoftonline.com/1/v2.0" },
//                IssuerSigningKeys = new List<SecurityKey> { new SymmetricSecurityKey(Guid.NewGuid().ToByteArray()) }
//            };


//            var token = CreateJwtToken(claims);
//            JwtSecurityTokenHandler _jwtSecurityTokenHandler = new JwtSecurityTokenHandler();
//            var results= await _jwtSecurityTokenHandler.ValidateTokenAsync(token, parameters);
//            jwtSecurityTokenHandler.Setup(j => j.ValidateTokenAsync(It.IsAny<string>(), It.IsAny<TokenValidationParameters>())).ReturnsAsync(() => results);

//            var result = await tokenParser.ParseAzure(token);

//            Assert.That(result, Is.Not.Null);
//            Assert.That(result.Email, Is.EqualTo(email));
//            Assert.That(result.OID, Is.EqualTo(oid));
//            Assert.That(result.TID, Is.EqualTo(tid));
//        }

//        private string CreateJwtToken(IEnumerable<Claim> claims)
//        {
//            var securityKey = new SymmetricSecurityKey( System.Text.ASCIIEncoding.ASCII.GetBytes(Key));
//            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

//            var tokenDescriptor = new SecurityTokenDescriptor
//            {
//                Subject = new ClaimsIdentity(claims),
//                Expires = DateTime.UtcNow.AddHours(1),
//                SigningCredentials = credentials,
//                Audience = "your-client-id",
//                Issuer = $"https://login.microsoftonline.com/your-tenant-id/v2.0"
//            };

//            var tokenHandler = new JwtSecurityTokenHandler();
//            var token = tokenHandler.CreateToken(tokenDescriptor);
//            return tokenHandler.WriteToken(token);
//        }
//    }
//}
