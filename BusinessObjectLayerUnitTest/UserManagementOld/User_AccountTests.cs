//using NUnit.Framework;
//using Moq;
//using System.Threading.Tasks;
//using BusinessObjectLayer.UserManagement;
//using BusinessObjectLayer.Login;
//using BusinessObjectLayer.Security;
//using BusinessObjectLayer.UserAccount;
//using Microsoft.Extensions.Logging;
//using Microsoft.Extensions.Configuration;

//namespace BusinessObjectLayerUnitTest.UserManagement
//{
//    [TestFixture]
//    public class User_AccountTests
//    {
//        private User_Account user_Account;
//        private Mock<IUser> mockUser;
//        private Mock<IContact> mockContact;
//        private Mock<IUserToken> mockUserToken;
//        private Mock<IApplication_Email> mockApplicationEmail;
//        private Mock<IConfiguration> mockConfiguration;
//        private Mock<IEmailSender> mockEmailSender;
//        private Mock<IUser_Merchant> mockUserMerchant;
//        private Mock<IUser_Terminal> mockUserTerminal;
//        private Mock<IUser_Password_Reset> mockUserPasswordReset;
//        private Mock<IPasswordReset> mockPasswordReset;
//        private Mock<IPassword_Expiration> mockPasswordExpiration;
//        private Mock<IUser_Password> mockUserPassword;
//        private Mock<IUser_Payload> mockUserPayload;
//        private Mock<ILogger<User_Account>> mockLogger;
//        private Mock<IApplication_Message> mockApplicationMessage;

//        [SetUp]
//        public void Setup()
//        {
//            mockUser = new Mock<IUser>();
//            mockContact = new Mock<IContact>();
//            mockUserToken = new Mock<IUserToken>();
//            mockApplicationEmail = new Mock<IApplication_Email>();
//            mockConfiguration = new Mock<IConfiguration>();
//            mockEmailSender = new Mock<IEmailSender>();
//            mockUserMerchant = new Mock<IUser_Merchant>();
//            mockUserTerminal = new Mock<IUser_Terminal>();
//            mockUserPasswordReset = new Mock<IUser_Password_Reset>();
//            mockPasswordReset = new Mock<IPasswordReset>();
//            mockPasswordExpiration = new Mock<IPassword_Expiration>();
//            mockUserPassword = new Mock<IUser_Password>();
//            mockUserPayload = new Mock<IUser_Payload>();
//            mockLogger = new Mock<ILogger<User_Account>>();
//            mockApplicationMessage = new Mock<IApplication_Message>();

//            user_Account = new User_Account(
//                mockUserToken.Object,
//                mockUserPasswordReset.Object,
//                mockUser.Object,
//                mockContact.Object,
//                mockConfiguration.Object,
//                mockApplicationEmail.Object,
//                mockEmailSender.Object,
//                mockUserMerchant.Object,
//                mockUserTerminal.Object,
//                mockPasswordReset.Object,
//                mockPasswordExpiration.Object,
//                mockUserPassword.Object,
//                mockUserPayload.Object,
//                mockLogger.Object,
//                mockApplicationMessage.Object);
//        }

//        [Test]
//        public async Task Current_ShouldReturnNull_WhenUserNotAuthenticated()
//        {
//            // Arrange
//            mockUserToken.Setup(x => x.GetUser()).ReturnsAsync((Model.User)null);

//            // Act
//            var result = await user_Account.Current();

//            // Assert            
//            Assert.IsNull(result);
//            mockLogger.Verify(x => x.LogInformation("Current user is not authenticated."), Times.Once);
//        }

//        [Test]
//        public async Task Current_ShouldReturnUserAccount_WhenUserIsAuthenticated()
//        {
//            // Arrange
//            var testUser = new Model.User { Id = 1 };
//            var testUserAccount = new Model.User_Account { Id = 1 };

//            mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(testUser);
//            mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(testUser);
//            mockUserPayload.Setup(x => x.GetUser(It.IsAny<int>())).ReturnsAsync(new UserPayload());

//            // Act
//            var result = await user_Account.Current();

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.AreEqual(testUserAccount.Id, result.Id);
//        }

//        [Test]
//        public async Task Sign_Up_ShouldReturnInvalidResult_WhenUserExists()
//        {
//            // Arrange
//            var userAccount = new Model.User_Account { Email = "test@example.com" };
//            mockUser.Setup(x => x.By_UserId_Email(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(new Model.User { Id = 1 });
//            mockApplicationMessage.Setup(x => x.Sign_Up_Account_Exists()).ReturnsAsync(new Model.Application_Message { Message = "User already exists." });

//            // Act
//            var result = await user_Account.Sign_Up(userAccount);

//            // Assert
//            Assert.IsFalse(result.Valid);
//            Assert.AreEqual("User already exists.", result.Message);
//        }

//        [Test]
//        public async Task Sign_Up_ShouldReturnValidResult_WhenUserDoesNotExist()
//        {
//            // Arrange
//            var userAccount = new Model.User_Account { Email = "test@example.com" };
//            mockUser.Setup(x => x.By_UserId_Email(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync((Model.User)null);
//            mockConfiguration.Setup(x => x.Default_Role()).ReturnsAsync(new Model.Configuration { Value = "1" });
//            mockUser.Setup(x => x.Save(It.IsAny<Model.User>())).ReturnsAsync(new Model.User { Id = 1 });
//            mockApplicationMessage.Setup(x => x.Sign_Up_Account_Created()).ReturnsAsync(new Model.Application_Message { Message = "User account created." });

//            // Act
//            var result = await user_Account.Sign_Up(userAccount);

//            // Assert
//            Assert.IsTrue(result.Valid);
//            Assert.AreEqual("User account created.", result.Message);
//        }

//        [Test]
//        public async Task Save_ShouldReturnValidResult_WhenUserIsSavedSuccessfully()
//        {
//            // Arrange
//            var userAccount = new Model.User_Account { Email = "test@example.com" };
//            var currentUser = new Model.User { Id = 1 };

//            mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(currentUser);
//            mockUser.Setup(x => x.Save(It.IsAny<Model.User>())).ReturnsAsync(new Model.User { Id = 1 });

//            // Act
//            var result = await user_Account.Save(userAccount);

//            // Assert
//            Assert.IsTrue(result.Valid);
//            Assert.AreEqual(userAccount, result.Object);
//        }

//        [Test]
//        public async Task Reset_Password_ShouldReturnValidResult_WhenPasswordIsResetSuccessfully()
//        {
//            // Arrange
//            var userAccount = new Model.Password_Reset { Id = 1 };
//            var currentUser = new Model.User { Id = 1 };
//            var contact = new Model.Contact { Email = "test@example.com" };

//            mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(currentUser);
//            mockUser.Setup(x => x.By_Id(It.IsAny<int>())).ReturnsAsync(currentUser);
//            mockContact.Setup(x => x.By_User_Id(It.IsAny<int>())).ReturnsAsync(contact);

//            // Act
//            var result = await user_Account.Reset_Password(userAccount);

//            // Assert
//            Assert.IsTrue(result.Valid);
//        }
//    }
//}
