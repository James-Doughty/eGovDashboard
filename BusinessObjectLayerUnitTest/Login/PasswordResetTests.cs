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

namespace BusinessObjectLayer.Login.PasswordResetTestsNamespace
{
    [ExcludeFromCodeCoverage]
    [TestFixture]
    public class PasswordResetTests
    {
        private Mock<IUser> _mockUser;
        private Mock<DataAccessLayer.IApplication_Email> _mockApplicationEmail;
        private Mock<IApplication_Message> _mockApplicationMessage;
        private Mock<IUserToken> _mockUserToken;
        private Mock<IEmailSender> _mockEmailSender;
        private Mock<DataAccessLayer.IConfiguration> _mockConfiguration;
        private Mock<IUser_Password_Reset> _mockUserPasswordReset;
        private Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private Mock<BusinessObjectLayer.UserManagement.IUser_Password_Validator> _mockUserPasswordValidator;
        private Mock<IUser_Password> _mockUserPassword;
        private Mock<DataAccessLayer.IContact> _mockContact;
        private Mock<ILogger<PasswordReset>> _mockLogger;
        private DefaultHttpContext httpContext;

        private PasswordReset _passwordReset;
        static string account = "test@example.com";
        string generic_error_message = $"An error occurred during password reset process for account: {account}";

        [SetUp]
        public void Setup()
        {
            _mockUser = new Mock<IUser>();
            _mockApplicationEmail = new Mock<DataAccessLayer.IApplication_Email>();
            _mockApplicationMessage = new Mock<IApplication_Message>();
            _mockUserToken = new Mock<IUserToken>();
            _mockEmailSender = new Mock<IEmailSender>();
            _mockConfiguration = new Mock<DataAccessLayer.IConfiguration>();
            _mockUserPasswordReset = new Mock<IUser_Password_Reset>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _mockUserPasswordValidator = new Mock<BusinessObjectLayer.UserManagement.IUser_Password_Validator>();
            _mockUserPassword = new Mock<IUser_Password>();
            _mockContact = new Mock<DataAccessLayer.IContact>();
            _mockLogger = new Mock<ILogger<PasswordReset>>();

            httpContext = new DefaultHttpContext();
            _mockHttpContextAccessor.Setup(_ => _.HttpContext).Returns(httpContext);

            _passwordReset = new PasswordReset(
                _mockHttpContextAccessor.Object,
                _mockUser.Object,
                _mockApplicationEmail.Object,
                _mockUserToken.Object,
                _mockEmailSender.Object,
                _mockConfiguration.Object,
                _mockApplicationMessage.Object,
                _mockUserPasswordReset.Object,
                _mockUserPasswordValidator.Object,
                _mockUserPassword.Object,
                _mockContact.Object,
                _mockLogger.Object
            );

            var applicationMessage = new Model.Application_Message()
            {
                Id = 1,
                Message = generic_error_message,
                Name = "Test",
                Time_Stamp = DateTime.UtcNow,
                User_Id_Stamp = 1,
            };
            _mockApplicationMessage.Setup(m => m.Login_Screen_Generic()).ReturnsAsync(applicationMessage);

        }

        [Test]
        public async Task Reset_ShouldReturnInvalidToken_WhenAccountIsNull()
        {
            // Arrange
            string? account = null;
            _mockApplicationMessage.Setup(m => m.Login_Screen_Generic()).ReturnsAsync(new Model.Application_Message()
            {
                Id = 1,
                Message = "Account information is required.",
                Name = "Test",
                Time_Stamp = DateTime.UtcNow,
                User_Id_Stamp = 1,
            });

            // Act
            var result = await _passwordReset.Reset(account);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("Account information is required.", Is.EqualTo(result.Message));
            //_mockLogger.Verify(log => log.LogWarning("Account information is required."), Times.Once);
        }

        [Test]
        public async Task Reset_ShouldReturnInvalidToken_WhenUserNotFound()
        {
            // Arrange
            //string account = "test@example.com";
            _mockUser.Setup(u => u.By_Email(account)).ReturnsAsync((Model.User)null);

            // Act
            var result = await _passwordReset.Reset(account);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(generic_error_message, Is.EqualTo(result.Message));
            //_mockLogger.Verify(log => log.LogWarning($"User not found for account: {account}"), Times.Once);
        }

        [Test]
        public async Task Reset_ShouldReturnInvalidToken_WhenUserHasInvalidConfiguration()
        {
            // Arrange
            //string account = "test@example.com";
            var user = new Model.User { Id = 1, ConfigurationSettings = null, User_Status_Id = null };
            _mockUser.Setup(u => u.By_Email(account)).ReturnsAsync(user);

            // Act
            var result = await _passwordReset.Reset(account);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(generic_error_message, Is.EqualTo(result.Message));
            //_mockLogger.Verify(log => log.LogWarning($"Invalid account configuration or status for user: {user.Id}"), Times.Once);
        }

        [Test]
        public async Task Reset_ShouldReturnInvalidToken_WhenUserStatusIsDisabled()
        {
            // Arrange
            //string account = "test@example.com";
            string message = "Account is disabled";
            var user = new Model.User { Id = 1, ConfigurationSettings = null, User_Status_Id = (int)Model.User_StatusList.Disabled };
            _mockUser.Setup(u => u.By_Email(account)).ReturnsAsync(user);
            _mockApplicationMessage.Setup(m => m.Password_Reset___Invalid_User_Status()).ReturnsAsync(new Model.Application_Message() { Message= message });

            // Act
            var result = await _passwordReset.Reset(account);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(generic_error_message, Is.EqualTo(result.Message));
        }


        [Test]
        public async Task Reset_ShouldReturnInvalidToken_WhenUserStatusIsOtherStatus()
        {
            // Arrange
            //string account = "test@example.com";
            string message = "The password on this account cannot be updated. Please contact...";
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration()
                {
                    Account = new Account()
                    {
                        Forms = new Model.UserInstance.Forms()
                        {
                            UserName = account
                        },
                        Google = new Model.UserInstance.Google() { },
                        Microsoft = new Model.UserInstance.Microsoft() { }
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Deleted
            };

            var contact = new Model.Contact { Email = account };
            _mockContact.Setup(c => c.By_User_Id(user.Id)).ReturnsAsync(contact);


            _mockUser.Setup(u => u.By_Email(account)).ReturnsAsync(user);
            _mockApplicationMessage.Setup(m => m.Password_Reset___Invalid_User_Status()).ReturnsAsync(new Model.Application_Message() { Message = message });

            // Act
            var result = await _passwordReset.Reset(account);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(generic_error_message, Is.EqualTo(result.Message));
        }

        [Test]
        public async Task Reset_ShouldReturnInvalidToken_WhenUserStatusIsRequestPending()
        {
            // Arrange
            //string account = "test@example.com";
            string message = "Account is pending";
            var user = new Model.User { Id = 1, ConfigurationSettings = new Model.UserInstance.Configuration()
            {
                Account = new Account()
                {
                    Forms = new Model.UserInstance.Forms() {
                     UserName = account
                    },
                    Google = new Model.UserInstance.Google() { },
                    Microsoft = new Model.UserInstance.Microsoft() { }
                }
            }, User_Status_Id = (int)Model.User_StatusList.Request_Pending };

            var contact = new Model.Contact { Email = account };
            _mockContact.Setup(c => c.By_User_Id(user.Id)).ReturnsAsync(contact);


            _mockUser.Setup(u => u.By_Email(account)).ReturnsAsync(user);
            _mockApplicationMessage.Setup(m => m.Password_Reset___Pending()).ReturnsAsync(new Model.Application_Message() { Message = message });

            // Act
            var result = await _passwordReset.Reset(account);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(generic_error_message, Is.EqualTo(result.Message));
        }


        [Test]
        public async Task Reset_ShouldReturnUserToken_WhenAccountIsValid()
        {
            // Arrange
            //string account = "test@example.com";
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        Forms = new Model.UserInstance.Forms { UserName = account }
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Active
            };
            var contact = new Model.Contact { Email = account };
            var applicationMessage = new Model.Application_Message { Message = "Email sent." };
            var generatedToken = new { token = "newToken", expiration = DateTime.UtcNow.AddHours(1) };
            var lifetime = 60;

            _mockUser.Setup(u => u.By_Email(account)).ReturnsAsync(user);
            _mockContact.Setup(c => c.By_User_Id(user.Id)).ReturnsAsync(contact);
            _mockApplicationMessage.Setup(m => m.Forgot_Password___Email_Sent(account)).ReturnsAsync(applicationMessage);
            _mockConfiguration.Setup(c => c.By_Id(1)).ReturnsAsync(new Model.Configuration() { Id = 1, Name = "", Value = lifetime.ToString(), Time_Stamp = DateTime.Now, User_Id_Stamp = 1 });
            _mockUserToken.Setup(u => u.GenerateToken(user)).ReturnsAsync(() => new(generatedToken.token, generatedToken.expiration));
            _mockUserToken.Setup(u => u.GenerateToken(user.Id, lifetime)).ReturnsAsync(() => new(generatedToken.token, generatedToken.expiration));

            var applicationEmail = new Model.Application_Email { Message = "Password reset message", Subject = "Password reset subject" };

            _mockApplicationEmail.Setup(e => e.Generate(It.IsAny<int?>(), It.IsAny<string?>())).ReturnsAsync(applicationEmail);
            _mockEmailSender.Setup(e => e.SendEmail(It.IsAny<IList<EmailAddress>>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<IList<EmailAddress>?>(), It.IsAny<int?>())).ReturnsAsync(true);

            // Act
            var result = await _passwordReset.Reset(account);

            // Assert
            Assert.That(result.Valid, Is.True);
            Assert.That("Email sent.", Is.EqualTo(result.Message));
        }

        [Test]
        public async Task Reset_ShouldReturnInvalidToken_WhenAccountIsMicrosoft()
        {
            // Arrange
            string account = "test@microsoft.com";
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        Microsoft = new Model.UserInstance.Microsoft { OID = "", TID="", Email= account, EmailVerified=false }
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Active
            };
            var contact = new Model.Contact { Email = "test@wvsto.com" };
            var applicationMessage = new Model.Application_Message { Message = "This account is associated with a Microsoft login...." };
            var generatedToken = new { token = "newToken", expiration = DateTime.UtcNow.AddHours(1) };
            var lifetime = 60;

            _mockUser.Setup(u => u.By_Email(account)).ReturnsAsync(user);
            _mockContact.Setup(c => c.By_User_Id(user.Id)).ReturnsAsync(contact);
            _mockApplicationMessage.Setup(m => m.Forgot_Password___Microsoft_Account(account)).ReturnsAsync(applicationMessage);
            _mockConfiguration.Setup(c => c.By_Id(1)).ReturnsAsync(new Model.Configuration() { Id = 1, Name = "", Value = lifetime.ToString(), Time_Stamp = DateTime.Now, User_Id_Stamp = 1 });
            _mockUserToken.Setup(u => u.GenerateToken(user)).ReturnsAsync(() => new(generatedToken.token, generatedToken.expiration));
            _mockUserToken.Setup(u => u.GenerateToken(user.Id, lifetime)).ReturnsAsync(() => new(generatedToken.token, generatedToken.expiration));

            

            // Act
            var result = await _passwordReset.Reset(account);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(applicationMessage.Message, Is.EqualTo(result.Message));
        }

        [Test]
        public async Task Reset_ShouldReturnInvalidToken_WhenAccountIsGoogle()
        {
            // Arrange
            string account = "test@google.com";
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        Google = new Model.UserInstance.Google {  UserId = "213123", Email = account, EmailVerified = false }
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Active
            };
            var contact = new Model.Contact { Email = "test@wvsto.com" };
            var applicationMessage = new Model.Application_Message { Message = "This account is associated with a Google login...." };
            var generatedToken = new { token = "newToken", expiration = DateTime.UtcNow.AddHours(1) };
            var lifetime = 60;

            _mockUser.Setup(u => u.By_Email(account)).ReturnsAsync(user);
            _mockContact.Setup(c => c.By_User_Id(user.Id)).ReturnsAsync(contact);
            _mockApplicationMessage.Setup(m => m.Forgot_Password___Google_Account(account)).ReturnsAsync(applicationMessage);
            _mockConfiguration.Setup(c => c.By_Id(1)).ReturnsAsync(new Model.Configuration() { Id = 1, Name = "", Value = lifetime.ToString(), Time_Stamp = DateTime.Now, User_Id_Stamp = 1 });
            _mockUserToken.Setup(u => u.GenerateToken(user)).ReturnsAsync(() => new(generatedToken.token, generatedToken.expiration));
            _mockUserToken.Setup(u => u.GenerateToken(user.Id, lifetime)).ReturnsAsync(() => new(generatedToken.token, generatedToken.expiration));



            // Act
            var result = await _passwordReset.Reset(account);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(applicationMessage.Message, Is.EqualTo(result.Message));
        }


        [Test]
        public async Task Reset_ShouldLogError_WhenExceptionIsThrown()
        {
            // Arrange
            _mockUser.Setup(u => u.By_Email(account)).ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _passwordReset.Reset(account);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo(generic_error_message));
            //_mockLogger.Verify(log => log.LogError(It.IsAny<Exception>(), message, Times.Once));
        }



        [Test]
        public async Task ValidateToken_ValidToken_ReturnsValidUserToken()
        {
            // Arrange
            var token = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("ZXlKaGJHY2lPaUprYVhJaUxDSmxibU1pT2lKQk1qVTJRMEpETFVoVE5URXlJaXdpZEhsd0lqb2lTbGRVSWl3aVkzUjVJam9pU2xkVUluMC4uYjlibGRSVDk5UEVpZE9JbUxiRlR6QS5senhqRVg4RFZIUEU0cVNfb2tnUXlaVFREeFMyanhJWk1oS1RrSFoxdjhqbzBiMlMtdDl5Q3FvdUVyZTJ6NVlCRHd4blZnWTk0QzZRWGZjV2RXMDJqdERXczNFRWZTNG52MzlVd2w0dE42eG5qMUtvek9BX19ORnQ4RmZUUGpSVUpXdDU3WDhjVzQyWkJVRHE2c1M2N2Vib1lnUElmQWFjMjFMRXBKdWg1NWp0NTNVWWp0bzZrOFJuQTFDYUQwTVhMS0RxRWVrM045VzN0Nkc1b2hfQ3NrcmVPaDlscUxsaUFKSzE4cC1reERxS1pZYVVrTTZQZHFfcWdwNEw4ay16X0l6WWMzMkNIcWRoLUthV0xUaTduTWdDdTJrUlNUTV93SUNmTFgtajRCckpGVWd1N1lfb2dxUFZDcEpmNDlHdDN4bl9JZ2hxNTI0b0kyTmRYYkNJSElKa1h6MzZSYV9fVWJiNVEzUElCRTQuYVlGbjNUM3BPNGI2bzZmRmFtcDRyZXBSMXY3NjY3cmZjQXRYaWQzTzVycw=="));
            var decodedToken = System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(token));
            var userId = new Model.User { Id = 1 };
            var user = new Model.User { Id = 1, User_Status_Id = (int)User_StatusList.Active };
            var userPasswordReset = new Model.User_Password_Reset { Active = true };
            var generatedToken = new { token = "newToken", expiration = DateTime.UtcNow.AddHours(1) };

            _mockUserToken.Setup(u => u.ValidateToken(decodedToken)).ReturnsAsync(true);
            _mockUserToken.Setup(u => u.GetUser(decodedToken)).ReturnsAsync(userId);
            _mockUserPasswordReset.Setup(u => u.By_User_ID_Active(userId.Id)).ReturnsAsync(userPasswordReset);
            _mockUser.Setup(u => u.By_Id(userId.Id)).ReturnsAsync(user);
            _mockUserToken.Setup(u => u.GenerateToken(user)).ReturnsAsync(() => new(generatedToken.token, generatedToken.expiration));
            _mockUserPasswordReset.Setup(u => u.Save(It.IsAny<Model.User_Password_Reset>())).ReturnsAsync(userPasswordReset);

            // Act
            var result = await _passwordReset.ValidateToken(token);

            // Assert
            Assert.That(result.Valid, Is.True);
            Assert.That(generatedToken.expiration, Is.EqualTo(result.Expiration));
            Assert.That($"Bearer {generatedToken.token}", Is.EqualTo(httpContext.Response.Headers.Authorization));
        }

        [Test]
        public async Task ValidateToken_InvalidToken_ReturnsInvalidUser_Status()
        {
            // Arrange
            var token = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("ZXlKaGJHY2lPaUprYVhJaUxDSmxibU1pT2lKQk1qVTJRMEpETFVoVE5URXlJaXdpZEhsd0lqb2lTbGRVSWl3aVkzUjVJam9pU2xkVUluMC4uYjlibGRSVDk5UEVpZE9JbUxiRlR6QS5senhqRVg4RFZIUEU0cVNfb2tnUXlaVFREeFMyanhJWk1oS1RrSFoxdjhqbzBiMlMtdDl5Q3FvdUVyZTJ6NVlCRHd4blZnWTk0QzZRWGZjV2RXMDJqdERXczNFRWZTNG52MzlVd2w0dE42eG5qMUtvek9BX19ORnQ4RmZUUGpSVUpXdDU3WDhjVzQyWkJVRHE2c1M2N2Vib1lnUElmQWFjMjFMRXBKdWg1NWp0NTNVWWp0bzZrOFJuQTFDYUQwTVhMS0RxRWVrM045VzN0Nkc1b2hfQ3NrcmVPaDlscUxsaUFKSzE4cC1reERxS1pZYVVrTTZQZHFfcWdwNEw4ay16X0l6WWMzMkNIcWRoLUthV0xUaTduTWdDdTJrUlNUTV93SUNmTFgtajRCckpGVWd1N1lfb2dxUFZDcEpmNDlHdDN4bl9JZ2hxNTI0b0kyTmRYYkNJSElKa1h6MzZSYV9fVWJiNVEzUElCRTQuYVlGbjNUM3BPNGI2bzZmRmFtcDRyZXBSMXY3NjY3cmZjQXRYaWQzTzVycw=="));
            var decodedToken = System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(token));
            var userId = new Model.User { Id = 1 };
            var user = new Model.User { Id = 1, User_Status_Id = (int)User_StatusList.Disabled };
            var userPasswordReset = new Model.User_Password_Reset { Active = true };
            var generatedToken = new { token = "newToken", expiration = DateTime.UtcNow.AddHours(1) };
            var message = "The password on this account cannot be updated. Please contact...";

            _mockUserToken.Setup(u => u.ValidateToken(decodedToken)).ReturnsAsync(true);
            _mockUserToken.Setup(u => u.GetUser(decodedToken)).ReturnsAsync(userId);
            _mockUserPasswordReset.Setup(u => u.By_User_ID_Active(userId.Id)).ReturnsAsync(userPasswordReset);
            _mockUser.Setup(u => u.By_Id(userId.Id)).ReturnsAsync(user);
            _mockUserToken.Setup(u => u.GenerateToken(user)).ReturnsAsync(() => new(generatedToken.token, generatedToken.expiration));
            _mockUserPasswordReset.Setup(u => u.Save(It.IsAny<Model.User_Password_Reset>())).ReturnsAsync(userPasswordReset);

            _mockApplicationMessage.Setup(u => u.Password_Reset___Invalid_User_Status()).ReturnsAsync(new Model.Application_Message() { 
             Id = 203,
              Message = message,
               Name = "Password Reset - Invalid User Status",
                User_Id_Stamp = 0,
                 Time_Stamp= DateTime.UtcNow
            });

            // Act
            var result = await _passwordReset.ValidateToken(token);

            // Assert
            Assert.That(result.Valid, Is.False);
        }

        [Test]
        public async Task ValidateToken_InvalidToken_ReturnsInvalidUserToken()
        {
            // Arrange
            var token = "invalidToken";

            _mockUserToken.Setup(u => u.ValidateToken(It.IsAny<string>())).ReturnsAsync(false);
            _mockApplicationMessage.Setup(a => a.Password_Reset___Invalid_Token()).ReturnsAsync(
                new Model.Application_Message()
                {
                    Message = "This link has expired or invalid."
                }
                );
            // Act
            var result = await _passwordReset.ValidateToken(token);

            // Assert
            Assert.That(result.Valid, Is.False);
        }




        [Test]
        public async Task Password_Used_Before_ValidTokenAndPasswordNotUsedBefore_ReturnsFalse()
        {
            // Arrange
            var token = "validToken";
            var password = "newPassword";
            var userId = new Model.User { Id = 1 };
            var bearerToken = "Bearer " + token;
            _mockHttpContextAccessor.Setup(x => x.HttpContext.Request.Headers.Authorization).Returns(bearerToken);
            _mockUserToken.Setup(u => u.ValidateToken(token)).ReturnsAsync(true);
            _mockUserToken.Setup(u => u.GetUser(token)).ReturnsAsync(userId);
            _mockUserPasswordValidator.Setup(v => v.Password_Used_Before(userId.Id, password)).ReturnsAsync(false);

            // Act
            var result = await _passwordReset.Password_Used_Before(password);

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public async Task Password_Used_Before_NoHeader()
        {
            // Arrange
            var password = "newPassword";
            _mockHttpContextAccessor.Setup(x => x.HttpContext.Request.Headers).Returns(() => null);
            _mockUserToken.Setup(u => u.ValidateToken(It.IsAny<string>())).ReturnsAsync(false);

            // Act
            var result = await _passwordReset.Password_Used_Before(password);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public async Task Password_Used_Before_InvalidToken_ReturnsTrue()
        {
            // Arrange
            var password = "newPassword";
            _mockHttpContextAccessor.Setup(x => x.HttpContext.Request.Headers.Authorization).Returns("Bearer invalidToken");
            _mockUserToken.Setup(u => u.ValidateToken(It.IsAny<string>())).ReturnsAsync(false);

            // Act
            var result = await _passwordReset.Password_Used_Before(password);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public async Task Password_Used_Before_ValidTokenAndPasswordUsedBefore_ReturnsTrue()
        {
            // Arrange
            var token = "validToken";
            var password = "usedPassword";
            var userId = new Model.User { Id = 1 };
            var bearerToken = "Bearer " + token;
            _mockHttpContextAccessor.Setup(x => x.HttpContext.Request.Headers.Authorization).Returns(bearerToken);
            _mockUserToken.Setup(u => u.ValidateToken(token)).ReturnsAsync(true);
            _mockUserToken.Setup(u => u.GetUser(token)).ReturnsAsync(userId);
            _mockUserPasswordValidator.Setup(v => v.Password_Used_Before(userId.Id, password)).ReturnsAsync(true);

            // Act
            var result = await _passwordReset.Password_Used_Before(password);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public async Task Password_Used_Before_NoToken_ReturnsTrue()
        {
            // Arrange
            var password = "newPassword";
            _mockHttpContextAccessor.Setup(x => x.HttpContext.Request.Headers.Authorization).Returns((string)null);

            // Act
            var result = await _passwordReset.Password_Used_Before(password);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public async Task Password_Used_Before_NoPassword_ReturnsTrue()
        {
            // Arrange
            var token = "validToken";
            var bearerToken = "Bearer " + token;
            _mockHttpContextAccessor.Setup(x => x.HttpContext.Request.Headers.Authorization).Returns(bearerToken);

            // Act
            var result = await _passwordReset.Password_Used_Before(null);

            // Assert
            Assert.That(result, Is.True);
        }




        [Test]
        public async Task Update_Password_ValidToken_ReturnsValidUserToken()
        {
            // Arrange
            var newPassword = "newPassword";
            var token = "validToken";
            var userId = new Model.User { Id = 1 };
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        Forms = new Model.UserInstance.Forms()
                    }
                }
            };

            var applicationMessage = new Model.Application_Message { Message = "Password reset successful" };
            //var newToken = new { token = "anewToken", expiration = DateTime.UtcNow.AddHours(1) };
            var generatedToken = new { token = Guid.NewGuid().ToString(), expiration = DateTime.UtcNow.AddHours(1) };
            var responseHeader = "";

            _mockHttpContextAccessor.Setup(x => x.HttpContext.Request.Headers.Authorization).Returns($"Bearer {token}");
            _mockHttpContextAccessor.SetupGet(x => x.HttpContext.Response.Headers).Returns(httpContext.Response.Headers);

            _mockUserToken.Setup(u => u.ValidateToken(token)).ReturnsAsync(true);
            _mockUserToken.Setup(u => u.GetUser(token)).ReturnsAsync(userId);
            _mockUser.Setup(u => u.By_Id(userId.Id)).ReturnsAsync(user);
            _mockUser.Setup(u => u.Save(It.IsAny<Model.User>())).Verifiable();
            _mockUserPassword.Setup(u => u.Save(It.IsAny<Model.User_Password>())).Verifiable();
            _mockUserToken.Setup(u => u.GenerateToken(user)).ReturnsAsync(() => new(generatedToken.token, generatedToken.expiration));
            _mockApplicationMessage.Setup(a => a.Password_Reset___Success()).ReturnsAsync(applicationMessage);

            // Act
            var result = await _passwordReset.Update_Password(newPassword);

            // Assert
            Assert.That(result.Valid, Is.True);
            Assert.That(applicationMessage.Message, Is.EqualTo(result.Message));
            Assert.That($"Bearer {generatedToken.token}", Is.EqualTo(httpContext.Response.Headers.Authorization.ToString()));
        }

        [Test]
        public async Task Update_Password_InvalidToken_ReturnsInvalidUserToken()
        {
            // Arrange
            var newPassword = "newPassword";
            var token = "invalidToken";
            var applicationMessage = new Model.Application_Message { Message = "Password reset failed" };

            _mockHttpContextAccessor.Setup(x => x.HttpContext.Request.Headers.Authorization).Returns($"Bearer {token}");
            _mockHttpContextAccessor.SetupGet(x => x.HttpContext.Response.Headers).Returns(httpContext.Response.Headers);
            _mockUserToken.Setup(u => u.ValidateToken(token)).ReturnsAsync(false);
            _mockApplicationMessage.Setup(a => a.Password_Reset___Failure()).ReturnsAsync(applicationMessage);

            // Act
            var result = await _passwordReset.Update_Password(newPassword);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(applicationMessage.Message, Is.EqualTo(result.Message));
        }

        [Test]
        public async Task Update_Password_InvalidToken_ReturnsInvalidBearerUserToken()
        {
            // Arrange
            var newPassword = "newPassword";
            var token = "invalidToken";
            var applicationMessage = new Model.Application_Message { Message = "Password reset failed" };

            _mockHttpContextAccessor.Setup(x => x.HttpContext.Request.Headers.Authorization).Returns($"{token}");
            _mockHttpContextAccessor.SetupGet(x => x.HttpContext.Response.Headers).Returns(httpContext.Response.Headers);
            _mockUserToken.Setup(u => u.ValidateToken(token)).ReturnsAsync(false);
            _mockApplicationMessage.Setup(a => a.Password_Reset___Failure()).ReturnsAsync(applicationMessage);

            // Act
            var result = await _passwordReset.Update_Password(newPassword);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(applicationMessage.Message, Is.EqualTo(result.Message));
        }

        [Test]
        public async Task Update_Password_InvalidToken_ReturnsNoHeader()
        {
            // Arrange
            var newPassword = "newPassword";
            var token = "invalidToken";
            var applicationMessage = new Model.Application_Message { Message = "Password reset failed" };

            _mockHttpContextAccessor.Setup(x => x.HttpContext.Request.Headers).Returns(() => null);
            _mockHttpContextAccessor.SetupGet(x => x.HttpContext.Response.Headers).Returns(() => null);
            _mockUserToken.Setup(u => u.ValidateToken(token)).ReturnsAsync(false);
            _mockApplicationMessage.Setup(a => a.Password_Reset___Failure()).ReturnsAsync(applicationMessage);

            // Act
            var result = await _passwordReset.Update_Password(newPassword);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(applicationMessage.Message, Is.EqualTo(result.Message));
        }

        [Test]
        public async Task InvalidateToken_ShouldReturnValidToken_WhenTokenIsValid()
        {
            // Arrange
            var token = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("validToken"));
            var decodedToken = System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(token));
            var userId = new Model.User { Id = 1 };
            var userPasswordReset = new Model.User_Password_Reset { Active = true };
            var applicationMessage = new Model.Application_Message { Message = "Token invalidated successfully." };

            _mockUserToken.Setup(u => u.ValidateToken(decodedToken)).ReturnsAsync(true);
            _mockUserToken.Setup(u => u.GetUser(decodedToken)).ReturnsAsync(userId);
            _mockUserPasswordReset.Setup(u => u.By_User_ID_Active(userId.Id)).ReturnsAsync(userPasswordReset);
            _mockApplicationMessage.Setup(m => m.Password_Reset___Invalidate()).ReturnsAsync(applicationMessage);
            _mockUserPasswordReset.Setup(u => u.Save(It.IsAny<Model.User_Password_Reset>())).ReturnsAsync(userPasswordReset);

            // Act
            var result = await _passwordReset.InvalidateToken(token);

            // Assert
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Message, Is.EqualTo("Token invalidated successfully."));
        }

        [Test]
        public async Task InvalidateToken_ShouldReturnInvalidToken_WhenTokenIsInvalid()
        {
            // Arrange
            var token = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("invalidToken"));
            var decodedToken = System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(token));
            var applicationMessage = new Model.Application_Message { Message = "Token invalidation failed." };

            _mockUserToken.Setup(u => u.ValidateToken(decodedToken)).ReturnsAsync(false);
            _mockApplicationMessage.Setup(m => m.Password_Reset___Invalidate_Failed()).ReturnsAsync(applicationMessage);

            // Act
            var result = await _passwordReset.InvalidateToken(token);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo("Token invalidation failed."));
        }

        [Test]
        public async Task ValidateToken_ShouldReturnInvalidToken_WhenUserNotFound()
        {
            // Arrange
            var token = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("validToken"));
            var decodedToken = System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(token));
            var applicationMessage = new Model.Application_Message { Message = "Invalid token." };

            _mockUserToken.Setup(u => u.ValidateToken(decodedToken)).ReturnsAsync(true);
            _mockUserToken.Setup(u => u.GetUser(decodedToken)).ReturnsAsync((Model.User)null);
            _mockApplicationMessage.Setup(m => m.Password_Reset___Invalid_Token()).ReturnsAsync(applicationMessage);

            // Act
            var result = await _passwordReset.ValidateToken(token);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo("Invalid token."));
        }

        [Test]
        public async Task ValidateToken_ShouldReturnInvalidToken_WhenUserPasswordResetNotFound()
        {
            // Arrange
            var token = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("validToken"));
            var decodedToken = System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(token));
            var userId = new Model.User { Id = 1 };
            var applicationMessage = new Model.Application_Message { Message = "Invalid token." };

            _mockUserToken.Setup(u => u.ValidateToken(decodedToken)).ReturnsAsync(true);
            _mockUserToken.Setup(u => u.GetUser(decodedToken)).ReturnsAsync(userId);
            _mockUserPasswordReset.Setup(u => u.By_User_ID_Active(userId.Id)).ReturnsAsync((Model.User_Password_Reset)null);
            _mockApplicationMessage.Setup(m => m.Password_Reset___Invalid_Token()).ReturnsAsync(applicationMessage);

            // Act
            var result = await _passwordReset.ValidateToken(token);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo("Invalid token."));
        }

        [Test]
        public async Task ValidateToken_ShouldReturnInvalidToken_WhenUserPasswordResetIsNotActive()
        {
            // Arrange
            var token = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("validToken"));
            var decodedToken = System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(token));
            var userId = new Model.User { Id = 1 };
            var userPasswordReset = new Model.User_Password_Reset { Active = false };
            var applicationMessage = new Model.Application_Message { Message = "Invalid token." };

            _mockUserToken.Setup(u => u.ValidateToken(decodedToken)).ReturnsAsync(true);
            _mockUserToken.Setup(u => u.GetUser(decodedToken)).ReturnsAsync(userId);
            _mockUserPasswordReset.Setup(u => u.By_User_ID_Active(userId.Id)).ReturnsAsync(userPasswordReset);
            _mockApplicationMessage.Setup(m => m.Password_Reset___Invalid_Token()).ReturnsAsync(applicationMessage);

            // Act
            var result = await _passwordReset.ValidateToken(token);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo("Invalid token."));
        }

        [Test]
        public async Task ValidateToken_ShouldReturnInvalidToken_WhenTokenIsInvalid()
        {
            // Arrange
            var token = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("invalidToken"));
            var decodedToken = System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(token));
            var applicationMessage = new Model.Application_Message { Message = "Invalid token." };

            _mockUserToken.Setup(u => u.ValidateToken(decodedToken)).ReturnsAsync(false);
            _mockApplicationMessage.Setup(m => m.Password_Reset___Invalid_Token()).ReturnsAsync(applicationMessage);

            // Act
            var result = await _passwordReset.ValidateToken(token);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo("Invalid token."));
        }

        [Test]
        public async Task ValidateToken_ShouldReturnInvalidToken_WhenUserStatusIsNull()
        {
            // Arrange
            var token = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("validToken"));
            var decodedToken = System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(token));
            var userId = new Model.User { Id = 1 };
            var userPasswordReset = new Model.User_Password_Reset { Active = true };
            var user = new Model.User { Id = 1, User_Status_Id = null };
            var applicationMessage = new Model.Application_Message { Message = "Invalid token." };

            _mockUserToken.Setup(u => u.ValidateToken(decodedToken)).ReturnsAsync(true);
            _mockUserToken.Setup(u => u.GetUser(decodedToken)).ReturnsAsync(userId);
            _mockUserPasswordReset.Setup(u => u.By_User_ID_Active(userId.Id)).ReturnsAsync(userPasswordReset);
            _mockUser.Setup(u => u.By_Id(userId.Id)).ReturnsAsync(user);
            _mockApplicationMessage.Setup(m => m.Password_Reset___Invalid_Token()).ReturnsAsync(applicationMessage);

            // Act
            var result = await _passwordReset.ValidateToken(token);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo("Invalid token."));
        }

        [Test]
        public async Task ValidateToken_ShouldReturnInvalidToken_WhenUserPasswordResetIsNull()
        {
            // Arrange
            var token = System.Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes("validToken"));
            var decodedToken = System.Text.Encoding.UTF8.GetString(System.Convert.FromBase64String(token));
            var userId = new Model.User { Id = 1 };
            var applicationMessage = new Model.Application_Message { Message = "Invalid token." };

            _mockUserToken.Setup(u => u.ValidateToken(decodedToken)).ReturnsAsync(true);
            _mockUserToken.Setup(u => u.GetUser(decodedToken)).ReturnsAsync(userId);
            _mockUserPasswordReset.Setup(u => u.By_User_ID_Active(userId.Id)).ReturnsAsync((Model.User_Password_Reset)null);
            _mockApplicationMessage.Setup(m => m.Password_Reset___Invalid_Token()).ReturnsAsync(applicationMessage);

            // Act
            var result = await _passwordReset.ValidateToken(token);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo("Invalid token."));
        }

        [Test]
        public async Task Password_Used_Before_UserNotFound_ReturnsTrue()
        {
            // Arrange
            var token = "validToken";
            var password = "newPassword";
            var bearerToken = "Bearer " + token;
            _mockHttpContextAccessor.Setup(x => x.HttpContext.Request.Headers.Authorization).Returns(bearerToken);
            _mockUserToken.Setup(u => u.ValidateToken(token)).ReturnsAsync(true);
            _mockUserToken.Setup(u => u.GetUser(token)).ReturnsAsync((Model.User)null);

            // Act
            var result = await _passwordReset.Password_Used_Before(password);

            // Assert
            Assert.That(result, Is.True);
        }
    }
}
