//using NUnit.Framework;
//using Moq;
//using Microsoft.Extensions.Options;
//using System;
//using System.Collections.Generic;
//using System.Net;
//using System.Net.Http;
//using System.Threading.Tasks;
//using System.Xml.Linq;
//using BusinessObjectLayer;
//using BusinessObjectLayer.Security;
//using Model;

//namespace BusinessObjectLayer.Tests
//{
//    [TestFixture]
//    public class Profile_XML_Tests
//    {
//        private Mock<IUserToken> mockUserToken;
//        private Mock<IUser> mockUser;
//        private Mock<IProfile_Data> mockProfileData;
//        private Mock<IOptions<Egov_Configuration>> mockEgovConfiguration;
//        private Mock<IHttpClient> mockHttpClient;
//        private Profile_XML profileXml;

//        [SetUp]
//        public void SetUp()
//        {
//            mockUserToken = new Mock<IUserToken>();
//            mockUser = new Mock<IUser>();
//            mockProfileData = new Mock<IProfile_Data>();
//            mockEgovConfiguration = new Mock<IOptions<Egov_Configuration>>();
//            mockHttpClient = new Mock<IHttpClient>();

//            mockEgovConfiguration.Setup(e => e.Value).Returns(new Egov_Configuration
//            {
//                Processor = "http://mockprocessor.com",
//                XML = new Model.XML_Configuration
//                {
//                    Store = "path/to/store.xml",
//                    Payment = "path/to/payment.xml",
//                    Unstore = "path/to/unstore.xml"
//                }
//            });

//            profileXml = new Profile_XML(mockUserToken.Object, mockUser.Object, mockProfileData.Object, mockEgovConfiguration.Object, mockHttpClient.Object);
//        }

//        [Test]
//        public async Task ProcessUnStoreXml_ShouldReturnValidResult_WhenSuccessful()
//        {
//            var userId = 1;
//            var user = new Model.User { Id = userId };
//            var profileId = "profileId";
//            var accountId = 1;

//            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
//            mockUser.Setup(u => u.By_Id(userId)).ReturnsAsync(user);
//            mockProfileData.Setup(pd => pd.CreateProfileIotpTransId(null, profileId, userId)).ReturnsAsync("IotpTransId");
//            mockProfileData.Setup(pd => pd.Delete_By_Profile_Id_Account_Id(profileId, accountId, userId)).Returns(() => true);
//            mockProfileData.Setup(pd => pd.By_Profile_Id(profileId)).ReturnsAsync(new List<Model.Profile_Details>() { new Model.Profile_Details() });

//            var responseMessage = new HttpResponseMessage
//            {
//                StatusCode = HttpStatusCode.OK,
//                Content = new StringContent("<DeleteRespBlk><Status StatusType='Profile' ProcessState='CompletedOk' StatusDesc='Success' CompletionCode='0'/></DeleteRespBlk>")
//            };
//            mockHttpClient.Setup(h => h.Client().PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(responseMessage);

//            var result = await profileXml.ProcessUnStoreXml(profileId, accountId);

//            Assert.That(result, Is.Not.Null);
//            Assert.That(result.Valid, Is.True);
//        }

//        [Test]
//        public async Task Make_PaymentXml_ShouldReturnValidResult_WhenSuccessful()
//        {
//            var userId = 1;
//            //var userToken = new UserToken { Id = userId };
//            var user = new Model.User { Id = userId };
//            var profileRequest = new Profile_Payment_Request { Profile_Id = "profileId", Account_Id = 1 };

//            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
//            mockUser.Setup(u => u.By_Id(userId)).ReturnsAsync(user);
//            mockProfileData.Setup(pd => pd.Get_Customer(null, profileRequest.Profile_Id, profileRequest.Account_Id)).ReturnsAsync(new Iotp_Customer());
//            mockProfileData.Setup(pd => pd.Get_Card(null, profileRequest.Profile_Id, profileRequest.Account_Id)).ReturnsAsync(new Iotp_Transaction_Detail_Card());
//            mockProfileData.Setup(pd => pd.CreateProfilePaymentIotpTransId(profileRequest.Iotp_Trans_Id, profileRequest.Profile_Id, userId)).ReturnsAsync("IotpTransId");

//            var responseMessage = new HttpResponseMessage
//            {
//                StatusCode = HttpStatusCode.OK,
//                Content = new StringContent("<PayRespBlk><Status StatusType='Profile' ProcessState='CompletedOk' StatusDesc='Success' CompletionCode='0'/></PayRespBlk>")
//            };
//            mockHttpClient.Setup(h => h.Client().PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(responseMessage);

//            var result = await profileXml.Make_PaymentXml(profileRequest);

//            Assert.That(result, Is.Not.Null);
//            Assert.That(result.Valid, Is.True);
//            Assert.That(result.Message, Is.EqualTo("Success"));
//        }

//        [Test]
//        public async Task ProcessStoreXml_ShouldReturnValidResult_WhenSuccessful()
//        {
//            var userId = 1;
//            //var userToken = new UserToken { Id = userId };
//            var user = new Model.User { Id = userId };
//            var profileRequest = new Profile_Request { Profile_Id = "profileId", Account_Id = 1 };

//            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
//            mockUser.Setup(u => u.By_Id(userId)).ReturnsAsync(user);
//            mockProfileData.Setup(pd => pd.Get_Customer(profileRequest.Iotp_Trans_Id, profileRequest.Profile_Id, profileRequest.Account_Id)).ReturnsAsync(new Iotp_Customer());
//            mockProfileData.Setup(pd => pd.Get_Card(profileRequest.Iotp_Trans_Id, profileRequest.Profile_Id, profileRequest.Account_Id)).ReturnsAsync(new Iotp_Transaction_Detail_Card());
//            mockProfileData.Setup(pd => pd.Get_Merchants(profileRequest.Iotp_Trans_Id, profileRequest.Profile_Id)).ReturnsAsync(new List<Model.Merchant>());
//            mockProfileData.Setup(pd => pd.CreateProfileIotpTransId(profileRequest.Iotp_Trans_Id, profileRequest.Profile_Id, userId)).ReturnsAsync("IotpTransId");
//            mockProfileData.Setup(pd => pd.Transaction_By_Iotptrans_Id("IotpTransId")).ReturnsAsync(new List<Iotp_Transaction> { new Iotp_Transaction() });

//            var responseMessage = new HttpResponseMessage
//            {
//                StatusCode = HttpStatusCode.OK,
//                Content = new StringContent("<ProfileRespBlk><Status StatusType='Profile' ProcessState='CompletedOk' StatusDesc='Success' CompletionCode='0'/></ProfileRespBlk>")
//            };
//            mockHttpClient.Setup(h => h.Client().PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>())).ReturnsAsync(responseMessage);

//            var result = await profileXml.ProcessStoreXml(profileRequest);

//            Assert.That(result, Is.Not.Null);
//            Assert.That(result.Valid, Is.True);
//        }
//    }
//}
