using BusinessObjectLayer.ACHValidation;
using Microsoft.Extensions.Options;
using Model.ACHValidation;
using Moq;
using Moq.Protected;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjectLayer.ACHValidation
{
    [TestFixture]
    public class Account_ValidationTests
    {
        [Test]
        public async Task Validate_ReturnsDefaultAccept_WhenConfigIsNull()
        {
            // Arrange
            var mockToken = new Mock<IToken>();
            var mockMerchantWebClient = new Mock<IMerchant_Web_Client>();
            var mockOptions = new Mock<IOptions<US_Bank_Configuration>>();
            mockOptions.Setup(x => x.Value).Returns((US_Bank_Configuration)null);

            // IHttpClient is not used in this path, can be null or a mock
            var mockHttpClient = new Mock<IHttpClient>();

            var sut = new Account_Validation(
                mockToken.Object,
                mockMerchantWebClient.Object,
                mockOptions.Object,
                mockHttpClient.Object
            );

            // Act
            var result = await sut.Validate("123456789", "987654321");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.DebitRecommendation, Is.Not.Null);
            Assert.That(result.DebitRecommendation.Recommend, Is.EqualTo("ACCEPT"));
        }

        [Test]
        public async Task Validate_ReturnsDefaultAccept_WhenValidateIsFalse()
        {
            // Arrange
            var config = new US_Bank_Configuration { Validate = false };
            var mockToken = new Mock<IToken>();
            var mockMerchantWebClient = new Mock<IMerchant_Web_Client>();
            var mockOptions = new Mock<IOptions<US_Bank_Configuration>>();
            mockOptions.Setup(x => x.Value).Returns(config);

            var mockHttpClient = new Mock<IHttpClient>();

            var sut = new Account_Validation(
                mockToken.Object,
                mockMerchantWebClient.Object,
                mockOptions.Object,
                mockHttpClient.Object
            );

            // Act
            var result = await sut.Validate("123456789", "987654321");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.DebitRecommendation, Is.Not.Null);
            Assert.That(result.DebitRecommendation.Recommend, Is.EqualTo("ACCEPT"));
        }

        [Test]
        public async Task Validate_ReturnsDefaultAccept_WhenJsonIsInvalid()
        {
            // Arrange
            var config = new US_Bank_Configuration
            {
                Validate = true,
                Thumbprint = "thumb",
                UserName = "user",
                Password = "pass",
                Account_Validation = "https://test"
            };

            var mockToken = new Mock<IToken>();
            mockToken.Setup(x => x.GenerateToken()).ReturnsAsync(new Bearer_Token_Response { Access_Token = "token" });

            var mockMerchantWebClient = new Mock<IMerchant_Web_Client>();
            mockMerchantWebClient.Setup(x => x.GetCertificate(It.IsAny<string>())).Returns(new X509Certificate2());

            var mockOptions = new Mock<IOptions<US_Bank_Configuration>>();
            mockOptions.Setup(x => x.Value).Returns(config);

            var mockHttpClient = new Mock<IHttpClient>();
            var fakeResponse = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("not a json")
            };
            mockHttpClient
                .Setup(x => x.SendAsync(It.IsAny<HttpRequestMessage>()))
                .ReturnsAsync(fakeResponse);
            mockHttpClient.Setup(x => x.AddHandler(It.IsAny<HttpClientHandler>()));

            var sut = new Account_Validation(
                mockToken.Object,
                mockMerchantWebClient.Object,
                mockOptions.Object,
                mockHttpClient.Object
            );

            // Act
            var result = await sut.Validate("123456789", "987654321");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.DebitRecommendation, Is.Not.Null);
            Assert.That(result.DebitRecommendation.Recommend, Is.EqualTo("ACCEPT"));
        }


        [Test]
        public async Task Validate_ReturnsDefaultAccept_WhenJsonIsValid()
        {
            // Arrange
            var config = new US_Bank_Configuration
            {
                Validate = true,
                Thumbprint = "thumb",
                UserName = "user",
                Password = "pass",
                Account_Validation = "https://test"
            };

            var mockToken = new Mock<IToken>();
            mockToken.Setup(x => x.GenerateToken()).ReturnsAsync(new Bearer_Token_Response { Access_Token = "token" });

            var mockMerchantWebClient = new Mock<IMerchant_Web_Client>();
            mockMerchantWebClient.Setup(x => x.GetCertificate(It.IsAny<string>())).Returns(new X509Certificate2());

            var mockOptions = new Mock<IOptions<US_Bank_Configuration>>();
            mockOptions.Setup(x => x.Value).Returns(config);

            var mockHttpClient = new Mock<IHttpClient>();
            var fakeResponse = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(
                    Newtonsoft.Json.JsonConvert.SerializeObject(
                        new Model.ACHValidation.Account_Validation_Response()
                        {
                            DebitRecommendation = new Recommendation()
                            {
                                Recommend = "ACCEPT"
                            }
                        }
                        ))
            };
            mockHttpClient
                .Setup(x => x.SendAsync(It.IsAny<HttpRequestMessage>()))
                .ReturnsAsync(fakeResponse);
            mockHttpClient.Setup(x => x.AddHandler(It.IsAny<HttpClientHandler>()));

            var sut = new Account_Validation(
                mockToken.Object,
                mockMerchantWebClient.Object,
                mockOptions.Object,
                mockHttpClient.Object
            );

            // Act
            var result = await sut.Validate("123456789", "987654321");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.DebitRecommendation, Is.Not.Null);
            Assert.That(result.DebitRecommendation.Recommend, Is.EqualTo("ACCEPT"));
        }


        [Test]
        public async Task Validate_ReturnsDefaultAccept_WhenJsonIsNull()
        {
            // Arrange
            var config = new US_Bank_Configuration
            {
                Validate = true,
                Thumbprint = "thumb",
                UserName = "user",
                Password = "pass",
                Account_Validation = "https://test"
            };

            var mockToken = new Mock<IToken>();
            mockToken.Setup(x => x.GenerateToken()).ReturnsAsync(new Bearer_Token_Response { Access_Token = "token" });

            var mockMerchantWebClient = new Mock<IMerchant_Web_Client>();
            mockMerchantWebClient.Setup(x => x.GetCertificate(It.IsAny<string>())).Returns(new X509Certificate2());

            var mockOptions = new Mock<IOptions<US_Bank_Configuration>>();
            mockOptions.Setup(x => x.Value).Returns(config);

            var mockHttpClient = new Mock<IHttpClient>();
            var fakeResponse = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("null")
            };
            mockHttpClient
                .Setup(x => x.SendAsync(It.IsAny<HttpRequestMessage>()))
                .ReturnsAsync(fakeResponse);
            mockHttpClient.Setup(x => x.AddHandler(It.IsAny<HttpClientHandler>()));

            var sut = new Account_Validation(
                mockToken.Object,
                mockMerchantWebClient.Object,
                mockOptions.Object,
                mockHttpClient.Object
            );

            // Act
            var result = await sut.Validate("123456789", "987654321");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.DebitRecommendation, Is.Not.Null);
            Assert.That(result.DebitRecommendation.Recommend, Is.EqualTo("ACCEPT"));
        }
    }
}