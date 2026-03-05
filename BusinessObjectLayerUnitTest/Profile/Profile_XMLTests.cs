using Moq;
using NUnit.Framework;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using System.Xml.Linq;
using Moq.Protected;
using System.Net;
using Model;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class Profile_XMLTests
    {
        private Mock<BusinessObjectLayer.Security.IUserToken> _userTokenMock;
        private Mock<DataAccessLayer.IUser> _userMock;
        private Mock<IProfile_Data> _profileDataMock;
        private Mock<IHttpClient> _httpClientMock;
        private Mock<IOptions<Model.Egov_Configuration>> _egovConfigurationMock;
        private Profile_XML _profileXml;

        [SetUp]
        public void SetUp()
        {
            _userTokenMock = new Mock<BusinessObjectLayer.Security.IUserToken>();
            _userMock = new Mock<DataAccessLayer.IUser>();
            _profileDataMock = new Mock<IProfile_Data>();
            _httpClientMock = new Mock<IHttpClient>();
            _egovConfigurationMock = new Mock<IOptions<Model.Egov_Configuration>>();

            _profileXml = new Profile_XML(
                _userTokenMock.Object,
                _userMock.Object,
                _profileDataMock.Object,
                _egovConfigurationMock.Object,
                _httpClientMock.Object
            );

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
            eGovConfiguration.XML.VoidCancel = "C:\\eGovWeb\\XMLDocs\\VoidCancel.xml";
            eGovConfiguration.XML.VoidNoBank = "C:\\eGovWeb\\XMLDocs\\VoidNoBank.xml";
            eGovConfiguration.XML.VoidReturn = "C:\\eGovWeb\\XMLDocs\\VoidReturn.xml";
            _egovConfigurationMock.Setup(e => e.Value).Returns(eGovConfiguration);

            _profileDataMock.Setup(x => x.Get_Customer(It.IsAny<String?>(), It.IsAny<String?>(), It.IsAny<int?>())).ReturnsAsync(new Model.Iotp_Customer
            {
                First_Name = "John",
                Last_Name = "Doe",
                Email = "john.doe@example.com"
            });

            _profileDataMock.Setup(x => x.Get_Card(It.IsAny<String?>(), It.IsAny<String?>(), It.IsAny<int?>())).ReturnsAsync(
                new Model.Iotp_Transaction_Detail_Card() { 
                    Number="4111xx1111",
                    Token="22114838485889",
                    Expiration=DateTime.Now.AddYears(2),
                }
                );
        }

        [Test]
        public async Task ProcessUnStoreXml_ReturnsValidActionResult_WhenResponseIsSuccessful()
        {
            // Arrange
            var profileId = "PROFILE123";
            var accountId = 456;

            // Mock user token
            var userToken = new Model.User { Id = 1 };
            _userTokenMock.Setup(x => x.GetUser()).ReturnsAsync(userToken);

            // Mock user details
            var user = new Model.User { Id = 1 };
            _userMock.Setup(x => x.By_Id(userToken.Id)).ReturnsAsync(user);

            // Mock IOTP transaction ID
            var iotpTransId = "TRANS123";
            _profileDataMock.Setup(x => x.CreateProfileIotpTransId(It.IsAny<string>(), profileId, user.Id))
                .ReturnsAsync(iotpTransId);

            // Mock XML response
            // Arrange
            var xmlResponse = XDocument.Parse("<DeleteRespBlk><Status StatusType='Profile' ProcessState='CompletedOk' /></DeleteRespBlk>");

            _httpClientMock.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(xmlResponse.ToString())
            });


            // Mock delete operation
            _profileDataMock.Setup(x => x.Delete_By_Profile_Id_Account_Id(profileId, accountId, user.Id))
                .ReturnsAsync(true);

            // Mock profile details retrieval
            var profileDetails = new List<Model.Profile_Details> { new Model.Profile_Details { Profileid = profileId } };
            _profileDataMock.Setup(x => x.By_Profile_Id(profileId)).ReturnsAsync(profileDetails);


            // Act
            var result = await _profileXml.ProcessUnStoreXml(profileId, accountId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Object, Is.Not.Null);
            _userTokenMock.Verify(x => x.GetUser(), Times.Once);
            _profileDataMock.Verify(x => x.Delete_By_Profile_Id_Account_Id(profileId, accountId, user.Id), Times.Once);
        }

        [Test]
        public async Task ProcessUnStoreXml_ReturnsValidActionResult_WhenResponseIsUnSuccessful()
        {
            // Arrange
            var profileId = "PROFILE123";
            var accountId = 456;

            // Mock user token
            var userToken = new Model.User { Id = 1 };
            _userTokenMock.Setup(x => x.GetUser()).ReturnsAsync(userToken);

            // Mock user details
            var user = new Model.User { Id = 1 };
            _userMock.Setup(x => x.By_Id(userToken.Id)).ReturnsAsync(user);

            // Mock IOTP transaction ID
            var iotpTransId = "TRANS123";
            _profileDataMock.Setup(x => x.CreateProfileIotpTransId(It.IsAny<string>(), profileId, user.Id))
                .ReturnsAsync(iotpTransId);

            // Mock XML response
            // Arrange
            var xmlResponse = XDocument.Parse("<DeleteRespBlk><Status StatusType='Profile' ProcessState='Failed' /></DeleteRespBlk>");

            _httpClientMock.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(xmlResponse.ToString())
            });

            // Mock delete operation
            _profileDataMock.Setup(x => x.Delete_By_Profile_Id_Account_Id(profileId, accountId, user.Id))
                .ReturnsAsync(true);

            // Mock profile details retrieval
            var profileDetails = new List<Model.Profile_Details> { new Model.Profile_Details { Profileid = profileId } };
            _profileDataMock.Setup(x => x.By_Profile_Id(profileId)).ReturnsAsync(profileDetails);


            // Act
            var result = await _profileXml.ProcessUnStoreXml(profileId, accountId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.False);
        }

        [Test]
        public async Task ProcessStoreXml_ReturnsValidActionResult_Iotp_Transaction_Detail_WhenResponseIsSuccessful()
        {
            //// Arrange
            //var profileId = "PROFILE123";
            //var accountId = 456;

            // Mock user token
            var userToken = new Model.User { Id = 1 };
            _userTokenMock.Setup(x => x.GetUser()).ReturnsAsync(userToken);

            // Mock user details
            var user = new Model.User { Id = 1 };
            _userMock.Setup(x => x.By_Id(userToken.Id)).ReturnsAsync(user);

            _profileDataMock.Setup(x => x.Get_Merchants(It.IsAny<String?>(), It.IsAny<String?>())).ReturnsAsync(
                new List<Model.Merchant>() {
                  new Model.Merchant { Id = 1, Merchant_Name="", Mid = "" },
                }
                );

            _profileDataMock.Setup(x => x.Transaction_By_Iotptrans_Id(It.IsAny<String?>())).ReturnsAsync(
                new List<Model.Iotp_Transaction>() {
                  new Model.Iotp_Transaction() { Iotptrans_Id ="" },
                }
                );

            //// Mock IOTP transaction ID
            //var iotpTransId = "TRANS123";
            //_profileDataMock.Setup(x => x.CreateProfileIotpTransId(It.IsAny<string>(), profileId, user.Id))
            //    .ReturnsAsync(iotpTransId);

            // Mock XML response
            // Arrange
            var xmlResponse = XDocument.Parse("<PayRespBlk><Status StatusType='Profile' ProcessState='CompletedOk' /></PayRespBlk>");

            var mockHttpMessageHandler = new Mock<HttpMessageHandler>();
            _httpClientMock.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(xmlResponse.ToString())
            });

            Model.Profile_Request profile_Request = new Model.Profile_Request()
            {
                Account_Id = 1,
                Card = null,
                Returns = Profile_Returns.Iotp_Transaction_Detail
            };

            // Act
            var result = await _profileXml.ProcessStoreXml(profile_Request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Object, Is.Not.Null);
        }

        [Test]
        public async Task ProcessStoreXml_ReturnsValidActionResult_Iotp_Transaction_Detail_WhenResponseNoStatus()
        {
            //// Arrange
            //var profileId = "PROFILE123";
            //var accountId = 456;

            // Mock user token
            var userToken = new Model.User { Id = 1 };
            _userTokenMock.Setup(x => x.GetUser()).ReturnsAsync(userToken);

            // Mock user details
            var user = new Model.User { Id = 1 };
            _userMock.Setup(x => x.By_Id(userToken.Id)).ReturnsAsync(user);

            _profileDataMock.Setup(x => x.Get_Merchants(It.IsAny<String?>(), It.IsAny<String?>())).ReturnsAsync(
                new List<Model.Merchant>() {
                  new Model.Merchant { Id = 1, Merchant_Name="", Mid = "" },
                }
                );

            _profileDataMock.Setup(x => x.Transaction_By_Iotptrans_Id(It.IsAny<String?>())).ReturnsAsync(
                new List<Model.Iotp_Transaction>() {
                  new Model.Iotp_Transaction() { Iotptrans_Id ="" },
                }
                );

            // Mock XML response
            // Arrange
            var xmlResponse = XDocument.Parse("<PayRespBlk></PayRespBlk>");

            _httpClientMock.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(xmlResponse.ToString())
            });

            Model.Profile_Request profile_Request = new Model.Profile_Request()
            {
                Account_Id = 1,
                Card = null,
                Returns = Profile_Returns.Iotp_Transaction_Detail
            };

            // Act
            var result = await _profileXml.ProcessStoreXml(profile_Request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.False);
        }

        [Test]
        public async Task ProcessStoreXml_ReturnsValidActionResult_Profile_Details_WhenResponseIsSuccessful()
        {
            //// Arrange
            //var profileId = "PROFILE123";
            //var accountId = 456;

            // Mock user token
            var userToken = new Model.User { Id = 1 };
            _userTokenMock.Setup(x => x.GetUser()).ReturnsAsync(userToken);

            // Mock user details
            var user = new Model.User { Id = 1 };
            _userMock.Setup(x => x.By_Id(userToken.Id)).ReturnsAsync(user);

            _profileDataMock.Setup(x => x.Get_Merchants(It.IsAny<String?>(), It.IsAny<String?>())).ReturnsAsync(
                new List<Model.Merchant>() {
                  new Model.Merchant { Id = 1, Merchant_Name="", Mid = "" },
                }
                );

            _profileDataMock.Setup(x => x.Transaction_By_Iotptrans_Id(It.IsAny<String?>())).ReturnsAsync(
                new List<Model.Iotp_Transaction>() {
                  new Model.Iotp_Transaction() { Iotptrans_Id ="" },
                }
                );
            _profileDataMock.Setup(x => x.By_Profile_Id(It.IsAny<string?>())).ReturnsAsync(
                new List<Model.Profile_Details>() {
                  new Model.Profile_Details() {  },
                }
                );

            //// Mock IOTP transaction ID
            //var iotpTransId = "TRANS123";
            //_profileDataMock.Setup(x => x.CreateProfileIotpTransId(It.IsAny<string>(), profileId, user.Id))
            //    .ReturnsAsync(iotpTransId);

            // Mock XML response
            // Arrange
            var xmlResponse = XDocument.Parse("<PayRespBlk><Status StatusType='Profile' ProcessState='CompletedOk' /></PayRespBlk>");

            _httpClientMock.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(xmlResponse.ToString())
            });

            Model.Profile_Request profile_Request = new Model.Profile_Request()
            {
                Account_Id = 1,
                Card = null,
                Returns = Profile_Returns.Profile_Details
            };

            // Act
            var result = await _profileXml.ProcessStoreXml(profile_Request);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Object, Is.Not.Null);
        }


        [Test]
        public async Task Make_PaymentXml_ReturnsValidActionResult_WhenResponseIsSuccessful()
        {
            // Arrange
            var profileRequest = new Model.Profile_Payment_Request
            {
                Profile_Id = "PROFILE123",
                Account_Id = 456,
                Customer = null,
                Merchant_Terminals = new List<Model.Profile_Payment_Merchant_Terminal>
                {
                    new Model.Profile_Payment_Merchant_Terminal { MID = "MID123", TID = "TID123", Amount = 100.00m }
                },
                Iotp_Trans_Id = "0123456789@test.com",
                 Merchant_Descriptor = "",
                  Phone ="",
                   Product_Descriptor="",
                   Service_Fee = true
            };

            _profileDataMock.Setup(p => p.Default_Service_Fee()).ReturnsAsync(new Default_Service_Fee() { Charge = (decimal?)2.25, MID="", TID="", Invoice_Charge_Type_Id="" });

            var userToken = new Model.User { Id = 1 };
            _userTokenMock.Setup(x => x.GetUser()).ReturnsAsync(userToken);

            var user = new Model.User { Id = 1 };
            _userMock.Setup(x => x.By_Id(userToken.Id)).ReturnsAsync(user);

            var iotpTransId = "TRANS123";
            _profileDataMock.Setup(x => x.CreateProfilePaymentIotpTransId(It.IsAny<string>(), profileRequest.Profile_Id, user.Id))
                .ReturnsAsync(iotpTransId);

            var xmlResponse = XDocument.Parse("<ProfileRespBlk><Status StatusType='Payment' ProcessState='CompletedOk' /></ProfileRespBlk>");
            _httpClientMock.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(xmlResponse.ToString())
            });

            // Act
            var result = await _profileXml.Make_PaymentXml(profileRequest);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.True);
            _userTokenMock.Verify(x => x.GetUser(), Times.Once);
            _profileDataMock.Verify(x => x.CreateProfilePaymentIotpTransId(It.IsAny<string>(), profileRequest.Profile_Id, user.Id), Times.Once);
        }

        [Test]
        public async Task Make_PaymentXml_ReturnsNull_WhenUserTokenIsInvalid()
        {
            // Arrange
            _userTokenMock.Setup(x => x.GetUser()).ReturnsAsync((Model.User)null);

            // Act
            var result = await _profileXml.Make_PaymentXml(new Model.Profile_Payment_Request
            {
                Profile_Id = "PROFILE123",
                Account_Id = 456
            });

            // Assert
            Assert.That(result, Is.Null);
            _userTokenMock.Verify(x => x.GetUser(), Times.Once);
        }

        [Test]
        public async Task Make_PaymentXml_ReturnsInvalidActionResult_WhenResponseFails()
        {
            // Arrange
            var profileRequest = new Model.Profile_Payment_Request
            {
                Profile_Id = "PROFILE123",
                Account_Id = 456,
                Customer = new Model.Iotp_Customer
                {
                    First_Name = "Jane",
                    Last_Name = "Smith"
                },
                Iotp_Trans_Id = "0123456789@test.com"
            };

            var iotp_Transaction_Detail_Card = new Model.Iotp_Transaction_Detail_Card
            {
                Account_Type_Id = 1,
                Authorization_Code = "1234",
                Card_Holder_Name = profileRequest.Customer.First_Name + " " + profileRequest.Customer.Last_Name,
                Expiration = DateTime.Parse("1/1/2027"),
                Id = 1,
                Iotp_Transaction_Id = 1,
                Number = "4111xx1111",
                Processor_Reference= "1234",
                Settlement_Date = null,
                Time_Stamp = DateTime.Now,
                Token = "",
                User_Id_Stamp = 0
            };

            var userToken = new Model.User { Id = 1 };
            _userTokenMock.Setup(x => x.GetUser()).ReturnsAsync(userToken);

            var user = new Model.User { Id = 1 };
            _userMock.Setup(x => x.By_Id(userToken.Id)).ReturnsAsync(user);

            var iotpTransId = "TRANS456";
            _profileDataMock.Setup(x => x.CreateProfilePaymentIotpTransId(It.IsAny<string>(), profileRequest.Profile_Id, user.Id))
                .ReturnsAsync(iotpTransId);
            _profileDataMock.Setup(x => x.Get_Card(It.IsAny<string?>(), profileRequest.Profile_Id, user.Id))
                .ReturnsAsync(iotp_Transaction_Detail_Card);

            var xmlResponse = XDocument.Parse("<ProfileRespBlk><Status StatusType='Payment' ProcessState='Failed' /></ProfileRespBlk>");
            _httpClientMock.Setup(x => x.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(new System.Net.Http.HttpResponseMessage
            {
                StatusCode = System.Net.HttpStatusCode.OK,
                Content = new System.Net.Http.StringContent(xmlResponse.ToString())
            });

            // Act
            var result = await _profileXml.Make_PaymentXml(profileRequest);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.False);
            _userTokenMock.Verify(x => x.GetUser(), Times.Once);
            _profileDataMock.Verify(x => x.CreateProfilePaymentIotpTransId(It.IsAny<string>(), profileRequest.Profile_Id, user.Id), Times.Once);
        }
    }
}