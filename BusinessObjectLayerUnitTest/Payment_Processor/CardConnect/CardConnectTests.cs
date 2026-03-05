using BusinessObjectLayer;
using BusinessObjectLayer.Payment_Processor;
using Microsoft.Extensions.Logging;
using Model;
using Model.Credit_Card_Processor.CardPointe;
using Moq;
using Newtonsoft.Json;
using NSubstitute;
using NUnit.Framework;
using NUnit.Framework.Constraints;
using System;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjectLayerUnitTest.Payment_Processor.CardConnect
{

    [TestFixture]
    public class CardConnectTests
    {
        private Mock<IHttpClient> mockHttpClient;
        private Mock<ILogger<Card_Connect>> mockLogger;
        private Card_Connect cardConnect;
        private Model.CardConnect testCardConnect;

        [SetUp]
        public void Setup()
        {
            mockHttpClient = new Mock<IHttpClient>();
            mockLogger = new Mock<ILogger<Card_Connect>>();
            cardConnect = new Card_Connect(mockHttpClient.Object, mockLogger.Object);

            testCardConnect = new Model.CardConnect
            {
                AccountName = "testUser",
                Password = "testPass",
                Origin = "https://api.test.com/",
                MerchantIdentifier = "123456"
            };
        }

        [Test]
        public async Task Inquire_ShouldReturnValidResponse_OnSuccess()
        {
            // Arrange
            var expectedJson = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Credit_Card_Processor.CardPointe.Inquire.Response() {
                Merchant_Id = "123456789012",
                Order_Id = "7372819823727189E76",
                Expiry = "1228",
                Amount  = 106.00m,
                Currency  = "USD",
                Retrieval_Reference = "123456789012",
                ResponseStatus = "A"
            });
            var httpResponse = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(expectedJson, Encoding.UTF8, "application/json")
            };

            mockHttpClient.Setup(c => c.Client).Returns(new System.Net.Http.HttpClient());
            mockHttpClient.Setup(c => c.GetAsync(It.IsAny<string>()))
                          .ReturnsAsync(httpResponse);

            // Act
            var result = await cardConnect.Inquire("ABC123", testCardConnect);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Response_Status, Is.EqualTo(ResponseStatus.Approved));
        }

        [Test]
        public async Task Inquire_ShouldReturnErrorResponse_OnFailure()
        {
            // Arrange
            var httpResponse = new HttpResponseMessage(HttpStatusCode.BadRequest);
            mockHttpClient.Setup(c => c.Client).Returns(new System.Net.Http.HttpClient());
            mockHttpClient.Setup(c => c.GetAsync(It.IsAny<string>()))
                          .ReturnsAsync(httpResponse);

            // Act
            var result = await cardConnect.Inquire("XYZ789", testCardConnect);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.ResponseStatus, Is.EqualTo("E"));
            Assert.That(result.Response_Code, Is.EqualTo("Error with Processor"));
        }

        //[Test]
        //public void Post_ShouldThrowException_OnHttpFailure()
        //{
        //    // Arrange
        //    mockHttpClient.Setup(c => c.Client).Throws(new HttpRequestException("Network error"));

        //    // Act & Assert
        //    var ex = Assert.ThrowsAsync<HttpRequestException>(async () =>
        //        await cardConnect.GetType()
        //            .GetMethod("Post", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
        //            .Invoke(cardConnect, new object[] { "{}", "/test", HttpMethod.Post, testCardConnect }) as Task<HttpResponseMessage>
        //    );

        //    Assert.That(ex.Message, Does.Contain("Network error"));
        //}

        [Test]
        public async Task Revenue_ShouldReturnError_WhenInquireFails()
        {
            // Arrange
            mockHttpClient.Setup(c => c.Client).Returns(new System.Net.Http.HttpClient());
            mockHttpClient.Setup(c => c.GetAsync(It.IsAny<string>()))
                          .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.BadRequest));

            // Act
            var result = await cardConnect.Revenue(100.00m, "FAIL123", testCardConnect);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.ResponseStatus, Is.EqualTo("E"));
        }

        [Test]
        public async Task Refund_ShouldReturnError_WhenAmountIsNull()
        {
            // Act
            var result = await cardConnect.Refund(null, "NULL123", testCardConnect);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Amount, Is.Null);
            Assert.That(result.ResponseStatus, Is.EqualTo("E"));
        }

        [Test]
        public async Task Void_ShouldReturnError_WhenInquireReturnsNull()
        {
            // Arrange
            mockHttpClient.Setup(c => c.Client).Returns(new System.Net.Http.HttpClient());
            mockHttpClient.Setup(c => c.GetAsync(It.IsAny<string>()))
                          .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.BadRequest));

            // Act
            var result = await cardConnect.Void(50.00m, "VOID123", testCardConnect);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.ResponseStatus, Is.EqualTo("E"));
        }
    }
}
