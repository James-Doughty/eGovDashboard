using NUnit.Framework;
using BusinessObjectLayer.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Moq;
using Microsoft.AspNetCore.Http;
using BusinessObjectLayer.UserManagement;
using BusinessObjectLayer.Security;
using System.Diagnostics.CodeAnalysis;
using Model.UserInstance;
using Model;
using Microsoft.Extensions.Logging;
using DataAccessLayer;
using Microsoft.Extensions.Primitives;
using BusinessObjectLayer.Security.JWT;
using Newtonsoft.Json.Linq;
using Twilio.Jwt.AccessToken;

namespace BusinessObjectLayer.Login.Tests
{
    [TestFixture]
    public class NewAccountTests
    {
        private Mock<IUser> _mockUser;
        private Mock<IApplication_Message> _mockApplicationMessage;
        private Mock<IUserToken> _mockUserToken;
        private Mock<IUser_Password_Reset> _mockUserPasswordReset;
        private Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private Mock<IUser_Account> _mockUserAccount;
        private Mock<DataAccessLayer.IContact> _mockContact;
        private NewAccount _newAccount;

        [SetUp]
        public void Setup()
        {
            _mockUser = new Mock<IUser>();
            _mockApplicationMessage = new Mock<IApplication_Message>();
            _mockUserToken = new Mock<IUserToken>();
            _mockUserPasswordReset = new Mock<IUser_Password_Reset>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _mockUserAccount = new Mock<IUser_Account>();
            _mockContact = new Mock<DataAccessLayer.IContact>();

            _newAccount = new NewAccount(
                _mockHttpContextAccessor.Object,
                _mockUser.Object,
                _mockUserToken.Object,
                _mockApplicationMessage.Object,
                _mockUserPasswordReset.Object,
                _mockUserAccount.Object,
                _mockContact.Object
            );
        }

        [Test]
        public async Task ValidateToken_ReturnsValidUserToken_WhenTokenIsValid()
        {
            // Arrange
            string token = "validToken";
            var decodedToken = "decodedToken";
            var userId = new Model.User { Id = 1 };
            var userPasswordReset = new Model.User_Password_Reset { Active = true };
            var user = new Model.User { User_Status_Id = (int)User_StatusList.Request_Pending };
            var generatedToken = (token: "newToken", expiration: DateTime.UtcNow.AddHours(1));
            var httpContext = new DefaultHttpContext();

            _mockUserToken.Setup(ut => ut.ValidateToken(It.IsAny<string>())).ReturnsAsync(true);
            _mockUserToken.Setup(ut => ut.GetUser(It.IsAny<string>())).ReturnsAsync(userId);
            _mockUserPasswordReset.Setup(ur => ur.By_User_ID_Active(userId.Id)).ReturnsAsync(userPasswordReset);
            _mockUser.Setup(u => u.By_Id(userId.Id)).ReturnsAsync(user);
            _mockUserToken.Setup(ut => ut.GenerateToken(user)).ReturnsAsync(generatedToken);
            _mockHttpContextAccessor.Setup(h => h.HttpContext).Returns(httpContext);

            // Act
            var result = await _newAccount.ValidateToken(Convert.ToBase64String(Encoding.UTF8.GetBytes(token)));

            // Assert
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Expiration, Is.EqualTo(generatedToken.expiration));
            Assert.That(httpContext.Response.Headers["Authorization"], Is.EqualTo($"Bearer {generatedToken.token}"));
        }

        [Test]
        public async Task ValidateToken_ReturnsInvalidUserToken_WhenUserStatusIsInvalid()
        {
            // Arrange
            string token = "validToken";
            var decodedToken = "decodedToken";
            var userId = new Model.User { Id = 1 };
            var userPasswordReset = new Model.User_Password_Reset { Active = true };
            var user = new Model.User { User_Status_Id = (int)User_StatusList.Active }; // An invalid status for this scenario
            var applicationMessage = new Model.Application_Message { Message = "Invalid user status" };

            _mockUserToken.Setup(ut => ut.ValidateToken(It.IsAny<string>())).ReturnsAsync(true);
            _mockUserToken.Setup(ut => ut.GetUser(It.IsAny<string>())).ReturnsAsync(userId);
            _mockUserPasswordReset.Setup(ur => ur.By_User_ID_Active(userId.Id)).ReturnsAsync(userPasswordReset);
            _mockUser.Setup(u => u.By_Id(userId.Id)).ReturnsAsync(user);
            _mockApplicationMessage.Setup(am => am.Password_Reset___Invalid_User_Status()).ReturnsAsync(applicationMessage);

            // Act
            var result = await _newAccount.ValidateToken(Convert.ToBase64String(Encoding.UTF8.GetBytes(token)));

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo(applicationMessage.Message));
        }


        [Test]
        public async Task Get_User_ReturnsNewUserAccount_WhenUserIsFound()
        {
            // Arrange
            var userId = new Model.User { Id = 1 };
            var user = new Model.User { Id = 1, User_Status_Id = (int)User_StatusList.Request_Pending };
            var contact = new Model.Contact { First = "John", Last = "Doe" };
            var userAccount = new Model.User_Account { User_Status_Id = (int)User_StatusList.Request_Pending };

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);
            _mockUserAccount.Setup(ua => ua.By_Id(It.IsAny<Model.User_Account>())).ReturnsAsync(userAccount);
            _mockContact.Setup(c => c.By_User_Id(userId.Id)).ReturnsAsync(contact);

            // Act
            var result = await _newAccount.Get_User();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.FirstName, Is.EqualTo(contact.First));
            Assert.That(result.LastName, Is.EqualTo(contact.Last));
        }

        [Test]
        public async Task Save_ReturnsValidActionResult_WhenUserIsSaved()
        {
            // Arrange
            var newUserAccount = new New_User_Account { Id = 1, Password = "password" };
            var userPasswordReset = new Model.User_Password_Reset { Active = true };
            var user = new Model.User { Id = 1, ConfigurationSettings = new Model.UserInstance.Configuration { Account = new Model.UserInstance.Account() } };
            var savedUser = new Model.User();
            var applicationMessage = new Model.Application_Message { Message = "User saved" };

            _mockUserPasswordReset.Setup(ur => ur.By_User_ID_Active(newUserAccount.Id)).ReturnsAsync(userPasswordReset);
            _mockUser.Setup(u => u.By_Id(newUserAccount.Id)).ReturnsAsync(user);
            _mockUser.Setup(u => u.Save(It.IsAny<Model.User>())).ReturnsAsync(savedUser);
            _mockUserPasswordReset.Setup(ur => ur.Save(It.IsAny<Model.User_Password_Reset>())).ReturnsAsync(userPasswordReset);
            _mockApplicationMessage.Setup(am => am.New_User___Save()).ReturnsAsync(applicationMessage);

            // Act
            var result = await _newAccount.Save(newUserAccount);

            // Assert
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Message, Is.EqualTo(applicationMessage.Message));
        }

        [Test]
        public async Task Save_InitializesAccountProperties_WhenTheyAreNull()
        {
            // Arrange
            var newUserAccount = new Model.New_User_Account { Id = 1, Password = "password" };
            var userPasswordReset = new Model.User_Password_Reset { Active = true };
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration { Account = new Account() {
                 FailedAttempts = null,
                  Forms = null,
                   Google = null,
                    Microsoft = null,
                } }
            };
            var savedUser = new Model.User();
            var applicationMessage = new Model.Application_Message { Message = "User saved" };

            _mockUserPasswordReset.Setup(ur => ur.By_User_ID_Active(newUserAccount.Id)).ReturnsAsync(userPasswordReset);
            _mockUser.Setup(u => u.By_Id(newUserAccount.Id)).ReturnsAsync(user);
            _mockUser.Setup(u => u.Save(It.IsAny<Model.User>())).ReturnsAsync(savedUser);
            _mockUserPasswordReset.Setup(ur => ur.Save(It.IsAny<Model.User_Password_Reset>())).ReturnsAsync(userPasswordReset);
            _mockApplicationMessage.Setup(am => am.New_User___Save()).ReturnsAsync(applicationMessage);

            // Act
            var result = await _newAccount.Save(newUserAccount);

            // Assert
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Message, Is.EqualTo(applicationMessage.Message));
            Assert.That(user.ConfigurationSettings.Account, Is.Not.Null);
            Assert.That(user.ConfigurationSettings.Account.Google, Is.Not.Null);
            Assert.That(user.ConfigurationSettings.Account.Microsoft, Is.Not.Null);
            Assert.That(user.ConfigurationSettings.Account.Forms, Is.Not.Null);
        }

        [Test]
        public async Task Save_InitializesAccountProperties_WhenAccountIsNull()
        {
            // Arrange
            var newUserAccount = new Model.New_User_Account { Id = 1, Password = "password" };
            var userPasswordReset = new Model.User_Password_Reset { Active = true };
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = null
                }
            };
            var savedUser = new Model.User();
            var applicationMessage = new Model.Application_Message { Message = "User saved" };

            _mockUserPasswordReset.Setup(ur => ur.By_User_ID_Active(newUserAccount.Id)).ReturnsAsync(userPasswordReset);
            _mockUser.Setup(u => u.By_Id(newUserAccount.Id)).ReturnsAsync(user);
            _mockUser.Setup(u => u.Save(It.IsAny<Model.User>())).ReturnsAsync(savedUser);
            _mockUserPasswordReset.Setup(ur => ur.Save(It.IsAny<Model.User_Password_Reset>())).ReturnsAsync(userPasswordReset);
            _mockApplicationMessage.Setup(am => am.New_User___Save()).ReturnsAsync(applicationMessage);

            // Act
            var result = await _newAccount.Save(newUserAccount);

            // Assert
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Message, Is.EqualTo(applicationMessage.Message));
            Assert.That(user.ConfigurationSettings.Account, Is.Not.Null);
            Assert.That(user.ConfigurationSettings.Account.Google, Is.Not.Null);
            Assert.That(user.ConfigurationSettings.Account.Microsoft, Is.Not.Null);
            Assert.That(user.ConfigurationSettings.Account.Forms, Is.Not.Null);
        }

        [Test]
        public async Task Save_SetsGoogleAccountProperties_WhenUserIdIsNotNullAndNotEmpty()
        {
            // Arrange
            var newUserAccount = new New_User_Account
            {
                Id = 1,
                Password = "password",
                UserId = "googleUserId",
                Email = "user@example.com"
            };
            var userPasswordReset = new Model.User_Password_Reset { Active = true };
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        Google = new Model.UserInstance.Google()
                    }
                }
            };
            var savedUser = new Model.User();
            var applicationMessage = new Model.Application_Message { Message = "User saved" };

            _mockUserPasswordReset.Setup(ur => ur.By_User_ID_Active(newUserAccount.Id)).ReturnsAsync(userPasswordReset);
            _mockUser.Setup(u => u.By_Id(newUserAccount.Id)).ReturnsAsync(user);
            _mockUser.Setup(u => u.Save(It.IsAny<Model.User>())).ReturnsAsync(savedUser);
            _mockUserPasswordReset.Setup(ur => ur.Save(It.IsAny<Model.User_Password_Reset>())).ReturnsAsync(userPasswordReset);
            _mockApplicationMessage.Setup(am => am.New_User___Save()).ReturnsAsync(applicationMessage);

            // Act
            var result = await _newAccount.Save(newUserAccount);

            // Assert
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Message, Is.EqualTo(applicationMessage.Message));
            Assert.That(user.ConfigurationSettings.Account.Google.EmailVerified, Is.True);
            Assert.That(user.ConfigurationSettings.Account.Google.Email, Is.EqualTo(newUserAccount.Email));
            Assert.That(user.ConfigurationSettings.Account.Google.UserId, Is.EqualTo(newUserAccount.UserId));
        }

        [Test]
        public async Task Save_SetsMicrosoftAccountProperties_WhenTIDAndOIDAreNotNullAndNotEmpty()
        {
            // Arrange
            var newUserAccount = new New_User_Account
            {
                Id = 1,
                Password = "password",
                TID = "microsoftTid",
                OID = "microsoftOid"
            };
            var userPasswordReset = new Model.User_Password_Reset { Active = true };
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        Microsoft = new Model.UserInstance.Microsoft()
                    }
                }
            };
            var savedUser = new Model.User();
            var applicationMessage = new Model.Application_Message { Message = "User saved" };

            _mockUserPasswordReset.Setup(ur => ur.By_User_ID_Active(newUserAccount.Id)).ReturnsAsync(userPasswordReset);
            _mockUser.Setup(u => u.By_Id(newUserAccount.Id)).ReturnsAsync(user);
            _mockUser.Setup(u => u.Save(It.IsAny<Model.User>())).ReturnsAsync(savedUser);
            _mockUserPasswordReset.Setup(ur => ur.Save(It.IsAny<Model.User_Password_Reset>())).ReturnsAsync(userPasswordReset);
            _mockApplicationMessage.Setup(am => am.New_User___Save()).ReturnsAsync(applicationMessage);

            // Act
            var result = await _newAccount.Save(newUserAccount);

            // Assert
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Message, Is.EqualTo(applicationMessage.Message));
            Assert.That(user.ConfigurationSettings.Account.Microsoft.TID, Is.EqualTo(newUserAccount.TID));
            Assert.That(user.ConfigurationSettings.Account.Microsoft.OID, Is.EqualTo(newUserAccount.OID));
            Assert.That(user.ConfigurationSettings.Account.Microsoft.EmailVerified, Is.True);
        }

    }
}
