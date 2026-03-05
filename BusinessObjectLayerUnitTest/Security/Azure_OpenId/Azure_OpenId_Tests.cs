using Microsoft.Extensions.Options;
using NUnit.Framework;
using Moq;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using BusinessObjectLayer.Security;
using BusinessObjectLayer.Security.JWT;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Protocols;
using System.IdentityModel.Tokens.Jwt;

namespace BusinessObjectLayer.Tests.Security
{
    [TestFixture]
    public class Azure_OpenId_Tests
    {
        [Test]
        public async Task Create_ShouldReturnOpenIdConnectConfiguration()
        {
            // Arrange
            var mockOpenIdConnectConfig = new OpenIdConnectConfiguration
            {
                Issuer = "https://login.microsoftonline.com/test-tenant-id/v2.0"
            };

            var mockConfigurationManager = new Mock<IConfigurationManager<OpenIdConnectConfiguration>>();
            mockConfigurationManager
                .Setup(c => c.GetConfigurationAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(mockOpenIdConnectConfig);

            var azureOpenId = new Azure_OpenId(mockConfigurationManager.Object);

            // Act
            var result = await azureOpenId.Create();

            // Assert
            Assert.That(result, !Is.Null);
            Assert.That(result.Issuer, Is.EqualTo("https://login.microsoftonline.com/test-tenant-id/v2.0"));
        }

        [Test]
        public void JwtSecurityTokenHandler_ShouldReturnHandler()
        {
            // Arrange
            var mockConfigurationManager = new Mock<IConfigurationManager<OpenIdConnectConfiguration>>();
            var azureOpenId = new Azure_OpenId(mockConfigurationManager.Object);

            // Act
            var handler = azureOpenId.JwtSecurityTokenHandler();

            // Assert
            Assert.That(handler, !Is.Null);
            Assert.That(handler, Is.TypeOf<JwtSecurityTokenHandler>());
        }
    }
}
