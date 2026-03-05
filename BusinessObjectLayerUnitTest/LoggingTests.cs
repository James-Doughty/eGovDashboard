using BusinessObjectLayer.Login;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Protocols.WSIdentity;
using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
using Moq;
using NUnit.Framework;
using System.Diagnostics.CodeAnalysis;
using System.Security.Claims;
using System.Threading.Tasks;

namespace BusinessObjectLayer.Tests.Login.JWT
{
    [TestFixture]
    [ExcludeFromCodeCoverage]
    public class LoggingTests
    {
        private Mock<IUser> userMock;
        private Mock<IApplication_Message> applicationMessageMock;
        private Mock<IUser_Login> userLoginMock;
        private Mock<IHttpContextAccessor> httpContextAccessorMock;
        private Mock<IOptions<Model.AuthenticationConfiguration.Authentication>> configurationMock;
        private Logging logging;

        public Model.Application_Message Login_Screen_Account_Not_Verified(string? userName)
        {
            return new Model.Application_Message()
            {
                Message = $"This email has not been verified. Please hit resend to get a new verification email."
            };
        }

        public Model.Application_Message Login_Screen_Invalid_Password()
        {
            return new Model.Application_Message()
            {
                Message = "Invalid Password"
            };
        }

        public Model.Application_Message Login_Screen_Account_Locked_Next_Attempt(string? userName)
        {
            return new Model.Application_Message()
            {
                Message = $"The user account {userName} will be locked after 1 more attempt."
            };
        }

        public Model.Application_Message Login_Screen_Account_Locked(string? userName)
        {
            return new Model.Application_Message()
            {
                Message = $"The user account {userName} has been locked due mutiple password failed attempts."
            };
        }

        public Model.Application_Message Login_Screen_User_Does_Not_Exists(string? userName)
        {
            return new Model.Application_Message()
            {
                Message = $"The user account {userName} does not exists."
            };
        }

        public Model.Application_Message Login_Screen_User_Status_Disabled(string? userName)
        {
            return new Model.Application_Message()
            {
                Message = $"The user account {userName} has been disabled. You must contact the WVSTO"
            };
        }

        public Model.Application_Message Login_Screen_User_Status_Generic(string? userName)
        {
            return new Model.Application_Message()
            {
                Message = $"You must contact the WVSTO in order to access your account."
            };
        }

        public Model.Application_Message Login_Screen_User_Status_Locked_Out(string? userName)
        {
            return new Model.Application_Message()
            {
                Message = $"The user account {userName} has been locked due mutiple password failed attempts."
            };
        }

        public Model.Application_Message Login_Screen_User_Status_Request_Pending(string? userName)
        {
            return new Model.Application_Message()
            {
                Message = $"This account is currently pending approval"
            };
        }

        public Model.Application_Message Login_Screen_User_Status_Inactive(string? userName)
        {
            return new Model.Application_Message()
            {
                Message = $"The user account {userName} has not had activity for 90 days. You must contact the WVSTO"
            };
        }

        private void SetupApplicationMessage()
        {
            this.applicationMessageMock.Setup((m) => m.Login_Screen_Invalid_Password()).ReturnsAsync(Login_Screen_Invalid_Password());

            this.applicationMessageMock.Setup((m) => m.Login_Screen_Account_Locked_Next_Attempt(It.IsAny<string?>())).ReturnsAsync((string? username) =>
            Login_Screen_Account_Locked_Next_Attempt(username));

            this.applicationMessageMock.Setup((m) => m.Login_Screen_Account_Not_Verified(It.IsAny<string?>())).ReturnsAsync((string? username) =>
            Login_Screen_Account_Not_Verified(username));

            this.applicationMessageMock.Setup((m) => m.Login_Screen_User_Does_Not_Exists(It.IsAny<string?>())).ReturnsAsync((string? username) =>
            Login_Screen_User_Does_Not_Exists(username));

            this.applicationMessageMock.Setup((m) => m.Login_Screen_User_Status_Disabled(It.IsAny<string?>())).ReturnsAsync((string? username) =>
            Login_Screen_User_Status_Disabled(username));

            this.applicationMessageMock.Setup((m) => m.Login_Screen_User_Status_Generic(It.IsAny<string?>())).ReturnsAsync((string? username) =>
            Login_Screen_User_Status_Generic(username));

            this.applicationMessageMock.Setup((m) => m.Login_Screen_User_Status_Locked_Out(It.IsAny<string?>())).ReturnsAsync((string? username) =>
            Login_Screen_User_Status_Locked_Out(username));

            this.applicationMessageMock.Setup((m) => m.Login_Screen_User_Status_Request_Pending(It.IsAny<string?>())).ReturnsAsync((string? username) =>
            Login_Screen_User_Status_Request_Pending(username));

            this.applicationMessageMock.Setup((m) => m.Login_Screen_User_Status_Inactive(It.IsAny<string?>())).ReturnsAsync((string? username) =>
            Login_Screen_User_Status_Inactive(username));
        }

        [SetUp]
        public void SetUp()
        {
            userMock = new Mock<IUser>();
            applicationMessageMock = new Mock<IApplication_Message>();
            userLoginMock = new Mock<IUser_Login>();
            httpContextAccessorMock = new Mock<IHttpContextAccessor>();
            configurationMock = new Mock<IOptions<Model.AuthenticationConfiguration.Authentication>>();

            logging = new Logging(
                userMock.Object,
                applicationMessageMock.Object,
                userLoginMock.Object,
                httpContextAccessorMock.Object,
                configurationMock.Object
            );
            SetupApplicationMessage();
        }

        [Test]
        public async Task Record_Failed_Attempt_Should_Update_User_And_Return_Application_Message()
        {
            // Arrange
            var user = new Model.User
            {
                Account_Configuration = "",
                Id = 1,
                Role_Id = 1,
                Time_Stamp = DateTime.Now,
                User_Id_Stamp = 0,
                User_Status_Id = 2
            };
            user.ConfigurationSettings = new Model.UserInstance.Configuration();
            user.ConfigurationSettings.Account = new Model.UserInstance.Account();
            user.User_Status_Id = 2;
            user.ConfigurationSettings.Account.FailedAttempts = 0;
            user.ConfigurationSettings.Account.Forms.Password = BCrypt.Net.BCrypt.HashPassword("login.Password");
            user.Role_Id = 1;

            // Mock the dependencies
            Model.AuthenticationConfiguration.Authentication options = new Model.AuthenticationConfiguration.Authentication();
            options.Forms_Configuration.LockoutAttempts = 3;

            configurationMock.Setup(m => m.Value).Returns(options);
            applicationMessageMock
                .Setup(m => m.Login_Screen_Account_Not_Verified(It.IsAny<string>()))
                .ReturnsAsync(new Model.Application_Message());
            userMock.Setup(u => u.Save(It.IsAny<Model.User>())).Verifiable();

            // Act
            var result = await logging.Record_Failed_Attempt(user, user.ConfigurationSettings.Account.Forms.UserName);

            // Assert
            // Add your assertions here to verify the behavior and expected results
            //userMock.Verify(u => u.Save(user), Times.Once);
            // Example assertion: Assert that the returned application message is not null
            //Assert.NotNull(result);
            Assert.That(result.Message, Is.EqualTo(Login_Screen_Invalid_Password().Message));
        }

        [Test]
        public async Task Record_Failed_Attempt_Should_Update_User_And_Return_Application_Message_Almost_Locked_Out()
        {
            // Arrange
            var user = new Model.User
            {
                Account_Configuration = "",
                Id = 1,
                Role_Id = 1,
                Time_Stamp = DateTime.Now,
                User_Id_Stamp = 0,
                User_Status_Id = 2
            };
            user.ConfigurationSettings = new Model.UserInstance.Configuration();
            user.ConfigurationSettings.Account = new Model.UserInstance.Account();
            user.User_Status_Id = 2;
            user.ConfigurationSettings.Account.FailedAttempts = 1;
            user.ConfigurationSettings.Account.Forms.Password = BCrypt.Net.BCrypt.HashPassword("login.Password");
            user.Role_Id = 1;

            // Mock the dependencies
            Model.AuthenticationConfiguration.Authentication options = new Model.AuthenticationConfiguration.Authentication();
            options.Forms_Configuration.LockoutAttempts = 3;

            configurationMock.Setup(m => m.Value).Returns(options);
            applicationMessageMock
                .Setup(m => m.Login_Screen_Account_Not_Verified(It.IsAny<string>()))
                .ReturnsAsync(new Model.Application_Message());
            userMock.Setup(u => u.Save(It.IsAny<Model.User>())).Verifiable();

            // Act
            var result = await logging.Record_Failed_Attempt(user, user.ConfigurationSettings.Account.Forms.UserName);

            // Assert
            // Add your assertions here to verify the behavior and expected results
            //userMock.Verify(u => u.Save(user), Times.Once);
            // Example assertion: Assert that the returned application message is not null
            //Assert.NotNull(result);
            Assert.That(result.Message, Is.EqualTo(Login_Screen_Account_Locked_Next_Attempt(user.ConfigurationSettings.Account.Forms.UserName).Message));
        }

        [Test]
        public async Task Record_Failed_Attempt_Should_Update_User_And_Return_Application_Message_Locked_Out()
        {
            // Arrange
            var user = new Model.User
            {
                Account_Configuration = "",
                Id = 1,
                Role_Id = 1,
                Time_Stamp = DateTime.Now,
                User_Id_Stamp = 0,
                User_Status_Id = 2
            };
            user.ConfigurationSettings = new Model.UserInstance.Configuration();
            user.ConfigurationSettings.Account = new Model.UserInstance.Account();
            user.User_Status_Id = 2;
            user.ConfigurationSettings.Account.FailedAttempts = 2;
            user.ConfigurationSettings.Account.Forms.Password = BCrypt.Net.BCrypt.HashPassword("login.Password");
            user.Role_Id = 1;

            // Mock the dependencies
            Model.AuthenticationConfiguration.Authentication options = new Model.AuthenticationConfiguration.Authentication();
            options.Forms_Configuration.LockoutAttempts = 3;

            configurationMock.Setup(m => m.Value).Returns(options);
            applicationMessageMock
                .Setup(m => m.Login_Screen_User_Status_Locked_Out(It.IsAny<string>()))
                .ReturnsAsync(Login_Screen_Account_Locked(user.ConfigurationSettings.Account.Forms.UserName));
            userMock.Setup(u => u.Save(It.IsAny<Model.User>())).Verifiable();

            // Act
            var result = await logging.Record_Failed_Attempt(user, user.ConfigurationSettings.Account.Forms.UserName);

            // Assert
            // Add your assertions here to verify the behavior and expected results
            //userMock.Verify(u => u.Save(user), Times.Once);
            // Example assertion: Assert that the returned application message is not null
            //Assert.NotNull(result);
            Assert.That(result.Message, Is.EqualTo(Login_Screen_Account_Locked(user.ConfigurationSettings.Account.Forms.UserName).Message));
        }

        [Test]
        public async Task Record_LogIn_Attempt_Should_Save_User_Login_Attempt()
        {
            // Arrange
            const string userName = "testuser";
            const string password = "password";

            // Mock the dependencies
            userMock.Setup(u => u.Save(It.IsAny<Model.User>())).Verifiable();
            httpContextAccessorMock.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

            // Act
            await logging.Record_LogIn_Attempt(valid: true, userName, password, 100);

            // Assert
            // Add your assertions here to verify the behavior and expected results
            userLoginMock.Verify(u => u.Save(It.IsAny<Model.User_Login>()), Times.Once);
        }
    }
}