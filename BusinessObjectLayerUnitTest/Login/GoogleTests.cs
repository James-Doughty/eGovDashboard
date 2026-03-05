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
using Microsoft.Extensions.Primitives;
using BusinessObjectLayer.Security.JWT;
using Newtonsoft.Json.Linq;
using Twilio.Jwt.AccessToken;
using System.Configuration;

namespace BusinessObjectLayer.Login.Tests
{
    [TestFixture]
    public class GoogleTests
    {
        private Mock<DataAccessLayer.IUser> _mockUser;
        private Mock<IApplication_Message> _mockApplicationMessage;
        private Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private Mock<IUserToken> _mockUserToken;
        private Mock<ILogging> _mockLogging;
        private Mock<ILogger<Google>> _mockLogger;
        private Google _google;

        [SetUp]
        public void Setup()
        {
            _mockUser = new Mock<DataAccessLayer.IUser>();
            _mockApplicationMessage = new Mock<IApplication_Message>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _mockUserToken = new Mock<IUserToken>();
            _mockLogging = new Mock<ILogging>();
            _mockLogger = new Mock<ILogger<Google>>();

            _google = new Google(
                _mockUser.Object,
                _mockApplicationMessage.Object,
                _mockHttpContextAccessor.Object,
                _mockUserToken.Object,
                _mockLogging.Object,
                _mockLogger.Object
            );
        }

        [Test]
        public async Task Validate_WithNullCredentials_ReturnsErrorMessage()
        {
            // Arrange
            var login = new Google_Login { UserId = null, Email = null };
            var errorMessage = "User does not exist.";
            _mockApplicationMessage.Setup(m => m.Login_Screen_User_Does_Not_Exists(It.IsAny<string>()))
                .ReturnsAsync(new Model.Application_Message { Message = errorMessage });

            // Act
            var result = await _google.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo(errorMessage));
        }

        [Test]
        public async Task Validate_WithEmptyCredentials_ReturnsErrorMessage()
        {
            // Arrange
            var login = new Google_Login { UserId = "", Email = "" };
            var errorMessage = "User does not exist.";
            _mockApplicationMessage.Setup(m => m.Login_Screen_User_Does_Not_Exists(It.IsAny<string>()))
                .ReturnsAsync(new Model.Application_Message { Message = errorMessage });

            // Act
            var result = await _google.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo(errorMessage));
        }

        [Test]
        public async Task Validate_WithValidUser_ReturnsValidUserToken()
        {
            // Arrange
            var login = new Google_Login { UserId = "validUserId", Email = "validEmail@example.com" };
            var user = new Model.User
            {
                Id = 1,
                User_Status_Id = (int)User_StatusList.Active,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        Google = new Model.UserInstance.Google
                        {
                            Email = "validEmail@example.com",
                            UserId = "validUserId"
                        }
                    }
                }
            };
            var headers = new HeaderDictionary();

            var token = (token: "validToken", expiration: DateTime.UtcNow.AddHours(1));

            _mockUser.Setup(m => m.By_UserId_Email(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            _mockUserToken.Setup(m => m.GenerateToken(It.IsAny<Model.User>())).ReturnsAsync(() => token);
            _mockHttpContextAccessor.Setup(m => m.HttpContext.Response.Headers).Returns(headers);

            // Act
            var result = await _google.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.True);
            Assert.That(headers["Authorization"], Is.EqualTo($"Bearer {token.token}"));
        }

        [Test]
        public async Task Validate_WithInvalidUser_ReturnsErrorMessage()
        {
            var user = new Model.User
            {
                Id = null
            };
            // Arrange
            var login = new Google_Login { UserId = "invalidUserId", Email = "invalidEmail@example.com" };
            var errorMessage = "User does not exist.";
            _mockUser.Setup(m => m.By_UserId_Email(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            _mockApplicationMessage.Setup(m => m.Login_Screen_User_Does_Not_Exists(It.IsAny<string>()))
                .ReturnsAsync(new Model.Application_Message { Message = errorMessage });

            // Act
            var result = await _google.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo(errorMessage));
        }

        [Test]
        public async Task Validate_User_ExceptionThrown_ReturnsErrorMessage()
        {
            // Arrange
            var login = new Google_Login { UserId = "validUserId", Email = "testEmail@example.com" };
            var errorMessage = "User does not exist.";
            _mockUser.Setup(m => m.By_UserId_Email(It.IsAny<string>(), It.IsAny<string>())).ThrowsAsync(new Exception("An error occurred while validating Google user."));
            _mockApplicationMessage.Setup(m => m.Login_Screen_User_Does_Not_Exists(It.IsAny<string>()))
                .ReturnsAsync(new Model.Application_Message { Message = errorMessage });

            // Act
            var result = await _google.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo("User does not exist."));
        }

        [Test]
        public async Task Validate_ExceptionThrown_ReturnsErrorMessage()
        {
            // Arrange
            var login = new Google_Login { UserId = "validUserId", Email = "testEmail@example.com" };
            var errorMessage = "User does not exist.";
            _mockUser.Setup(m => m.By_UserId_Email(It.IsAny<string>(), It.IsAny<string>())).ThrowsAsync(new Exception("An error occurred while validating Google user."));
            _mockApplicationMessage.Setup(m => m.Login_Screen_User_Does_Not_Exists(It.IsAny<string>()))
                .ThrowsAsync(new Exception("An error occurred while validating Google user."));

            // Act
            var result = await _google.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo("An error occurred while validating Google user."));
        }

        [Test]
        public async Task Validate_UserStatusDisabled_ReturnsDisabledMessage()
        {
            // Arrange
            var login = new Google_Login { UserId = "validUserId", Email = "testEmail@example.com" };
            var user = new Model.User
            {
                Id = 1,
                User_Status_Id = (int)User_StatusList.Disabled,
                ConfigurationSettings = new Model.UserInstance.Configuration()
            };
            var errorMessage = "User is disabled.";

            _mockUser.Setup(m => m.By_UserId_Email(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            _mockApplicationMessage.Setup(m => m.Login_Screen_User_Status_Disabled(It.IsAny<string>()))
                .ReturnsAsync(new Model.Application_Message { Message = errorMessage });

            // Act
            var result = await _google.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo(errorMessage));
        }

        [Test]
        public async Task Validate_UserStatusInactive_ReturnsInactiveMessage()
        {
            // Arrange
            var login = new Google_Login { UserId = "validUserId", Email = "testEmail@example.com" };
            var user = new Model.User
            {
                Id = 1,
                User_Status_Id = (int)User_StatusList.Inactive,
                ConfigurationSettings = new Model.UserInstance.Configuration()
            };
            var errorMessage = "User is inactive.";

            _mockUser.Setup(m => m.By_UserId_Email(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            _mockApplicationMessage.Setup(m => m.Login_Screen_User_Status_Inactive(It.IsAny<string>()))
                .ReturnsAsync(new Model.Application_Message { Message = errorMessage });

            // Act
            var result = await _google.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo(errorMessage));
        }

        [Test]
        public async Task Validate_UserStatusLockedOut_ReturnsLockedOutMessage()
        {
            // Arrange
            var login = new Google_Login { UserId = "validUserId", Email = "testEmail@example.com" };
            var user = new Model.User
            {
                Id = 1,
                User_Status_Id = (int)User_StatusList.Locked_Out,
                ConfigurationSettings = new Model.UserInstance.Configuration()
            };
            var errorMessage = "User is locked out.";

            _mockUser.Setup(m => m.By_UserId_Email(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            _mockApplicationMessage.Setup(m => m.Login_Screen_User_Status_Locked_Out(It.IsAny<string>()))
                .ReturnsAsync(new Model.Application_Message { Message = errorMessage });

            // Act
            var result = await _google.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo(errorMessage));
        }

        [Test]
        public async Task Validate_UserStatusRequestPending_ReturnsRequestPendingMessage()
        {
            // Arrange
            var login = new Google_Login { UserId = "validUserId", Email = "testEmail@example.com" };
            var user = new Model.User
            {
                Id = 1,
                User_Status_Id = (int)User_StatusList.Request_Pending,
                ConfigurationSettings = new Model.UserInstance.Configuration()
            };
            var errorMessage = "User request is pending.";

            _mockUser.Setup(m => m.By_UserId_Email(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            _mockApplicationMessage.Setup(m => m.Login_Screen_User_Status_Request_Pending(It.IsAny<string>()))
                .ReturnsAsync(new Model.Application_Message { Message = errorMessage });

            // Act
            var result = await _google.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo(errorMessage));
        }

        [Test]
        public async Task Validate_UserStatusDefault_ReturnsGenericMessage()
        {
            // Arrange
            var login = new Google_Login { UserId = "validUserId", Email = "testEmail@example.com" };
            var user = new Model.User
            {
                Id = 1,
                User_Status_Id = -1, // Status that doesn't match any specific case
                ConfigurationSettings = new Model.UserInstance.Configuration()
            };
            var errorMessage = "Generic error message.";

            _mockUser.Setup(m => m.By_UserId_Email(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            _mockApplicationMessage.Setup(m => m.Login_Screen_Generic())
                .ReturnsAsync(new Model.Application_Message { Message = errorMessage });

            // Act
            var result = await _google.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo(errorMessage));
        }

        [Test]
        public async Task ValidateUser_ResetsFailedAttempts_WhenValidUser()
        {
            // Arrange
            var login = new Google_Login { UserId = "validUserId", Email = "validEmail@example.com" };
            var user = new Model.User
            {
                Id = 1,
                User_Status_Id = (int)User_StatusList.Active,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        Google = new Model.UserInstance.Google
                        {
                            Email = "validEmail@example.com",
                            UserId = "validUserId"
                        },
                        FailedAttempts = 5 // Simulate failed attempts
                    }
                }
            };
            var token = (token: "validToken", expiration: DateTime.UtcNow.AddHours(1));
            var headers = new HeaderDictionary();

            _mockUser.Setup(m => m.By_UserId_Email(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            _mockUserToken.Setup(m => m.GenerateToken(It.IsAny<Model.User>())).ReturnsAsync(() => token);
            _mockHttpContextAccessor.Setup(m => m.HttpContext.Response.Headers).Returns(headers);

            // Act
            var result = await _google.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.True);
            Assert.That(headers["Authorization"], Is.EqualTo($"Bearer {token.token}"));
            Assert.That(user.ConfigurationSettings.Account.FailedAttempts, Is.EqualTo(0));
            _mockUser.Verify(m => m.Save(It.Is<Model.User>(u => u.ConfigurationSettings.Account.FailedAttempts == 0)), Times.Once);
        }

        [Test]
        public async Task Validate_SetsGenericMessage_WhenNoSpecificStatusMessage()
        {
            // Arrange
            var login = new Google_Login { UserId = "testUserId", Email = "testEmail@example.com" };
            var user = new Model.User
            {
                Id = 1,
                User_Status_Id = -1, // Status that doesn't match any specific case
                ConfigurationSettings = null
            };
            var genericMessage = "Generic error message.";

            _mockUser.Setup(m => m.By_UserId_Email(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            _mockApplicationMessage.Setup(m => m.Login_Screen_Generic())
                .ReturnsAsync(new Model.Application_Message { Message = genericMessage });

            // Act
            var result = await _google.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo(genericMessage));
            _mockApplicationMessage.Verify(m => m.Login_Screen_Generic(), Times.Once);
        }


        [Test]
        public async Task Validate_WhenOnException()
        {
            // Arrange
            var login = new Google_Login { UserId = "testUserId", Email = "testEmail@example.com" };
            var user = new Model.User
            {
                Id = 1,
                User_Status_Id = -1, // Status that doesn't match any specific case
                ConfigurationSettings = null
            };

            _mockUser.Setup(m => m.By_UserId_Email(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            _mockApplicationMessage.Setup(m => m.Login_Screen_Generic()).Throws(new Exception("An error occurred while validating Google user."));

            // Act
            var result = await _google.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo("An error occurred while validating Google user."));
        }

        [Test]
        public async Task ValidateUser_RecordsFailedAttempt_WhenInvalidGoogleAccount()
        {
            // Arrange
            var login = new Google_Login { UserId = "validUserId", Email = "validEmail@example.com" };
            var user = new Model.User
            {
                Id = 1,
                User_Status_Id = (int)User_StatusList.Active,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        Google = new Model.UserInstance.Google
                        {
                            Email = "validEmail@example.com", // Invalid email to trigger failed attempt
                            UserId = "anotherUserId" // Invalid user ID to trigger failed attempt
                        }
                    }
                }
            };
            var failedAttemptMessage = "Failed login attempt.";
            var genericMessage = "Generic error message.";
            _mockApplicationMessage.Setup(m => m.Login_Screen_Generic())
                .ReturnsAsync(new Model.Application_Message { Message = genericMessage });

            _mockUser.Setup(m => m.By_UserId_Email(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            _mockLogging.Setup(m => m.Record_Failed_Attempt(It.IsAny<Model.User>(), It.IsAny<string>()))
                .ReturnsAsync(new Model.Application_Message { Message = failedAttemptMessage });

            // Act
            var result = await _google.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            _mockApplicationMessage.Verify(m => m.Login_Screen_Generic(), Times.Once);
            _mockLogging.Verify(m => m.Record_Failed_Attempt(It.IsAny<Model.User>(), It.IsAny<string>()), Times.Once);
        }

        [Test]
        public async Task Validate_ShouldReturnErrorMessage_WhenExceptionThrown()
        {
            // Arrange
            var login = new Google_Login { UserId = "testUserId", Email = "testEmail@example.com" };

            _mockUser.Setup(m => m.By_UserId_Email(It.IsAny<string>(), It.IsAny<string>())).ThrowsAsync(new Exception("Test exception"));
            _mockApplicationMessage.Setup(m => m.Login_Screen_User_Does_Not_Exists(It.IsAny<string>()))
                .Throws(new Exception(""));

            // Act
            var result = await _google.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo("An error occurred while validating Google user."));
        }

        [Test]
        public async Task ValidateUser_ShouldReturnErrorMessage_WhenExceptionThrown()
        {
            // Arrange
            var login = new Google_Login { UserId = "validUserId", Email = "validEmail@example.com" };
            var user = new Model.User
            {
                Id = 1,
                User_Status_Id = (int)User_StatusList.Active,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        Google = new Model.UserInstance.Google
                        {
                            Email = "validEmail@example.com",
                            UserId = "validUserId"
                        }
                    }
                }
            };

            _mockUser.Setup(m => m.By_UserId_Email(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            _mockUserToken.Setup(_ => _.GenerateToken(It.IsAny<Model.User>())).Throws(new Exception(""));

            // Act
            var result = await _google.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo("An error occurred while validating Google user."));
        }
    }
}
