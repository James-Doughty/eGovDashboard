using BusinessObjectLayer.ACHValidation;
using Microsoft.Extensions.Options;
using Model.ACHValidation;
using Moq;
using NUnit.Framework;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace BusinessObjectLayerUnitTest.ACHValidation
{
    [TestFixture]
    public class TokenTests
    {
        [Test]
        public async Task GenerateToken_ReturnsNull_WhenConfigIsNull()
        {
            // Arrange
            var mockMerchant = new Mock<IMerchant_Web_Client>();
            var mockHttpClient = new Mock<BusinessObjectLayer.IHttpClient>();
            var mockOptions = new Mock<IOptions<US_Bank_Configuration>>();
            mockOptions.Setup(x => x.Value).Returns((US_Bank_Configuration)null);

            var sut = new Token(mockMerchant.Object, mockHttpClient.Object, mockOptions.Object);

            // Act
            var result = await sut.GenerateToken();

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task GenerateToken_ReturnsNull_WhenThumbprintIsNull()
        {
            // Arrange
            var config = new US_Bank_Configuration
            {
                UserName = "user",
                Password = "pass",
                Thumbprint = null
            };
            var mockMerchant = new Mock<IMerchant_Web_Client>();
            var mockHttpClient = new Mock<BusinessObjectLayer.IHttpClient>();
            var mockOptions = new Mock<IOptions<US_Bank_Configuration>>();
            mockOptions.Setup(x => x.Value).Returns(config);

            var sut = new Token(mockMerchant.Object, mockHttpClient.Object, mockOptions.Object);

            // Act
            var result = await sut.GenerateToken();

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task GenerateToken_ReturnsNull_WhenCertificateIsNull()
        {
            // Arrange
            var config = new US_Bank_Configuration
            {
                UserName = "user",
                Password = "pass",
                Thumbprint = "SOME_THUMBPRINT"
            };
            var mockMerchant = new Mock<IMerchant_Web_Client>();
            mockMerchant.Setup(x => x.GetCertificate(It.IsAny<string>())).Returns((X509Certificate2)null);
            var mockHttpClient = new Mock<BusinessObjectLayer.IHttpClient>();
            var mockOptions = new Mock<IOptions<US_Bank_Configuration>>();
            mockOptions.Setup(x => x.Value).Returns(config);

            var sut = new Token(mockMerchant.Object, mockHttpClient.Object, mockOptions.Object);

            // Act
            var result = await sut.GenerateToken();

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task GenerateToken_ReturnsBearerTokenResponse_WhenHttpResponseIsValid()
        {
            // Arrange
            var config = new US_Bank_Configuration
            {
                UserName = "user",
                Password = "pass",
                Thumbprint = "SOME_THUMBPRINT",
                Token = "https://token-endpoint"
            };
            var mockMerchant = new Mock<IMerchant_Web_Client>();
            mockMerchant.Setup(x => x.GetCertificate(It.IsAny<string>())).Returns(new X509Certificate2());
            var mockHttpClient = new Mock<BusinessObjectLayer.IHttpClient>();
            var mockOptions = new Mock<IOptions<US_Bank_Configuration>>();
            mockOptions.Setup(x => x.Value).Returns(config);

            var expectedResponse = new Bearer_Token_Response
            {
                Access_Token = "abc123",
                Token_Type = "Bearer",
                Expires_In = 3600
            };
            var httpResponse = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(expectedResponse))
            };
            mockHttpClient
                .Setup(x => x.SendAsync(It.IsAny<HttpRequestMessage>()))
                .ReturnsAsync(httpResponse);
            mockHttpClient.Setup(x => x.AddHandler(It.IsAny<HttpClientHandler>()));

            var sut = new Token(mockMerchant.Object, mockHttpClient.Object, mockOptions.Object);

            // Act
            var result = await sut.GenerateToken();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Access_Token, Is.EqualTo("abc123"));
            Assert.That(result.Token_Type, Is.EqualTo("Bearer"));
            Assert.That(result.Expires_In, Is.EqualTo(3600));
        }


        [Test]
        public async Task GenerateToken_ReturnsBearerTokenResponse_WhenHttpResponseIsInvalid()
        {
            // Arrange
            var config = new US_Bank_Configuration
            {
                UserName = "user",
                Password = "pass",
                Thumbprint = "SOME_THUMBPRINT",
                Token = "https://token-endpoint"
            };
            var mockMerchant = new Mock<IMerchant_Web_Client>();
            mockMerchant.Setup(x => x.GetCertificate(It.IsAny<string>())).Returns(new X509Certificate2());
            var mockHttpClient = new Mock<BusinessObjectLayer.IHttpClient>();
            var mockOptions = new Mock<IOptions<US_Bank_Configuration>>();
            mockOptions.Setup(x => x.Value).Returns(config);

            var expectedResponse = new Bearer_Token_Response
            {
                Access_Token = "abc123",
                Token_Type = "Bearer",
                Expires_In = 3600
            };
            var httpResponse = new HttpResponseMessage(HttpStatusCode.BadRequest);
            mockHttpClient
                .Setup(x => x.SendAsync(It.IsAny<HttpRequestMessage>()))
                .ReturnsAsync(httpResponse);
            mockHttpClient.Setup(x => x.AddHandler(It.IsAny<HttpClientHandler>()));

            var sut = new Token(mockMerchant.Object, mockHttpClient.Object, mockOptions.Object);

            // Act
            var result = await sut.GenerateToken();

            // Assert
            Assert.That(result, Is.Null);
        }



        [Test]
        public async Task GenerateToken_ReturnsBearerTokenResponse_WhenHttpResponseIsNull()
        {
            // Arrange
            var config = new US_Bank_Configuration
            {
                UserName = "user",
                Password = "pass",
                Thumbprint = "SOME_THUMBPRINT",
                Token = "https://token-endpoint"
            };
            var mockMerchant = new Mock<IMerchant_Web_Client>();
            mockMerchant.Setup(x => x.GetCertificate(It.IsAny<string>())).Returns(new X509Certificate2());
            var mockHttpClient = new Mock<BusinessObjectLayer.IHttpClient>();
            var mockOptions = new Mock<IOptions<US_Bank_Configuration>>();
            mockOptions.Setup(x => x.Value).Returns(config);

            var expectedResponse = new Bearer_Token_Response
            {
                Access_Token = "abc123",
                Token_Type = "Bearer",
                Expires_In = 3600
            };
            var httpResponse = new HttpResponseMessage(HttpStatusCode.OK) // 200 is a success status code
            {
                Content = null
            };
            mockHttpClient
                .Setup(x => x.SendAsync(It.IsAny<HttpRequestMessage>()))
                .ReturnsAsync(httpResponse);
            mockHttpClient.Setup(x => x.AddHandler(It.IsAny<HttpClientHandler>()));

            var sut = new Token(mockMerchant.Object, mockHttpClient.Object, mockOptions.Object);

            // Act
            var result = await sut.GenerateToken();

            // Assert
            Assert.That(result, Is.Null);
        }

    }
}