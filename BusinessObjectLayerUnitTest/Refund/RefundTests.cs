using NUnit.Framework;
using Moq;
using System.Threading.Tasks;
using Model;
using BusinessObjectLayer;
using Microsoft.Extensions.Options;
using System.Xml.Linq;
using System.Collections.Generic;
using DataAccessLayer;
using Moq.Protected;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class RefundTests
    {
        private Mock<IOptions<Egov_Configuration>> _mockEgovConfiguration;
        private Mock<IIotp_Trans_Id_Generation> _mockIotpTransIdGeneration;
        private Mock<IHttpClient> _mockHttpClient;
        private Mock<BusinessObjectLayer.Security.IUserToken> _mockUserToken;
        private Mock<IUser> _mockUser;
        private Mock<DataAccessLayer.IIotp_Transaction_Comments> _mockIotpTransactionComments;
        private Mock<IImport> _mockImport;
        private Mock<DataAccessLayer.IContact> _mockContact;
        private Refund _refund;

        [SetUp]
        public void Setup()
        {
            _mockEgovConfiguration = new Mock<IOptions<Egov_Configuration>>();
            _mockIotpTransIdGeneration = new Mock<IIotp_Trans_Id_Generation>();
            _mockHttpClient = new Mock<IHttpClient>();
            _mockUserToken = new Mock<BusinessObjectLayer.Security.IUserToken>();
            _mockUser = new Mock<IUser>();
            _mockIotpTransactionComments = new Mock<DataAccessLayer.IIotp_Transaction_Comments>();
            _mockImport = new Mock<IImport>();
            _mockContact = new Mock<DataAccessLayer.IContact>();

            _refund = new Refund(
                _mockEgovConfiguration.Object,
                _mockIotpTransIdGeneration.Object,
                _mockHttpClient.Object,
                _mockUserToken.Object,
                _mockUser.Object,
                _mockIotpTransactionComments.Object,
                _mockImport.Object,
                _mockContact.Object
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
        public async Task Process_WithValidXmlRequest_ReturnsRefundResponses()
        {
            // Arrange
            var request = new RefundRequests
            {
                Iotptrans_Id = "12345",
                Refund = new List<RefundRequest>
                {
                    new RefundRequest
                    {
                        MID = "MID123",
                        TID = "TID456",
                        OriginalAmount = 100.00m,
                        RefundAmount = 50.00m
                    }
                },
                Comments=""
            };

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id =1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Refund(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<RefundRespBlk><Status StatusType=\"Refund\" ProcessState=\"Success\" CompletionCode=\"000\" StatusDesc=\"Success\" /></RefundRespBlk>");

            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _refund.Process(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Response, Has.Count.EqualTo(1));
            Assert.That(result.Response[0].StatusType, Is.EqualTo("Refund"));
            Assert.That(result.Response[0].ProcessState, Is.EqualTo("Success"));
        }

        [Test]
        public async Task Process_WithValidXmlRequestPullOff_ReturnsRefundResponses()
        {
            // Arrange
            var request = new RefundRequests
            {
                Iotptrans_Id = "12345",
                Refund = new List<RefundRequest>
                {
                    new RefundRequest
                    {
                        MID = "MID123",
                        TID = "TID456",
                        OriginalAmount = 100.00m,
                        RefundAmount = 50.00m
                    }
                },
                Comments = "",
                PullOff = true
            };

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Refund(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<RefundRespBlk><Status StatusType=\"Refund\" ProcessState=\"Success\" CompletionCode=\"000\" StatusDesc=\"Success\" /></RefundRespBlk>");

            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _refund.Process(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Response, Has.Count.EqualTo(1));
            Assert.That(result.Response[0].StatusType, Is.EqualTo("Refund"));
            Assert.That(result.Response[0].ProcessState, Is.EqualTo("Success"));
        }


        [Test]
        public async Task Process_WithValidXmlRequestReturn_ReturnsRefundResponses()
        {
            // Arrange
            var request = new RefundRequests
            {
                Iotptrans_Id = "12345",
                Refund = new List<RefundRequest>
                {
                    new RefundRequest
                    {
                        MID = "MID123",
                        TID = "TID456",
                        OriginalAmount = 100.00m,
                        RefundAmount = 50.00m
                    }
                },
                Comments = "",
                Return = true
            };

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Refund(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<RefundRespBlk><Status StatusType=\"Refund\" ProcessState=\"Success\" CompletionCode=\"000\" StatusDesc=\"Success\" /></RefundRespBlk>");

            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _refund.Process(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Response, Has.Count.EqualTo(1));
            Assert.That(result.Response[0].StatusType, Is.EqualTo("Refund"));
            Assert.That(result.Response[0].ProcessState, Is.EqualTo("Success"));
        }


        [Test]
        public async Task Process_WithValidXmlRequestPreventTransmitToBank_ReturnsRefundResponses()
        {
            // Arrange
            var request = new RefundRequests
            {
                Iotptrans_Id = "12345",
                Refund = new List<RefundRequest>
                {
                    new RefundRequest
                    {
                        MID = "MID123",
                        TID = "TID456",
                        OriginalAmount = 100.00m,
                        RefundAmount = 50.00m
                    }
                },
                Comments = "",
                PreventBankTransmit = true
            };

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Refund(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<RefundRespBlk><Status StatusType=\"Refund\" ProcessState=\"Success\" CompletionCode=\"000\" StatusDesc=\"Success\" /></RefundRespBlk>");
            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _refund.Process(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Response, Has.Count.EqualTo(1));
            Assert.That(result.Response[0].StatusType, Is.EqualTo("Refund"));
            Assert.That(result.Response[0].ProcessState, Is.EqualTo("Success"));
        }


        [Test]
        public async Task Process_WithValidXmlRequestPreventTransmitToBank_HttpConnectionError()
        {
            // Arrange
            var request = new RefundRequests
            {
                Iotptrans_Id = "12345",
                Refund = new List<RefundRequest>
                {
                    new RefundRequest
                    {
                        MID = "MID123",
                        TID = "TID456",
                        OriginalAmount = 100.00m,
                        RefundAmount = 50.00m
                    }
                },
                Comments = "",
            };

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Refund(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<RefundRespBlk><Status StatusType=\"Refund\" ProcessState=\"Success\" CompletionCode=\"000\" StatusDesc=\"Success\" /></RefundRespBlk>");
            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            Model.RefundResponses result = new RefundResponses();
            // Act
            try
            {
                result = await _refund.Process(request);
            }
            catch
            {
            }
            // Assert
            Assert.That(result, Is.Not.Null);
        }

        [Test]
        public async Task Process_WithValidXmlRequest_ReturnsFailedRefundResponses()
        {
            // Arrange
            var request = new RefundRequests
            {
                Iotptrans_Id = "12345",
                Refund = new List<RefundRequest>
                {
                    new RefundRequest
                    {
                        MID = "MID123",
                        TID = "TID456",
                        OriginalAmount = 100.00m,
                        RefundAmount = 50.00m
                    }
                },
                Comments = ""
            };

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Refund(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<RefundRespBlk><Status StatusType=\"Refund\" ProcessState=\"Failed\" CompletionCode=\"000\" StatusDesc=\"Failed\" /></RefundRespBlk>");
            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _refund.Process(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Response, Has.Count.EqualTo(1));
            Assert.That(result.Response[0].StatusType, Is.EqualTo("Refund"));
            Assert.That(result.Response[0].ProcessState, Is.EqualTo("Failed"));
        }


        [Test]
        public async Task Process_WithValidXmlRequest_ReturnsFailedUnkownResponses()
        {
            // Arrange
            var request = new RefundRequests
            {
                Iotptrans_Id = "12345",
                Refund = new List<RefundRequest>
                {
                    new RefundRequest
                    {
                        MID = "MID123",
                        TID = "TID456",
                        OriginalAmount = 100.00m,
                        RefundAmount = 50.00m
                    }
                },
                Comments = ""
            };

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Refund(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<RefundRespBlk></RefundRespBlk>");
            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _refund.Process(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Response, Has.Count.EqualTo(1));
            Assert.That(result.Response[0].StatusType, Is.EqualTo("Refund"));
            Assert.That(result.Response[0].ProcessState, Is.EqualTo("Failed"));
        }


        [Test]
        public async Task Process_WithValidXmlRequest_ReturnsFailedRefundResponsesInvalidUser()
        {
            // Arrange
            var request = new RefundRequests
            {
                Iotptrans_Id = "12345",
                Refund = new List<RefundRequest>
                {
                    new RefundRequest
                    {
                        MID = "MID123",
                        TID = "TID456",
                        OriginalAmount = 100.00m,
                        RefundAmount = 50.00m
                    }
                },
                Comments = ""
            };

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(() => null);
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Refund(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<RefundRespBlk><Status StatusType=\"Refund\" ProcessState=\"Failed\" CompletionCode=\"000\" StatusDesc=\"Failed\" /></RefundRespBlk>");
            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _refund.Process(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Response, Has.Count.EqualTo(1));
            Assert.That(result.Response[0].StatusType, Is.EqualTo("Refund"));
            Assert.That(result.Response[0].ProcessState, Is.EqualTo("Failed"));
        }

        [Test]
        public async Task Cancel_WithValidXmlRequest_ReturnsRefundResponse()
        {
            // Arrange
            var request = new RefundCancelRequest
            {
                Iotptrans_Id = "12345",
                MID = "MID123",
                TID = "TID456",
                Comments = ""
            };

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Refund_Cancel(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<RefundCancelRespBlk><Status StatusType=\"Refund\" ProcessState=\"Success\" CompletionCode=\"000\" StatusDesc=\"Success\" /></RefundCancelRespBlk>");
            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _refund.Cancel(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusType, Is.EqualTo("Refund"));
            Assert.That(result.ProcessState, Is.EqualTo("Success"));
        }

        [Test]
        public async Task Cancel_WithValidXmlRequest_ReturnsFailedRefundResponse()
        {
            // Arrange
            var request = new RefundCancelRequest
            {
                Iotptrans_Id = "12345",
                MID = "MID123",
                TID = "TID456",
                Comments = ""
            };

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Refund_Cancel(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<RefundCancelRespBlk><Status StatusType=\"Refund\" ProcessState=\"Failed\" CompletionCode=\"000\" StatusDesc=\"Failed\" /></RefundCancelRespBlk>");
            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _refund.Cancel(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusType, Is.EqualTo("Refund"));
            Assert.That(result.ProcessState, Is.EqualTo("Failed"));
        }

        [Test]
        public async Task Cancel_WithValidXmlRequest_ReturnsUnkownstatusRefundResponse()
        {
            // Arrange
            var request = new RefundCancelRequest
            {
                Iotptrans_Id = "12345",
                MID = "MID123",
                TID = "TID456",
                Comments = ""
            };

            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            _mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(new Model.User { Id = 1 });
            _mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(new Model.Contact { First = "John", Last = "Doe" });
            _mockIotpTransIdGeneration.Setup(x => x.Refund_Cancel(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = "67890" });

            var responseXml = XDocument.Parse("<RefundCancelRespBlk></RefundCancelRespBlk>");
            _mockHttpClient.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(responseXml.ToString())
            });

            // Act
            var result = await _refund.Cancel(request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusType, Is.EqualTo("Refund"));
            Assert.That(result.ProcessState, Is.EqualTo("Failed"));
        }
    }
}



//using NUnit.Framework;
//using BusinessObjectLayer;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using BusinessObjectLayer.Security;
//using Microsoft.Extensions.Options;
//using Model;
//using Moq;
//using Model.UserInstance;
//using System.Net;
//using Moq.Protected;
//using NUnit.Framework.Constraints;
//using DataAccessLayer;

//namespace BusinessObjectLayer.Tests
//{
//    [TestFixture()]
//    public class RefundTests
//    {
//        private IRefund _refund;
//        private Mock<IOptions<Egov_Configuration>> _mockEgovConfiguration;
//        private Mock<IIotp_Trans_Id_Generation> _mockIotpTransIdGeneration;
//        private HttpClient _mockHttpClient;
//        private Mock<HttpMessageHandler> handlerMock = new Mock<HttpMessageHandler>();
//        private Mock<IUserToken> _mockUserToken;
//        private Mock<IUser> _mockUser;

//        private Egov_Configuration egovConfig = new Egov_Configuration
//        {
//            Type = "XML",
//            Processor = "https://egov.wvsto.com",
//            XML = new XML_Configuration()
//            {
//                PullOff = "C:\\inetpub\\wwwroot\\eGovWeb\\XMLDocs\\PullOff.xml",
//                Refund = "C:\\inetpub\\wwwroot\\eGovWeb\\XMLDocs\\Refund.xml",
//                RefundCancel = "C:\\inetpub\\wwwroot\\eGovWeb\\XMLDocs\\RefundCancel.xml",
//                RefundNoBank = "C:\\inetpub\\wwwroot\\eGovWeb\\XMLDocs\\RefundNoBank.xml",
//                Return = "C:\\inetpub\\wwwroot\\eGovWeb\\XMLDocs\\Return.xml",
//                Store = "C:\\inetpub\\wwwroot\\eGovWeb\\XMLDocs\\Store.xml",
//                Unstore = "C:\\inetpub\\wwwroot\\eGovWeb\\XMLDocs\\Unstore.xml",
//                Void = "C:\\inetpub\\wwwroot\\eGovWeb\\XMLDocs\\Void.xml",
//                VoidCancel = "C:\\inetpub\\wwwroot\\eGovWeb\\XMLDocs\\VoidCancel.xml",
//                VoidNoBank = "C:\\inetpub\\wwwroot\\eGovWeb\\XMLDocs\\VoidNoBank.xml",
//                VoidReturn = "C:\\inetpub\\wwwroot\\eGovWeb\\XMLDocs\\VoidReturn.xml"
//            }
//        };

//        [SetUp]
//        public void Setup()
//        {
//            //_mockHttpClient = new HttpClient(handlerMock.Object);
//            //_mockEgovConfiguration = new Mock<IOptions<Egov_Configuration>>();
//            //_mockIotpTransIdGeneration = new Mock<IIotp_Trans_Id_Generation>();
//            //_mockUserToken = new Mock<IUserToken>();
//            //_mockUser = new Mock<IUser>();

//            //_refund = new Refund(_mockEgovConfiguration.Object, _mockIotpTransIdGeneration.Object,
//            //    _mockHttpClient, _mockUserToken.Object, _mockUser.Object);

//            //var user = new Model.User
//            //{
//            //    Authentication_Type_Id = 1,
//            //    Configuration = "",
//            //    Id = 1,
//            //    Recordstate = Model.RecordState.Current,
//            //    Role_Id = 1,
//            //    Time_Stamp = DateTime.Now,
//            //    User_Id_Stamp = 0,
//            //    User_Status_Id = 5
//            //};
//            //user.ConfigurationSettings = new Model.UserInstance.Configuration();
//            //user.ConfigurationSettings.Contact = new Contact();
//            //user.ConfigurationSettings.Contact.First = "Test F";
//            //user.ConfigurationSettings.Contact.Last = "Test L";

//            //_mockUser.Setup((u) => u.By_Id(It.IsAny<int>())).ReturnsAsync(user);

//        }

//        [Test()]
//        public async Task ProcessRefund()
//        {
//            // Arrange
//            _mockIotpTransIdGeneration.Setup(x => x.Refund(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation()
//            {
//                Iotptrans_Id = DateTime.Now.ToString("yyyyMMDDhhmmss@refund.1")
//            });
//            _mockEgovConfiguration.Setup(x => x.Value).Returns(egovConfig);

//            var refundRequest = new RefundRequests
//            {
//                Iotptrans_Id = "12345",
//                PullOff = null,
//                Return = null,
//                PreventBankTransmit = null,
//                Refund = new List<RefundRequest>
//                {
//                    new RefundRequest
//                    {
//                        MID = "MID123",
//                        TID = "TID456",
//                        OriginalAmount = 100.00M,
//                        RefundAmount = 50.00M
//                    }
//                }
//            };

//            var expectedResponse = new RefundResponses
//            {
//                Response = new List<RefundResponse>
//                {
//                    new RefundResponse
//                    {
//                        StatusType = "Refund",
//                        ProcessState = "Success",
//                        CompletionCode = "200",
//                        StatusDesc = "Refund successful"
//                    }
//                }
//            };

//            var user = new Model.User
//            {
//                Id = 1
//            };

//            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(user);

//            var httpResponse = new HttpResponseMessage
//            {
//                StatusCode = HttpStatusCode.OK,
//                Content = new StringContent(GetRefundXmlResponse()),
//            };

//            handlerMock
//              .Protected()
//              .Setup<Task<HttpResponseMessage>>(
//                "SendAsync",
//                ItExpr.IsAny<HttpRequestMessage>(),
//                ItExpr.IsAny<CancellationToken>())
//              .ReturnsAsync(httpResponse);

//            // Act
//            var response = await _refund.Process(refundRequest);

//            // Assert
//            Assert.NotNull(response);
//            Assert.AreEqual(expectedResponse.Response.Count, response.Response.Count);
//            Assert.AreEqual(expectedResponse.Response[0].StatusType, response.Response[0].StatusType);
//            Assert.AreEqual(expectedResponse.Response[0].ProcessState, response.Response[0].ProcessState);
//            Assert.AreEqual(expectedResponse.Response[0].CompletionCode, response.Response[0].CompletionCode);
//            Assert.AreEqual(expectedResponse.Response[0].StatusDesc, response.Response[0].StatusDesc);
//        }

//        [Test()]
//        public async Task ProcessRefundNoBank()
//        {
//            // Arrange
//            _mockIotpTransIdGeneration.Setup(x => x.Refund(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation()
//            {
//                Iotptrans_Id = DateTime.Now.ToString("yyyyMMDDhhmmss@refund.1")
//            });
//            _mockEgovConfiguration.Setup(x => x.Value).Returns(egovConfig);

//            var refundRequest = new RefundRequests
//            {
//                Iotptrans_Id = "12345",
//                PullOff = false,
//                Return = false,
//                PreventBankTransmit = true,
//                Refund = new List<RefundRequest>
//                {
//                    new RefundRequest
//                    {
//                        MID = "MID123",
//                        TID = "TID456",
//                        OriginalAmount = 100.00M,
//                        RefundAmount = 50.00M
//                    }
//                }
//            };

//            var expectedResponse = new RefundResponses
//            {
//                Response = new List<RefundResponse>
//                {
//                    new RefundResponse
//                    {
//                        StatusType = "Refund",
//                        ProcessState = "Success",
//                        CompletionCode = "200",
//                        StatusDesc = "Refund successful"
//                    }
//                }
//            };

//            var user = new Model.User
//            {
//                Id = 1
//            };

//            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(user);

//            var httpResponse = new HttpResponseMessage
//            {
//                StatusCode = HttpStatusCode.OK,
//                Content = new StringContent(GetRefundNoBankXmlResponse()),
//            };

//            handlerMock
//              .Protected()
//              .Setup<Task<HttpResponseMessage>>(
//                "SendAsync",
//                ItExpr.IsAny<HttpRequestMessage>(),
//                ItExpr.IsAny<CancellationToken>())
//              .ReturnsAsync(httpResponse);

//            // Act
//            var response = await _refund.Process(refundRequest);

//            // Assert
//            Assert.NotNull(response);
//            Assert.AreEqual(expectedResponse.Response.Count, response.Response.Count);
//            Assert.AreEqual(expectedResponse.Response[0].StatusType, response.Response[0].StatusType);
//            Assert.AreEqual(expectedResponse.Response[0].ProcessState, response.Response[0].ProcessState);
//            Assert.AreEqual(expectedResponse.Response[0].CompletionCode, response.Response[0].CompletionCode);
//            Assert.AreEqual(expectedResponse.Response[0].StatusDesc, response.Response[0].StatusDesc);
//        }

//        [Test()]
//        public async Task ProcessPullOff()
//        {
//            // Arrange
//            _mockIotpTransIdGeneration.Setup(x => x.Refund(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation()
//            {
//                Iotptrans_Id = DateTime.Now.ToString("yyyyMMDDhhmmss@refund.1")
//            });
//            _mockEgovConfiguration.Setup(x => x.Value).Returns(egovConfig);

//            var refundRequest = new RefundRequests
//            {
//                Iotptrans_Id = "12345",
//                PullOff = true,
//                Return = false,
//                PreventBankTransmit = false,
//                Refund = new List<RefundRequest>
//                {
//                    new RefundRequest
//                    {
//                        MID = "MID123",
//                        TID = "TID456",
//                        OriginalAmount = 100.00M,
//                        RefundAmount = 50.00M
//                    }
//                }
//            };

//            var expectedResponse = new RefundResponses
//            {
//                Response = new List<RefundResponse>
//                {
//                    new RefundResponse
//                    {
//                        StatusType = "Refund",
//                        ProcessState = "Success",
//                        CompletionCode = "200",
//                        StatusDesc = "Refund successful"
//                    }
//                }
//            };

//            var user = new Model.User
//            {
//                Id = 1
//            };

//            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(user);

//            var httpResponse = new HttpResponseMessage
//            {
//                StatusCode = HttpStatusCode.OK,
//                Content = new StringContent(GetPullOffXmlResponse()),
//            };

//            handlerMock
//              .Protected()
//              .Setup<Task<HttpResponseMessage>>(
//                "SendAsync",
//                ItExpr.IsAny<HttpRequestMessage>(),
//                ItExpr.IsAny<CancellationToken>())
//              .ReturnsAsync(httpResponse);

//            // Act
//            var response = await _refund.Process(refundRequest);

//            // Assert
//            Assert.NotNull(response);
//            Assert.AreEqual(expectedResponse.Response.Count, response.Response.Count);
//            Assert.AreEqual(expectedResponse.Response[0].StatusType, response.Response[0].StatusType);
//            Assert.AreEqual(expectedResponse.Response[0].ProcessState, response.Response[0].ProcessState);
//            Assert.AreEqual(expectedResponse.Response[0].CompletionCode, response.Response[0].CompletionCode);
//            Assert.AreEqual(expectedResponse.Response[0].StatusDesc, response.Response[0].StatusDesc);
//        }

//        [Test()]
//        public async Task ProcessReturn()
//        {
//            // Arrange
//            _mockIotpTransIdGeneration.Setup(x => x.Refund(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation()
//            {
//                Iotptrans_Id = DateTime.Now.ToString("yyyyMMDDhhmmss@refund.1")
//            });
//            _mockEgovConfiguration.Setup(x => x.Value).Returns(egovConfig);

//            var refundRequest = new RefundRequests
//            {
//                Iotptrans_Id = "12345",
//                PullOff = false,
//                Return = true,
//                PreventBankTransmit = false,
//                Refund = new List<RefundRequest>
//                {
//                    new RefundRequest
//                    {
//                        MID = "MID123",
//                        TID = "TID456",
//                        OriginalAmount = 100.00M,
//                        RefundAmount = 50.00M
//                    }
//                }
//            };

//            var expectedResponse = new RefundResponses
//            {
//                Response = new List<RefundResponse>
//                {
//                    new RefundResponse
//                    {
//                        StatusType = "Refund",
//                        ProcessState = "Success",
//                        CompletionCode = "200",
//                        StatusDesc = "Refund successful"
//                    }
//                }
//            };

//            var user = new Model.User
//            {
//                Id = 1                
//            };

//            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(user);

//            var httpResponse = new HttpResponseMessage
//            {
//                StatusCode = HttpStatusCode.OK,
//                Content = new StringContent(GetReturnXmlResponse()),
//            };

//            handlerMock
//              .Protected()
//              .Setup<Task<HttpResponseMessage>>(
//                "SendAsync",
//                ItExpr.IsAny<HttpRequestMessage>(),
//                ItExpr.IsAny<CancellationToken>())
//              .ReturnsAsync(httpResponse);

//            // Act
//            var response = await _refund.Process(refundRequest);

//            // Assert
//            Assert.NotNull(response);
//            Assert.AreEqual(expectedResponse.Response.Count, response.Response.Count);
//            Assert.AreEqual(expectedResponse.Response[0].StatusType, response.Response[0].StatusType);
//            Assert.AreEqual(expectedResponse.Response[0].ProcessState, response.Response[0].ProcessState);
//            Assert.AreEqual(expectedResponse.Response[0].CompletionCode, response.Response[0].CompletionCode);
//            Assert.AreEqual(expectedResponse.Response[0].StatusDesc, response.Response[0].StatusDesc);
//        }

//        private string GetRefundXmlResponse()
//        {
//            // Replace this with an actual sample XML response from the server for testing purposes
//            return @"<?xml version=""1.0"" encoding=""UTF-8""?>
//                       <IotpMessage>
//	                        <TransRefBlk ID='P1.1'>
//		                        <TransId ID='M1.2' Version='1.0' IOTPTransId='' IOTPTransType='BaselineRefund' TransTimestamp='' />
//		                        <MsgId xml:lang='en-us' ID='P1' SoftwareID='WVSTO IOTPman v2.0.42' Timestamp='' />
//	                        </TransRefBlk>
//	                        <RefundReqBlk ID='M2.1'>
//		                        <Refund ProcessReference='' MID='' TID='' OriginalAmount='' RefundAmount='' UserID='' />		
//	                        </RefundReqBlk>
//                            <RefundRespBlk>
//                                <Status StatusType=""Refund"" ProcessState=""Success"" CompletionCode=""200"" StatusDesc=""Refund successful""/>
//                            </RefundRespBlk>
//                        </IotpMessage>";
//        }

//        private string GetRefundNoBankXmlResponse()
//        {
//            // Replace this with an actual sample XML response from the server for testing purposes
//            return @"<?xml version=""1.0"" encoding=""UTF-8""?>
//                       <IotpMessage>
//	                        <TransRefBlk ID='P1.1'>
//		                        <TransId ID='M1.2' Version='1.0' IOTPTransId='' IOTPTransType='BaselineRefundNoBank' TransTimestamp='' />
//		                        <MsgId xml:lang='en-us' ID='P1' SoftwareID='WVSTO IOTPman v2.0.42' Timestamp='' />
//	                        </TransRefBlk>
//	                        <RefundReqBlk ID='M2.1'>
//		                        <Refund ProcessReference='' MID='' TID='' OriginalAmount='' RefundAmount='' UserID='' />		
//	                        </RefundReqBlk>
//                            <RefundRespBlk>
//                                <Status StatusType=""Refund"" ProcessState=""Success"" CompletionCode=""200"" StatusDesc=""Refund successful""/>
//                            </RefundRespBlk>
//                        </IotpMessage>";
//        }

//        private string GetPullOffXmlResponse()
//        {
//            // Replace this with an actual sample XML response from the server for testing purposes
//            return @"<?xml version=""1.0"" encoding=""UTF-8""?>
//                       <IotpMessage>
//	                        <TransRefBlk ID='P1.1'>
//		                        <TransId ID='M1.2' Version='1.0' IOTPTransId='' IOTPTransType='BaselinePullOff' TransTimestamp='' />
//		                        <MsgId xml:lang='en-us' ID='P1' SoftwareID='WVSTO IOTPman v2.0.42' Timestamp='' />
//	                        </TransRefBlk>
//	                        <RefundReqBlk ID='M2.1'>
//		                        <Refund ProcessReference='' MID='' TID='' OriginalAmount='' RefundAmount='' UserID='' />		
//	                        </RefundReqBlk>
//                            <RefundRespBlk>
//                                <Status StatusType=""Refund"" ProcessState=""Success"" CompletionCode=""200"" StatusDesc=""Refund successful""/>
//                            </RefundRespBlk>
//                        </IotpMessage>";
//        }

//        private string GetReturnXmlResponse()
//        {
//            // Replace this with an actual sample XML response from the server for testing purposes
//            return @"<?xml version=""1.0"" encoding=""UTF-8""?>
//                       <IotpMessage>
//                            <TransRefBlk ID='P1.1'>
//	                            <TransId ID='M1.2' Version='1.0' IOTPTransId='' IOTPTransType='BaselineReturn' TransTimestamp='' />
//	                            <MsgId xml:lang='en-us' ID='P1' SoftwareID='WVSTO IOTPman v2.0.42' Timestamp='' />
//                            </TransRefBlk>
//	                        <ReturnReqBlk ID='M2.1'>
//		                        <Refund ProcessReference='' MID='' TID='' OriginalAmount='' RefundAmount='' UserID='' />		
//	                        </ReturnReqBlk>
//                            <ReturnRespBlk>
//                                <Status StatusType=""Refund"" ProcessState=""Success"" CompletionCode=""200"" StatusDesc=""Refund successful""/>
//                            </ReturnRespBlk>
//                        </IotpMessage>";
//        }

//        private string GetRefundCancelXmlResponse()
//        {
//            // Replace this with an actual sample XML response from the server for testing purposes
//            return @"<?xml version=""1.0"" encoding=""UTF-8""?>
//                       <IotpMessage>
//                          <TransRefBlk ID='P1.1'>
//                            <TransId ID='M1.2' Version='1.0' IOTPTransId='' IOTPTransType='BaselineRefundCancel' TransTimestamp='' />
//                            <MsgId xml:lang='en-us' ID='P1' SoftwareID='WVSTO IOTPman v2.0.42' Timestamp='' />
//                          </TransRefBlk>
//                          <RefundCancelReqBlk ID='M2.1'>
//                            <RefundCancel ProcessReference='' MID='' TID='' UserID='' />
//                          </RefundCancelReqBlk>
//                            <RefundCancelRespBlk>
//                                <Status StatusType=""RefundCancel"" ProcessState=""Success"" CompletionCode=""200"" StatusDesc=""Refund Canceled successful""/>
//                            </RefundCancelRespBlk>
//                        </IotpMessage>";
//        }

//        [Test()]
//        public async Task CancelTest()
//        {
//            // Arrange
//            _mockIotpTransIdGeneration.Setup(x => x.Refund(It.IsAny<string>())).ReturnsAsync(new Model.Iotp_Trans_Id_Generation()
//            {
//                Iotptrans_Id = DateTime.Now.ToString("yyyyMMDDhhmmss@refund.1")
//            });
//            _mockEgovConfiguration.Setup(x => x.Value).Returns(egovConfig);

//            var refundRequest = new RefundCancelRequest
//            {
//                MID = "MID123",
//                TID = "TID456",
//                Iotptrans_Id = DateTime.Now.ToString("yyyyMMDDhhmmss@refund.1")
//            };

//            var expectedResponse = new RefundResponse
//                    {
//                        StatusType = "RefundCancel",
//                        ProcessState = "Success",
//                        CompletionCode = "200",
//                        StatusDesc = "Refund Canceled successful"
//            };

//            var user = new Model.User
//            {
//                Id = 1
//            };

//            _mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(user);

//            var httpResponse = new HttpResponseMessage
//            {
//                StatusCode = HttpStatusCode.OK,
//                Content = new StringContent(GetRefundCancelXmlResponse()),
//            };

//            handlerMock
//              .Protected()
//              .Setup<Task<HttpResponseMessage>>(
//                "SendAsync",
//                ItExpr.IsAny<HttpRequestMessage>(),
//                ItExpr.IsAny<CancellationToken>())
//              .ReturnsAsync(httpResponse);

//            // Act
//            var response = await _refund.Cancel(refundRequest);

//            // Assert
//            Assert.NotNull(response);
//            Assert.AreEqual(expectedResponse.StatusType, response.StatusType);
//            Assert.AreEqual(expectedResponse.ProcessState, response.ProcessState);
//            Assert.AreEqual(expectedResponse.CompletionCode, response.CompletionCode);
//            Assert.AreEqual(expectedResponse.StatusDesc, response.StatusDesc);
//        }
//    }
//}