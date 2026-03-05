//using NUnit.Framework;
//using Moq;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;
//using BusinessObjectLayer;
//using Model.TerminalDevice;
//using Model.TerminalDevice.Processor;

//namespace BusinessObjectLayer.Tests
//{
//    [TestFixture]
//    public class TerminalDeviceTests
//    {
//        private Mock<TerminalDeviceLayer.IDevice> _mockDevice;
//        private TerminalDeviceLayer.Device _terminalDevice;
//        /*
//                private readonly ILogger<Device> logger; // Add logger
//        // Add a reference to the interface
//        private readonly IUserToken userToken;
//        private readonly IAccount_Type accountType;
//         */

//        [SetUp]
//        public void Setup()
//        {
//            _mockDevice = new Mock<TerminalDeviceLayer.IDevice>();
//            _terminalDevice = new Device(
                
//                ,_mockDevice.Object);
//        }

//        [Test]
//        public void Configure_CardConnect_ShouldCallDeviceConfigure()
//        {
//            // Arrange
//            var cardConnect = new Model.TerminalDevice.Processor.CardConnect
//            {
//                authorization = "auth123",
//                baseURL = "https://api.cardconnect.com",
//                merchantId = "merchant789"
//            };

//            // Act
//            _terminalDevice.Configure(cardConnect);

//            // Assert
//            _mockDevice.Verify(d => d.Configure(It.Is<TerminalDeviceLayer.Model.Processor.CardConnect>(
//                c => c.authorization == "auth123" &&
//                     c.baseURL == "https://api.cardconnect.com" &&
//                     c.merchantId == "merchant789"
//            )), Times.Once);

//            Assert.That(() => _mockDevice.Object.Configure(It.IsAny<TerminalDeviceLayer.Model.Processor.CardConnect>()), Throws.Nothing);
//        }

//        [Test]
//        public void Configure_SnapPay_ShouldCallDeviceConfigure()
//        {
//            // Arrange
//            var snapPay = new Model.TerminalDevice.Processor.SnapPay
//            {
//                accountId = "account456",
//                authorization = "auth789",
//                baseURL = "https://api.snappay.com",
//                merchantId = "merchant999"
//            };

//            // Act
//            _terminalDevice.Configure(snapPay);

//            // Assert
//            _mockDevice.Verify(d => d.Configure(It.Is<TerminalDeviceLayer.Model.Processor.SnapPay>(
//                s => s.accountId == "account456" &&
//                     s.authorization == "auth789" &&
//                     s.baseURL == "https://api.snappay.com" &&
//                     s.merchantId == "merchant999"
//            )), Times.Once);

//            Assert.That(() => _mockDevice.Object.Configure(It.IsAny<TerminalDeviceLayer.Model.Processor.SnapPay>()), Throws.Nothing);
//        }

//        [Test]
//        public async Task Terminals_ShouldReturnExpectedResponse()
//        {
//            // Arrange
//            var mockResponse = new TerminalDeviceLayer.Model.TerminalList.Response
//            {
//                Terminal = new List<string> { "Terminal1", "Terminal2" }
//            };
//            _mockDevice.Setup(d => d.Terminals()).ReturnsAsync(mockResponse);

//            // Act
//            var result = await _terminalDevice.Terminals();

//            // Assert
//            Assert.That(result, Is.Not.Null);
//            Assert.That(result.Terminal, Is.Not.Empty);
//            Assert.That(result.Terminal.Count, Is.EqualTo(2));
//            Assert.That(result.Terminal, Is.EquivalentTo(new List<string> { "Terminal1", "Terminal2" }));
//        }

//        [Test]
//        public async Task Terminals_WhenDeviceReturnsNull_ShouldReturnNull()
//        {
//            // Arrange
//            _mockDevice.Setup(d => d.Terminals()).ReturnsAsync((TerminalDeviceLayer.Model.TerminalList.Response?)null);

//            // Act
//            var result = await _terminalDevice.Terminals();

//            // Assert
//            Assert.That(result, Is.Null);
//        }
//    }
//}
