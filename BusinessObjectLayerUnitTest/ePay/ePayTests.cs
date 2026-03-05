using BusinessObjectLayer;
using BusinessObjectLayer.Security;
using DataAccessLayer;
using ePayServiceReference;
using Microsoft.Extensions.Logging;
using Model;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace BusinessObjectLayer.Tests
{
    [ExcludeFromCodeCoverage]
    [TestFixture]
    public class ePayTests
    {
        private Mock<DataAccessLayer.IePay> mockEpay;
        private Mock<DataAccessLayer.IConfiguration> mockConfiguration;
        private Mock<DataAccessLayer.IIotp_Transaction> mockIotpTransaction;
        private Mock<IUserToken> mockUserToken;
        private Mock<IePayServiceClientFactory> mockEpayServiceClient;
        private Mock<IePayServiceSoapClient> mockEpayServiceSoapClient;
        private Mock<ILogger<ePay>> mockLogger;
        private ePay ePayService;
        private Mock<IDelay> mockDelay;

        [SetUp]
        public void Setup()
        {
            mockEpay = new Mock<DataAccessLayer.IePay>();
            mockConfiguration = new Mock<DataAccessLayer.IConfiguration>();
            mockIotpTransaction = new Mock<IIotp_Transaction>();
            mockUserToken = new Mock<IUserToken>();
            mockEpayServiceClient = new Mock<IePayServiceClientFactory>();
            mockEpayServiceSoapClient = new Mock<IePayServiceSoapClient>();
            mockDelay = new Mock<IDelay>();
            mockLogger = new Mock<ILogger<ePay>>();
            ePayService = new ePay(mockEpay.Object, mockConfiguration.Object, mockIotpTransaction.Object, 
                mockUserToken.Object, mockEpayServiceClient.Object, mockDelay.Object, mockLogger.Object);
        }

        [Test]
        public async Task Process_Profile_ShouldReturnValidResult_WhenDataIsRetrieved()
        {
            // Arrange
            var ePayServiceUrl = new Model.Configuration() {
                Id = 1,
                Name="ePayURL",
                Value= "http://epayserviceurl"
            };
            var xmlData = new XmlDocument();
            xmlData.LoadXml("<root><TransId IOTPTransId='123'/><Status ProcessState='CompletedOk'/><Payment><Card Profile='profile1'/></Payment></root>");
            var userId = new Model.User { Id = 1 };

            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);
            mockConfiguration.Setup(c => c.ePay_Service_URL()).ReturnsAsync(ePayServiceUrl);
            mockEpayServiceSoapClient.Setup(c => c.RetrieveCachedDataAsync(It.IsAny<string>())).ReturnsAsync(() => xmlData.FirstChild);
            mockEpayServiceClient.Setup(c => c.CreateClient(It.IsAny<string>())).Returns(() => mockEpayServiceSoapClient.Object);
            mockIotpTransaction.Setup(t => t.By_Iotptrans_Id("123")).ReturnsAsync(new List<Model.Iotp_Transaction> { new Model.Iotp_Transaction() });

            // Act
            var result = await ePayService.Process_Profile("123");

            // Assert
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Object, Is.EqualTo("profile1"));
        }

        [Test]
        public async Task Process_Profile_ShouldReturnInvalidResult_WhenDataIsNotRetrieved()
        {
            // Arrange
            var userId = new Model.User { Id = 1 };
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);
            var ePayServiceUrl = new Model.Configuration()
            {
                Id = 1,
                Name = "ePayURL",
                Value = "http://epayserviceurl"
            };
            var xmlData = new XmlDocument();
            xmlData.LoadXml("<root><TransId IOTPTransId='123'/><Status ProcessState='CompletedOk'/><Payment><Card Profile='profile1'/></Payment></root>");
            mockConfiguration.Setup(c => c.ePay_Service_URL()).ReturnsAsync(ePayServiceUrl);
            mockEpayServiceSoapClient.Setup(c => c.RetrieveCachedDataAsync(It.IsAny<string>())).ReturnsAsync(() => xmlData.FirstChild);
            mockEpayServiceClient.Setup(c => c.CreateClient(It.IsAny<string>())).Returns(() => mockEpayServiceSoapClient.Object);
            mockIotpTransaction.Setup(t => t.By_Iotptrans_Id("123")).ReturnsAsync(new List<Model.Iotp_Transaction>());
            mockDelay.Setup(d => d.Wait(It.IsAny<int>())).Verifiable();

            // Act
            var result = await ePayService.Process_Profile("123");

            // Assert
            Assert.That(result.Valid, Is.False);
        }

        [Test]
        public async Task Process_Profile_ShouldReturnInvalidResult_WhenThrownException()
        {
            // Arrange
            var userId = new Model.User { Id = 1 };
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);
            var ePayServiceUrl = new Model.Configuration()
            {
                Id = 1,
                Name = "ePayURL",
                Value = "http://epayserviceurl"
            };
            var xmlData = new XmlDocument();
            xmlData.LoadXml("<root><TransId IOTPTransId='123'/><Status ProcessState='CompletedOk'/><Payment><Card Profile='profile1'/></Payment></root>");
            //mockConfiguration.Setup(c => c.ePay_Service_URL()).ReturnsAsync(ePayServiceUrl);
            mockConfiguration.Setup(c => c.ePay_Service_URL()).Throws(new Exception());
            mockEpayServiceSoapClient.Setup(c => c.RetrieveCachedDataAsync(It.IsAny<string>())).ReturnsAsync(() => xmlData);
            mockEpayServiceClient.Setup(c => c.CreateClient(It.IsAny<string>())).Returns(() => mockEpayServiceSoapClient.Object);

            // Act
            var result = await ePayService.Process_Profile("123");

            // Assert
            Assert.That(result.Valid, Is.False);
        }

        [Test]
        public async Task Process_Profile_ShouldReturnInvalidResult_WhenServiceFails()
        {
            // Arrange
            var userId = new Model.User { Id = 1 };
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);
            var ePayServiceUrl = new Model.Configuration()
            {
                Id = 1,
                Name = "ePayURL",
                Value = "http://epayserviceurl"
            };
            var xmlData = new XmlDocument();
            xmlData.LoadXml("<root><TransId IOTPTransId='123'/><Status ProcessState='CompletedOk'/><Payment><Card Profile='profile1'/></Payment></root>");
            mockConfiguration.Setup(c => c.ePay_Service_URL()).ReturnsAsync(ePayServiceUrl);
            mockEpayServiceSoapClient.Setup(c => c.RetrieveCachedDataAsync(It.IsAny<string>())).ReturnsAsync(() => null);
            mockEpayServiceClient.Setup(c => c.CreateClient(It.IsAny<string>())).Returns(() => mockEpayServiceSoapClient.Object);

            // Act
            var result = await ePayService.Process_Profile("123");

            // Assert
            Assert.That(result.Valid, Is.False);
        }

        [Test]
        public async Task Process_Profile_ShouldReturnInvalidResult_WhenUserTokenIsNull()
        {
            // Arrange
            var userId = new Model.User { Id = 1 };
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(()=> null);

            var xmlData = new XmlDocument();
            xmlData.LoadXml("<root><TransId IOTPTransId='123'/><Status ProcessState='CompletedOk'/><Payment><Card Profile='profile1'/></Payment></root>");
            mockConfiguration.Setup(c => c.ePay_Service_URL()).ReturnsAsync(() => null);
            mockEpayServiceSoapClient.Setup(c => c.RetrieveCachedDataAsync(It.IsAny<string>())).ReturnsAsync(() => null);
            mockEpayServiceClient.Setup(c => c.CreateClient(It.IsAny<string>())).Returns(() => mockEpayServiceSoapClient.Object);

            // Act
            var result = await ePayService.Process_Profile("123");

            // Assert
            Assert.That(result.Valid, Is.False);
        }

        [Test]
        public async Task Process_Profile_ShouldReturnInvalidResult_WhenePayURLNotConfigured()
        {
            // Arrange
            var userId = new Model.User { Id = 1 };
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);

            var xmlData = new XmlDocument();
            xmlData.LoadXml("<root><TransId IOTPTransId='123'/><Status ProcessState='CompletedOk'/><Payment><Card Profile='profile1'/></Payment></root>");
            mockConfiguration.Setup(c => c.ePay_Service_URL()).ReturnsAsync(() => null);
            mockEpayServiceSoapClient.Setup(c => c.RetrieveCachedDataAsync(It.IsAny<string>())).ReturnsAsync(() => null);
            mockEpayServiceClient.Setup(c => c.CreateClient(It.IsAny<string>())).Returns(() => mockEpayServiceSoapClient.Object);

            // Act
            var result = await ePayService.Process_Profile("123");

            // Assert
            Assert.That(result.Valid, Is.False);
        }

        [Test]
        public async Task Process_Profile_ShouldReturnInvalidResult_WhenePayDocReturnsBad()
        {
            // Arrange
            var userId = new Model.User { Id = 1 };
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);
            
            var ePayServiceUrl = new Model.Configuration()
            {
                Id = 1,
                Name = "ePayURL",
                Value = "http://epayserviceurl"
            };
            var xmlData = new XmlDocument();
            xmlData.LoadXml("<root></root>");
            mockConfiguration.Setup(c => c.ePay_Service_URL()).ReturnsAsync(ePayServiceUrl);
            mockEpayServiceSoapClient.Setup(c => c.RetrieveCachedDataAsync(It.IsAny<string>())).ReturnsAsync(() => xmlData);
            mockEpayServiceClient.Setup(c => c.CreateClient(It.IsAny<string>())).Returns(() => mockEpayServiceSoapClient.Object);

            // Act
            var result = await ePayService.Process_Profile("123");

            // Assert
            Assert.That(result.Valid, Is.False);
        }

        [Test]
        public async Task Generate_ePay_Link_ShouldReturnValidResult_WhenProfilePaymentIsValid()
        {
            // Arrange
            var profilePayment = new Profile_Payment
            {
                Return_Page = "http://returnpage",
                Page = "http://page",
                Profile_Id = "profile1",
                Merchants_Terminals = new List<Model.Profile_Payment_Merchant_Terminal>
                {
                    new Profile_Payment_Merchant_Terminal { MID = "MID1" }
                }
            };

            var xmlData = new XmlDocument();
            xmlData.LoadXml("<root><TransId IOTPTransId='123'/><Status ProcessState='CompletedOk'/><Payment><Card Profile='profile1'/></Payment></root>");

            var ePayGenerate = new Model.ePay { Epay_Document = "<root><XMLPayment><ePayOptions/><Agency/></XMLPayment></root>" };
            var ePayServiceUrl = new Model.Configuration()
            {
                Id = 1,
                Name = "ePayURL",
                Value = "http://epayserviceurl"
            };
            var ePayRedirect = new Model.Configuration()
            {
                Id = 1,
                Name = "ePayURL",
                Value = "http://epayredirect/"
            };
            var xmlResult = "<root><Validation Status='Valid' UID='UID123'/></root>";

            mockEpay.Setup(ep => ep.Generate(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(ePayGenerate);
            mockConfiguration.Setup(c => c.ePay_Service_URL()).ReturnsAsync(ePayServiceUrl);
            mockConfiguration.Setup(c => c.ePay_Redirect()).ReturnsAsync(ePayRedirect);

            mockEpayServiceSoapClient.Setup(c => c.XMLPaymentAsync(It.IsAny<string>())).ReturnsAsync(() => xmlResult);
            mockEpayServiceClient.Setup(c => c.CreateClient(It.IsAny<string>())).Returns(() => mockEpayServiceSoapClient.Object);

            // Act
            var result = await ePayService.Generate_ePay_Link(profilePayment);

            // Assert
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Object, Is.EqualTo("http://epayredirect/UID123"));
        }

        [Test]
        public async Task Generate_ePay_Link_ShouldReturnInvalidResult_WhenProfilePaymentIsInvalid()
        {
            var xmlData = new XmlDocument();
            xmlData.LoadXml("<root><TransId IOTPTransId='123'/><Status ProcessState='CompletedOk'/><Payment><Card Profile='profile1'/></Payment></root>");

            // Arrange
            var profilePayment = new Profile_Payment
            {
                Return_Page = "http://returnpage",
                Page = "http://page",
                Profile_Id = "profile1",
                Merchants_Terminals = new List<Model.Profile_Payment_Merchant_Terminal>
                {
                    new Model.Profile_Payment_Merchant_Terminal { MID = "MID1" }
                }
            };

            var ePayGenerate = new Model.ePay { Epay_Document = "<root><XMLPayment><ePayOptions/><Agency/></XMLPayment></root>" };
            var ePayServiceUrl = new Model.Configuration()
            {
                Id = 1,
                Name = "ePayURL",
                Value = "http://epayserviceurl"
            };
            var ePayRedirect = new Model.Configuration()
            {
                Id = 1,
                Name = "ePayURL",
                Value = "http://epayredirect/"
            };
            var xmlResult = "<root><Validation Status='Invalid' UID='UID123'/></root>";

            mockEpay.Setup(ep => ep.Generate(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(ePayGenerate);
            mockConfiguration.Setup(c => c.ePay_Service_URL()).ReturnsAsync(ePayServiceUrl);
            mockConfiguration.Setup(c => c.ePay_Redirect()).ReturnsAsync(ePayRedirect);

            mockEpayServiceSoapClient.Setup(c => c.XMLPaymentAsync(It.IsAny<string>())).ReturnsAsync(() => xmlResult);
            mockEpayServiceClient.Setup(c => c.CreateClient(It.IsAny<string>())).Returns(() => mockEpayServiceSoapClient.Object);

            // Act
            var result = await ePayService.Generate_ePay_Link(profilePayment);

            // Assert
            Assert.That(result.Valid, Is.False);
        }

        [Test]
        public async Task Generate_ePay_Link_ShouldReturnInvalidResult_WhenePayServiceUrlIsNotConfigured()
        {
            var xmlData = new XmlDocument();
            xmlData.LoadXml("<root><TransId IOTPTransId='123'/><Status ProcessState='CompletedOk'/><Payment><Card Profile='profile1'/></Payment></root>");

            // Arrange
            var profilePayment = new Profile_Payment
            {
                Return_Page = "http://returnpage",
                Page = "http://page",
                Profile_Id = "profile1",
                Merchants_Terminals = new List<Model.Profile_Payment_Merchant_Terminal>
                {
                    new Model.Profile_Payment_Merchant_Terminal { MID = "MID1" }
                }
            };

            var ePayGenerate = new Model.ePay { Epay_Document = "<root><XMLPayment><ePayOptions/><Agency/></XMLPayment></root>" };
            var ePayServiceUrl = new Model.Configuration()
            {
                Id = 1,
                Name = "ePayURL",
                Value = "http://epayserviceurl"
            };
            var ePayRedirect = new Model.Configuration()
            {
                Id = 1,
                Name = "ePayURL",
                Value = "http://epayredirect/"
            };
            var xmlResult = "<root><Validation Status='Invalid' UID='UID123'/></root>";

            mockEpay.Setup(ep => ep.Generate(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(ePayGenerate);
            mockConfiguration.Setup(c => c.ePay_Service_URL()).ReturnsAsync(() => null);
            mockConfiguration.Setup(c => c.ePay_Redirect()).ReturnsAsync(ePayRedirect);

            mockEpayServiceSoapClient.Setup(c => c.XMLPaymentAsync(It.IsAny<string>())).ReturnsAsync(() => xmlResult);
            mockEpayServiceClient.Setup(c => c.CreateClient(It.IsAny<string>())).Returns(() => mockEpayServiceSoapClient.Object);

            // Act
            var result = await ePayService.Generate_ePay_Link(profilePayment);

            // Assert
            Assert.That(result.Valid, Is.False);
        }

        [Test]
        public async Task Generate_ePay_Link_ShouldReturnInvalidResult_WhenePayDocumentIsNotConfigured()
        {
            var xmlData = new XmlDocument();
            xmlData.LoadXml("<root><TransId IOTPTransId='123'/><Status ProcessState='CompletedOk'/><Payment><Card Profile='profile1'/></Payment></root>");

            // Arrange
            var profilePayment = new Profile_Payment
            {
                Return_Page = "http://returnpage",
                Page = "http://page",
                Profile_Id = "profile1",
                Merchants_Terminals = new List<Model.Profile_Payment_Merchant_Terminal>
                {
                    new Model.Profile_Payment_Merchant_Terminal { MID = "MID1" }
                }
            };

            var ePayGenerate = new Model.ePay { Epay_Document = null };
            var ePayServiceUrl = new Model.Configuration()
            {
                Id = 1,
                Name = "ePayURL",
                Value = "http://epayserviceurl"
            };
            var ePayRedirect = new Model.Configuration()
            {
                Id = 1,
                Name = "ePayURL",
                Value = "http://epayredirect/"
            };
            var xmlResult = "<root><Validation Status='Invalid' UID='UID123'/></root>";

            mockEpay.Setup(ep => ep.Generate(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(ePayGenerate);
            mockConfiguration.Setup(c => c.ePay_Service_URL()).ReturnsAsync(ePayServiceUrl);
            mockConfiguration.Setup(c => c.ePay_Redirect()).ReturnsAsync(ePayRedirect);

            mockEpayServiceSoapClient.Setup(c => c.XMLPaymentAsync(It.IsAny<string>())).ReturnsAsync(() => xmlResult);
            mockEpayServiceClient.Setup(c => c.CreateClient(It.IsAny<string>())).Returns(() => mockEpayServiceSoapClient.Object);

            // Act
            var result = await ePayService.Generate_ePay_Link(profilePayment);

            // Assert
            Assert.That(result.Valid, Is.False);
        }


        [Test]
        public async Task Generate_ePay_Link_ShouldReturnInvalidResult_WhenErrorOccures()
        {
            // Arrange
            var profilePayment = new Profile_Payment
            {
                Return_Page = "http://returnpage",
                Page = "http://page",
                Profile_Id = "profile1",
                Merchants_Terminals = new List<Model.Profile_Payment_Merchant_Terminal>
                {
                    new Profile_Payment_Merchant_Terminal { MID = "MID1" }
                }
            };

            var xmlData = new XmlDocument();
            xmlData.LoadXml("<root><TransId IOTPTransId='123'/><Status ProcessState='CompletedOk'/><Payment><Card Profile='profile1'/></Payment></root>");

            var ePayGenerate = new Model.ePay { Epay_Document = "<root><XMLPayment><ePayOptions/><Agency/></XMLPayment></root>" };
            var ePayServiceUrl = new Model.Configuration()
            {
                Id = 1,
                Name = "ePayURL",
                Value = "http://epayserviceurl"
            };
            var ePayRedirect = new Model.Configuration()
            {
                Id = 1,
                Name = "ePayURL",
                Value = "http://epayredirect/"
            };
            var xmlResult = "<root><Validation Status='Valid' UID='UID123'/></root>";

            mockEpay.Setup(ep => ep.Generate(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ThrowsAsync(new Exception());
            mockConfiguration.Setup(c => c.ePay_Service_URL()).ReturnsAsync(ePayServiceUrl);
            mockConfiguration.Setup(c => c.ePay_Redirect()).ReturnsAsync(ePayRedirect);

            mockEpayServiceSoapClient.Setup(c => c.XMLPaymentAsync(It.IsAny<string>())).ReturnsAsync(() => xmlResult);
            mockEpayServiceClient.Setup(c => c.CreateClient(It.IsAny<string>())).Returns(() => mockEpayServiceSoapClient.Object);

            // Act
            var result = await ePayService.Generate_ePay_Link(profilePayment);

            // Assert
            Assert.That(result.Valid, Is.False);
        }

    }
}
