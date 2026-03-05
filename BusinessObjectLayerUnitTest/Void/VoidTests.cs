using NUnit.Framework;
using Moq;
using System.Threading.Tasks;
using Model;
using BusinessObjectLayer;
using Microsoft.Extensions.Options;
using System.Xml.Linq;
using System.Net.Http;
using System.Text;
using DataAccessLayer;
using Moq.Protected;
using Microsoft.Extensions.Logging;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class VoidTests
    {
        private Mock<IOptions<Egov_Configuration>> _mockEgovConfiguration;
        private Mock<IIotp_Trans_Id_Generation> _mockIotpTransIdGeneration;
        private Mock<IHttpClient> _mockHttpClient;
        private Mock<BusinessObjectLayer.Security.IUserToken> _mockUserToken;
        private Mock<DataAccessLayer.IUser> _mockUser;
        private Mock<DataAccessLayer.IIotp_Transaction_Comments> _mockIotpTransactionComments;
        private Mock<DataAccessLayer.IImport> _mockImport;
        private Mock<DataAccessLayer.IContact> _mockContact;
        private Void _void;
        private Mock<ILogger<BusinessObjectLayer.Void>> _mockLogger;

        [SetUp]
        public void Setup()
        {
            _mockEgovConfiguration = new Mock<IOptions<Egov_Configuration>>();
            _mockIotpTransIdGeneration = new Mock<IIotp_Trans_Id_Generation>();
            _mockHttpClient = new Mock<IHttpClient>();
            _mockUserToken = new Mock<BusinessObjectLayer.Security.IUserToken>();
            _mockUser = new Mock<DataAccessLayer.IUser>();
            _mockIotpTransactionComments = new Mock<DataAccessLayer.IIotp_Transaction_Comments>();
            _mockImport = new Mock<DataAccessLayer.IImport>();
            _mockContact = new Mock<DataAccessLayer.IContact>();
            _mockLogger = new Mock<ILogger<Void>>();

            _void = new Void(
                _mockEgovConfiguration.Object,
                _mockIotpTransIdGeneration.Object,
                _mockHttpClient.Object,
                _mockUserToken.Object,
                _mockUser.Object,
                _mockIotpTransactionComments.Object,
                _mockImport.Object,
                _mockContact.Object,
                _mockLogger.Object
            );

            var eGovConfiguration = new Model.Egov_Configuration();
            eGovConfiguration.Processor = "https://egovdev.wvsto.com/egov/iotp";
            eGovConfiguration.Type = "XML";
            eGovConfiguration.XML = new Model.XML_Configuration();
            eGovConfiguration.XML.Payment = "C:\\eGovWeb\\XMLDocs\\Payment.xml";
            eGovConfiguration.XML.PullOff = "C:\\eGovWeb\\XMLDocs\\PullOff.xml";
            eGovConfiguration.XML.Refund = "C:\\eGovWeb\\XMLDocs\\Refund.xml";
            eGovConfiguration.XML.RefundCancel = "C:\\eGovWeb\\XMLDocs\\RefundCancel.xml";
            eGovConfiguration.XML.RefundNoBank = "C:\\eGovWeb\\XMLDocs\\RefundNoBank.xml";
            eGovConfiguration.XML.Return = "C:\\eGovWeb\\XMLDocs\\Return.xml";
            eGovConfiguration.XML.Store = "C:\\eGovWeb\\XMLDocs\\Store.xml";
            eGovConfiguration.XML.Unstore = "C:\\eGovWeb\\XMLDocs\\Unstore.xml";
            eGovConfiguration.XML.Void = "C:\\eGovWeb\\XMLDocs\\Void.xml";
            eGovConfiguration.XML.VoidCancel = "C:\\eGovWeb\\XMLDocs\\VoidCancel.xml";
            eGovConfiguration.XML.VoidNoBank = "C:\\eGovWeb\\XMLDocs\\VoidNoBank.xml";
            eGovConfiguration.XML.VoidReturn = "C:\\eGovWeb\\XMLDocs\\VoidReturn.xml";
            _mockEgovConfiguration.Setup(e => e.Value).Returns(eGovConfiguration);
        }

        [Test]
        public async Task Process_WithValidXmlRequest_ReturnsVoidResponse()
        {
            // Arrange
            var request = new VoidRequest
            {
                Iotptrans_Id = "12345",
                Comments = ""
            };

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Void(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<VoidRespBlk><Status StatusType=\"Void\" ProcessState=\"Success\" CompletionCode=\"000\" StatusDesc=\"Success\" /></VoidRespBlk>");

            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });


            // Act
            var result = await _void.Process(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusType, Is.EqualTo("Void"));
            Assert.That(result.ProcessState, Is.EqualTo("Success"));
        }

        [Test]
        public async Task Process_WithValidXmlRequestPullOff_ReturnsVoidResponse()
        {
            // Arrange
            var request = new VoidRequest
            {
                Iotptrans_Id = "12345",
                Comments = "",
                PullOff = true
            };

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Void(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<VoidRespBlk><Status StatusType=\"Void\" ProcessState=\"Success\" CompletionCode=\"000\" StatusDesc=\"Success\" /></VoidRespBlk>");
            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _void.Process(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusType, Is.EqualTo("Void"));
            Assert.That(result.ProcessState, Is.EqualTo("Success"));
        }


        [Test]
        public async Task Process_WithValidXmlRequestReturn_ReturnsVoidResponse()
        {
            // Arrange
            var request = new VoidRequest
            {
                Iotptrans_Id = "12345",
                Comments = "",
                Return = true
            };

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Void(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<VoidRespBlk><Status StatusType=\"Void\" ProcessState=\"Success\" CompletionCode=\"000\" StatusDesc=\"Success\" /></VoidRespBlk>");
            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _void.Process(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusType, Is.EqualTo("Void"));
            Assert.That(result.ProcessState, Is.EqualTo("Success"));
        }


        [Test]
        public async Task Process_WithValidXmlRequestPreventBankTransmit_ReturnsVoidResponse()
        {
            // Arrange
            var request = new VoidRequest
            {
                Iotptrans_Id = "12345",
                Comments = "",
                PreventBankTransmit = true
            };

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Void(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<VoidRespBlk><Status StatusType=\"Void\" ProcessState=\"Success\" CompletionCode=\"000\" StatusDesc=\"Success\" /></VoidRespBlk>");
            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _void.Process(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusType, Is.EqualTo("Void"));
            Assert.That(result.ProcessState, Is.EqualTo("Success"));
        }

        [Test]
        public async Task Cancel_WithValidXmlRequest_ReturnsVoidResponse()
        {
            // Arrange
            var request = new VoidCancelRequest
            {
                Iotptrans_Id = "12345",
                Comments = "Test Comments"
            };

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Void(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });
            _mockIotpTransactionComments.Setup(x => x.Save(It.IsAny<Model.Iotp_Transaction_Comments>())).ReturnsAsync(new Model.Iotp_Transaction_Comments());

            var responseXml = XDocument.Parse("<VoidCancelRespBlk><Status StatusType=\"Void\" ProcessState=\"Success\" CompletionCode=\"000\" StatusDesc=\"Success\" /></VoidCancelRespBlk>");
            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _void.Cancel(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusType, Is.EqualTo("Void"));
            Assert.That(result.ProcessState, Is.EqualTo("Success"));
        }

        [Test]
        public async Task Process_WithInvalidXmlRequest_ReturnsFailedResponse()
        {
            // Arrange
            var request = new VoidRequest
            {
                Iotptrans_Id = "12345"
            };

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Void(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<VoidRespBlk><Status StatusType=\"Void\" ProcessState=\"Failed\" CompletionCode=\"999\" StatusDesc=\"Failure\" /></VoidRespBlk>");
            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _void.Process(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusType, Is.EqualTo("Void"));
            Assert.That(result.ProcessState, Is.EqualTo("Failed"));
        }

        [Test]
        public async Task Cancel_WithInvalidXmlRequest_ReturnsFailedResponse()
        {
            // Arrange
            var request = new VoidCancelRequest
            {
                Iotptrans_Id = "12345"
            };

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Void(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<VoidCancelRespBlk><Status StatusType=\"Void\" ProcessState=\"Failed\" CompletionCode=\"999\" StatusDesc=\"Failure\" /></VoidCancelRespBlk>");
            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _void.Cancel(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusType, Is.EqualTo("Void"));
            Assert.That(result.ProcessState, Is.EqualTo("Failed"));
        }


        [Test]
        public async Task Cancel_WithInvalidXmlRequest_ReturnsNoStatusResponse()
        {
            // Arrange
            var request = new VoidCancelRequest
            {
                Iotptrans_Id = "12345"
            };

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Void(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<VoidCancelRespBlk></VoidCancelRespBlk>");
            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _void.Cancel(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusType, Is.EqualTo("Void"));
            Assert.That(result.ProcessState, Is.EqualTo("Failed"));
        }


        [Test]
        public async Task Process_WithInvalidXmlRequest_ReturnsNoStatusResponse()
        {
            // Arrange
            var request = new VoidRequest
            {
                Iotptrans_Id = "12345"
            };

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Void(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<VoidRespBlk></VoidRespBlk>");
            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _void.Process(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusType, Is.EqualTo("Void"));
            Assert.That(result.ProcessState, Is.EqualTo("Failed"));
        }

        [Test]
        public async Task Process_WithInvalidConfiguration_ReturnNull()
        {
            // Arrange
            var request = new VoidRequest
            {
                Iotptrans_Id = "12345"
            };

            var eGovConfiguration = new Model.Egov_Configuration();
            eGovConfiguration.Processor = "https://egovdev.wvsto.com/egov/iotp";
            eGovConfiguration.Type = "JSON";
            eGovConfiguration.XML = new Model.XML_Configuration();
            eGovConfiguration.XML.Payment = "C:\\eGovWeb\\XMLDocs\\Payment.xml";
            eGovConfiguration.XML.PullOff = "C:\\eGovWeb\\XMLDocs\\PullOff.xml";
            eGovConfiguration.XML.Refund = "C:\\eGovWeb\\XMLDocs\\Refund.xml";
            eGovConfiguration.XML.RefundCancel = "C:\\eGovWeb\\XMLDocs\\RefundCancel.xml";
            eGovConfiguration.XML.RefundNoBank = "C:\\eGovWeb\\XMLDocs\\RefundNoBank.xml";
            eGovConfiguration.XML.Return = "C:\\eGovWeb\\XMLDocs\\Return.xml";
            eGovConfiguration.XML.Store = "C:\\eGovWeb\\XMLDocs\\Store.xml";
            eGovConfiguration.XML.Unstore = "C:\\eGovWeb\\XMLDocs\\Unstore.xml";
            eGovConfiguration.XML.Void = "C:\\eGovWeb\\XMLDocs\\Void.xml";
            eGovConfiguration.XML.VoidCancel = "C:\\eGovWeb\\XMLDocs\\VoidCancel.xml";
            eGovConfiguration.XML.VoidNoBank = "C:\\eGovWeb\\XMLDocs\\VoidNoBank.xml";
            eGovConfiguration.XML.VoidReturn = "C:\\eGovWeb\\XMLDocs\\VoidReturn.xml";
            _mockEgovConfiguration.Setup(e => e.Value).Returns(eGovConfiguration);

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Void(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<VoidRespBlk></VoidRespBlk>");
            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _void.Process(request);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task Cancel_WithInvalidConfiguration_ReturnNull()
        {
            // Arrange
            var request = new VoidCancelRequest
            {
                Iotptrans_Id = "12345"
            };

            var eGovConfiguration = new Model.Egov_Configuration();
            eGovConfiguration.Processor = "https://egovdev.wvsto.com/egov/iotp";
            eGovConfiguration.Type = "JSON";
            eGovConfiguration.XML = new Model.XML_Configuration();
            eGovConfiguration.XML.Payment = "C:\\eGovWeb\\XMLDocs\\Payment.xml";
            eGovConfiguration.XML.PullOff = "C:\\eGovWeb\\XMLDocs\\PullOff.xml";
            eGovConfiguration.XML.Refund = "C:\\eGovWeb\\XMLDocs\\Refund.xml";
            eGovConfiguration.XML.RefundCancel = "C:\\eGovWeb\\XMLDocs\\RefundCancel.xml";
            eGovConfiguration.XML.RefundNoBank = "C:\\eGovWeb\\XMLDocs\\RefundNoBank.xml";
            eGovConfiguration.XML.Return = "C:\\eGovWeb\\XMLDocs\\Return.xml";
            eGovConfiguration.XML.Store = "C:\\eGovWeb\\XMLDocs\\Store.xml";
            eGovConfiguration.XML.Unstore = "C:\\eGovWeb\\XMLDocs\\Unstore.xml";
            eGovConfiguration.XML.Void = "C:\\eGovWeb\\XMLDocs\\Void.xml";
            eGovConfiguration.XML.VoidCancel = "C:\\eGovWeb\\XMLDocs\\VoidCancel.xml";
            eGovConfiguration.XML.VoidNoBank = "C:\\eGovWeb\\XMLDocs\\VoidNoBank.xml";
            eGovConfiguration.XML.VoidReturn = "C:\\eGovWeb\\XMLDocs\\VoidReturn.xml";
            _mockEgovConfiguration.Setup(e => e.Value).Returns(eGovConfiguration);

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Void(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<VoidRespBlk></VoidRespBlk>");
            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _void.Cancel(request);

            // Assert
            Assert.That(result, Is.Null);
        }


        [Test]
        public async Task Cancel_WithNoUser_ReturnNull()
        {
            // Arrange
            var request = new VoidCancelRequest
            {
                Iotptrans_Id = "12345"
            };

            var eGovConfiguration = new Model.Egov_Configuration();
            eGovConfiguration.Processor = "https://egovdev.wvsto.com/egov/iotp";
            eGovConfiguration.Type = "XML";
            eGovConfiguration.XML = new Model.XML_Configuration();
            eGovConfiguration.XML.Payment = "C:\\eGovWeb\\XMLDocs\\Payment.xml";
            eGovConfiguration.XML.PullOff = "C:\\eGovWeb\\XMLDocs\\PullOff.xml";
            eGovConfiguration.XML.Refund = "C:\\eGovWeb\\XMLDocs\\Refund.xml";
            eGovConfiguration.XML.RefundCancel = "C:\\eGovWeb\\XMLDocs\\RefundCancel.xml";
            eGovConfiguration.XML.RefundNoBank = "C:\\eGovWeb\\XMLDocs\\RefundNoBank.xml";
            eGovConfiguration.XML.Return = "C:\\eGovWeb\\XMLDocs\\Return.xml";
            eGovConfiguration.XML.Store = "C:\\eGovWeb\\XMLDocs\\Store.xml";
            eGovConfiguration.XML.Unstore = "C:\\eGovWeb\\XMLDocs\\Unstore.xml";
            eGovConfiguration.XML.Void = "C:\\eGovWeb\\XMLDocs\\Void.xml";
            eGovConfiguration.XML.VoidCancel = "C:\\eGovWeb\\XMLDocs\\VoidCancel.xml";
            eGovConfiguration.XML.VoidNoBank = "C:\\eGovWeb\\XMLDocs\\VoidNoBank.xml";
            eGovConfiguration.XML.VoidReturn = "C:\\eGovWeb\\XMLDocs\\VoidReturn.xml";
            _mockEgovConfiguration.Setup(e => e.Value).Returns(eGovConfiguration);

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(() => null);
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Void(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<VoidRespBlk></VoidRespBlk>");
            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _void.Cancel(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusType, Is.EqualTo("Void"));
            Assert.That(result.ProcessState, Is.EqualTo("Failed"));
        }


        [Test]
        public async Task Cancel_WithNoXMLconfigured_ReturnNull()
        {
            // Arrange
            var request = new VoidCancelRequest
            {
                Iotptrans_Id = "12345"
            };

            var eGovConfiguration = new Model.Egov_Configuration();
            eGovConfiguration.Processor = "https://egovdev.wvsto.com/egov/iotp";
            eGovConfiguration.Type = "XML";
            eGovConfiguration.XML = new Model.XML_Configuration();
            eGovConfiguration.XML.Payment = "C:\\eGovWeb\\XMLDocs\\Payment.xml";
            eGovConfiguration.XML.PullOff = "C:\\eGovWeb\\XMLDocs\\PullOff.xml";
            eGovConfiguration.XML.Refund = "C:\\eGovWeb\\XMLDocs\\Refund.xml";
            eGovConfiguration.XML.RefundCancel = "C:\\eGovWeb\\XMLDocs\\RefundCancel.xml";
            eGovConfiguration.XML.RefundNoBank = "C:\\eGovWeb\\XMLDocs\\RefundNoBank.xml";
            eGovConfiguration.XML.Return = "C:\\eGovWeb\\XMLDocs\\Return.xml";
            eGovConfiguration.XML.Store = "C:\\eGovWeb\\XMLDocs\\Store.xml";
            eGovConfiguration.XML.Unstore = "C:\\eGovWeb\\XMLDocs\\Unstore.xml";
            eGovConfiguration.XML.Void = "C:\\eGovWeb\\XMLDocs\\Void.xml";
            eGovConfiguration.XML.VoidCancel = null;
            eGovConfiguration.XML.VoidNoBank = "C:\\eGovWeb\\XMLDocs\\VoidNoBank.xml";
            eGovConfiguration.XML.VoidReturn = "C:\\eGovWeb\\XMLDocs\\VoidReturn.xml";
            _mockEgovConfiguration.Setup(e => e.Value).Returns(eGovConfiguration);

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Void(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<VoidRespBlk></VoidRespBlk>");
            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _void.Cancel(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusType, Is.EqualTo("Void"));
            Assert.That(result.ProcessState, Is.EqualTo("Failed"));
        }

        [Test]
        public async Task Process_WithNoUser_ReturnNull()
        {
            // Arrange
            var request = new VoidRequest
            {
                Iotptrans_Id = "12345",
                Comments = ""
            };

            var eGovConfiguration = new Model.Egov_Configuration();
            eGovConfiguration.Processor = "https://egovdev.wvsto.com/egov/iotp";
            eGovConfiguration.XML = new Model.XML_Configuration();
            eGovConfiguration.XML.Payment = "C:\\eGovWeb\\XMLDocs\\Payment.xml";
            eGovConfiguration.XML.PullOff = "C:\\eGovWeb\\XMLDocs\\PullOff.xml";
            eGovConfiguration.XML.Refund = "C:\\eGovWeb\\XMLDocs\\Refund.xml";
            eGovConfiguration.XML.RefundCancel = "C:\\eGovWeb\\XMLDocs\\RefundCancel.xml";
            eGovConfiguration.XML.RefundNoBank = "C:\\eGovWeb\\XMLDocs\\RefundNoBank.xml";
            eGovConfiguration.XML.Return = "C:\\eGovWeb\\XMLDocs\\Return.xml";
            eGovConfiguration.XML.Store = "C:\\eGovWeb\\XMLDocs\\Store.xml";
            eGovConfiguration.XML.Unstore = "C:\\eGovWeb\\XMLDocs\\Unstore.xml";
            eGovConfiguration.XML.Void = "C:\\eGovWeb\\XMLDocs\\Void.xml";
            eGovConfiguration.XML.VoidCancel = null;
            eGovConfiguration.XML.VoidNoBank = "C:\\eGovWeb\\XMLDocs\\VoidNoBank.xml";
            eGovConfiguration.XML.VoidReturn = "C:\\eGovWeb\\XMLDocs\\VoidReturn.xml";

            _mockEgovConfiguration.Setup(e => e.Value).Returns(eGovConfiguration);

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(() => null);
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Void(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<VoidRespBlk></VoidRespBlk>");
            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _void.Process(request);

            // Assert
            Assert.That(result, Is.Null);
        }


        [Test]
        public async Task Process_WithNoXMLConfigured_ReturnNull()
        {
            // Arrange
            var request = new VoidRequest
            {
                Iotptrans_Id = "12345",
                Comments = ""
            };

            var eGovConfiguration = new Model.Egov_Configuration();
            eGovConfiguration.Processor = "https://egovdev.wvsto.com/egov/iotp";
            eGovConfiguration.Type = "XML";
            eGovConfiguration.XML = null;
            _mockEgovConfiguration.Setup(e => e.Value).Returns(eGovConfiguration);

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Void(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<VoidRespBlk></VoidRespBlk>");
            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _void.Process(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusType, Is.EqualTo("Void"));
            Assert.That(result.ProcessState, Is.EqualTo("Failed"));
        }


        [Test]
        public async Task Process_WithValidXmlRequest_ReturnsVoidFailedResponse()
        {
            // Arrange
            var request = new VoidRequest
            {
                Iotptrans_Id = "12345",
                Comments = ""
            };

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Void(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<VoidRespBlk><Status StatusType=\"Void\" ProcessState=\"Failed\" StatusDesc=\"Failed\" /></VoidRespBlk>");
            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _void.Process(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusType, Is.EqualTo("Void"));
            Assert.That(result.ProcessState, Is.EqualTo("Failed"));
        }


        [Test]
        public async Task Process_WithValidXmlRequestThrowsException_ReturnsVoidFailedResponse()
        {
            // Arrange
            var request = new VoidRequest
            {
                Iotptrans_Id = "12345",
                Comments = ""
            };

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Void(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<VoidRespBlk><Status StatusType=\"Void\" ProcessState=\"Failed\" CompletionCode=\"000\" StatusDesc=\"Failed\" /></VoidRespBlk>");
            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _void.Process(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusType, Is.EqualTo("Void"));
            Assert.That(result.ProcessState, Is.EqualTo("Failed"));
        }
    }
}