using BusinessObjectLayer;
using BusinessObjectLayer.Payment_Processor;
using Model;
using Moq;
using NSubstitute;
using NUnit.Framework;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjectLayerUnitTest.Payment_Processor.SnapPay
{
    [TestFixture]
    public class SnapPayTests
    {
        private Mock<IHttpClient> mockHttpClient;
        private Snap_Pay snapPayService;
        private Model.SnapPay testSnapPay;

        [SetUp]
        public void Setup()
        {
            mockHttpClient = new Mock<IHttpClient>();
            snapPayService = new Snap_Pay(mockHttpClient.Object);

            testSnapPay = new Model.SnapPay
            {
                Api_User = "user",
                Api_Password = "pass",
                Processor = "https://api.snap.com/",
                Account_Id = 123,
                Company_Code = "comp456",
                CurrencyCode = "USD",
                User_Id = "user789"
            };
        }

        [Test]
        public async Task Revenue_ShouldReturnSuccessResponse_WhenValid()
        {
            // Arrange
            var jsonResponse = Newtonsoft.Json.JsonConvert.SerializeObject(new Model.Credit_Card_Processor.SnapPay.Capture.Response()
            {
                Status= "A"
            });
            var httpResponse = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(jsonResponse, Encoding.UTF8, "application/json")
            };

            mockHttpClient.Setup(c => c.Client).Returns(new System.Net.Http.HttpClient());
            mockHttpClient.Setup(c => c.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>()))
                          .ReturnsAsync(httpResponse);

            // Act
            var result = await snapPayService.Revenue(100.00m, "TXN123", 1, "RETREF123", testSnapPay);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo("A"));
        }

        [Test]
        public async Task Refund_ShouldReturnError_WhenSnapPayIsNull()
        {
            // Act
            var result = await snapPayService.Refund(50.00m, "RETREF456", 2, null);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo("N"));
            Assert.That(result.Message, Is.EqualTo("Error with Processor"));
        }

        [Test]
        public async Task Void_ShouldReturnError_WhenSnapPayIsNull()
        {
            // Act
            var result = await snapPayService.Void(25.00m, "RETREF789", 3, null);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo("N"));
            Assert.That(result.Message, Is.EqualTo("Error with Processor"));
        }

        [Test]
        public async Task Void_ShouldReturnSuccess_WhenValid()
        {
            // Arrange
            var jsonResponse = "{\"Status\":\"Y\",\"Message\":\"Voided\"}";
            var httpResponse = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(jsonResponse, Encoding.UTF8, "application/json")
            };

            mockHttpClient.Setup(c => c.Client).Returns(new System.Net.Http.HttpClient());
            mockHttpClient.Setup(c => c.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>()))
                          .ReturnsAsync(httpResponse);

            // Act
            var result = await snapPayService.Void(10.00m, "RETREF999", 4, testSnapPay);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Status, Is.EqualTo("Y"));
        }

        [Test]
        public void Post_ShouldThrowException_OnHttpFailure()
        {
            // Arrange
            mockHttpClient.Setup(c => c.Client).Throws(new HttpRequestException("Connection failed"));

            // Act & Assert
            var ex = Assert.ThrowsAsync<HttpRequestException>(async () =>
            {
                var method = typeof(Snap_Pay).GetMethod("Post", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                await (Task<HttpResponseMessage>)method.Invoke(snapPayService, new object[] { "{}", "/fail", testSnapPay });
            });

            Assert.That(ex.Message, Does.Contain("Connection failed"));
        }
    }
}

