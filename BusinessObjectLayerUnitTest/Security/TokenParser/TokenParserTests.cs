using NUnit.Framework;
using Moq;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using BusinessObjectLayer.Security.JWT;

namespace UnitTests
{
    [TestFixture]
    public class TokenParserTests
    {
        private Mock<IOptions<Model.AuthenticationConfiguration.Authentication>> _mockOptions;
        private Mock<IAzure_OpenId> _mockAzureOpenId;
        private TokenParser _tokenParser;

        [SetUp]
        public void Setup()
        {
            _mockOptions = new Mock<IOptions<Model.AuthenticationConfiguration.Authentication>>();
            _mockAzureOpenId = new Mock<IAzure_OpenId>();

            _mockOptions.Setup(o => o.Value).Returns(new Model.AuthenticationConfiguration.Authentication
            {
                Azure_Configuration = new Model.AuthenticationConfiguration.Azure_Configuration
                {
                    ClientId = "5ac3e43b-b6ed-48cf-8c6b-02356f1646e7",
                    TenantId = "fc94f18b-f843-4fb4-98d1-d83329fc0c2c"
                }
            });

            _tokenParser = new TokenParser(_mockOptions.Object, _mockAzureOpenId.Object);
        }

        [Test]
        public async Task ParseAzure_ValidToken_ReturnsParsedAzureLogin()
        {
            // Arrange
            var token = "test-token";
            var mockSigningKey = new SymmetricSecurityKey(new byte[32]);
            var mockClaims = new List<Claim>
            {
                new Claim("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/emailaddress", "test@example.com"),
                new Claim("http://schemas.microsoft.com/identity/claims/objectidentifier", "test-oid"),
                new Claim("http://schemas.microsoft.com/identity/claims/tenantid", "test-tid")
            };

            var mockClaimsIdentity = new ClaimsIdentity(mockClaims);
            var mockValidatedToken = new TokenValidationResult
            {
                IsValid = true,
                ClaimsIdentity = mockClaimsIdentity
            };

            _mockAzureOpenId.Setup(o => o.JwtSecurityTokenHandler().ValidateTokenAsync(
                It.IsAny<string>(), It.IsAny<TokenValidationParameters>()
            )).ReturnsAsync(mockValidatedToken);

            var connect = new Microsoft.IdentityModel.Protocols.OpenIdConnect.OpenIdConnectConfiguration();

            _mockAzureOpenId.Setup(o => o.Create()).ReturnsAsync(new Microsoft.IdentityModel.Protocols.OpenIdConnect.OpenIdConnectConfiguration());
            /*{
                SigningKeys = new[] { mockSigningKey }
            });*/

            // Act
            var result = await _tokenParser.ParseAzure(token);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Email, Is.EqualTo("test@example.com"));
            Assert.That(result.OID, Is.EqualTo("test-oid"));
            Assert.That(result.TID, Is.EqualTo("test-tid"));
        }

        [Test]
        public async Task ParseAzure_InvalidToken_ReturnsEmptyAzureLogin()
        {
            // Arrange
            var token = "invalid-token";

            var mockValidatedToken = new TokenValidationResult
            {
                IsValid = false
            };

            _mockAzureOpenId.Setup(o => o.Create()).ReturnsAsync(new Microsoft.IdentityModel.Protocols.OpenIdConnect.OpenIdConnectConfiguration());

            _mockAzureOpenId.Setup(o => o.JwtSecurityTokenHandler().ValidateTokenAsync(
                It.IsAny<string>(), It.IsAny<TokenValidationParameters>()
            )).ReturnsAsync(mockValidatedToken);

            // Act
            var result = await _tokenParser.ParseAzure(token);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Email, Is.Null);
            Assert.That(result.OID, Is.Null);
            Assert.That(result.TID, Is.Null);
        }
    }
}
