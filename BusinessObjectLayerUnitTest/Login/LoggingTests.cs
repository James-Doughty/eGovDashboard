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
using Microsoft.Extensions.Options;
using System.Net;

namespace BusinessObjectLayer.Login.Tests
{
    [TestFixture]
    public class LoggingTests
    {
        private Mock<IUser> _mockUser;
        private Mock<IApplication_Message> _mockApplicationMessage;
        private Mock<IUser_Login> _mockUserLogin;
        private Mock<IHttpContextAccessor> _mockHttpContextAccessor;
        private Mock<IOptions<Model.AuthenticationConfiguration.Authentication>> _mockConfiguration;
        private Logging _logging;

        [SetUp]
        public void SetUp()
        {
            _mockUser = new Mock<IUser>();
            _mockApplicationMessage = new Mock<IApplication_Message>();
            _mockUserLogin = new Mock<IUser_Login>();
            _mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            _mockConfiguration = new Mock<IOptions<Model.AuthenticationConfiguration.Authentication>>();

            _mockConfiguration.Setup(c => c.Value)
                .Returns(new Model.AuthenticationConfiguration.Authentication
                {
                    Forms_Configuration = new Model.AuthenticationConfiguration.Forms_Configuration
                    {
                        LockoutAttempts = 3
                    }
                });

            _logging = new Logging(
                _mockUser.Object,
                _mockApplicationMessage.Object,
                _mockUserLogin.Object,
                _mockHttpContextAccessor.Object,
                _mockConfiguration.Object);
        }

        [Test]
        public async Task Record_Failed_Attempt_Locks_User_After_Max_Attempts()
        {
            var user = new Model.User
            {
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        FailedAttempts = 2
                    }
                }
            };

            _mockApplicationMessage.Setup(m => m.Login_Screen_User_Status_Locked_Out(It.IsAny<string>()))
                .ReturnsAsync(new Model.Application_Message { Message = "Locked Out" });

            var result = await _logging.Record_Failed_Attempt(user, "testUser");

            Assert.That(result.Message, Is.EqualTo("Locked Out"));
            Assert.That(user.User_Status_Id, Is.EqualTo((int)Model.User_StatusList.Locked_Out));
            _mockUser.Verify(u => u.Save(It.IsAny<Model.User>()), Times.Once);
        }

        [Test]
        public async Task Record_Failed_Attempt_Increments_Failed_Attempts()
        {
            var user = new Model.User
            {
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        FailedAttempts = 1
                    }
                }
            };

            _mockApplicationMessage.Setup(m => m.Login_Screen_Account_Locked_Next_Attempt(It.IsAny<string>()))
                .ReturnsAsync(new Model.Application_Message { Message = "Account Locked Next Attempt" });

            var result = await _logging.Record_Failed_Attempt(user, "testUser");

            Assert.That(result.Message, Is.EqualTo("Account Locked Next Attempt"));
            Assert.That(user.ConfigurationSettings.Account.FailedAttempts, Is.EqualTo(2));
            _mockUser.Verify(u => u.Save(It.IsAny<Model.User>()), Times.Once);
        }

        [Test]
        public async Task Record_Failed_Attempt_Initializes_Failed_Attempts_When_Null()
        {
            var user = new Model.User
            {
                ConfigurationSettings = null
            };

            _mockApplicationMessage.Setup(m => m.Login_Screen_Invalid_Password())
                .ReturnsAsync(new Model.Application_Message { Message = "Invalid Password" });

            var result = await _logging.Record_Failed_Attempt(user, "testUser");

            Assert.That(result.Message, Is.EqualTo("Invalid Password"));
            Assert.That(user.ConfigurationSettings, Is.Not.Null);
            Assert.That(user.ConfigurationSettings.Account, Is.Not.Null);
            Assert.That(user.ConfigurationSettings.Account.FailedAttempts, Is.EqualTo(1));
            _mockUser.Verify(u => u.Save(It.IsAny<Model.User>()), Times.Once);
        }

        [Test]
        public async Task Record_Failed_Attempt_Initializes_Failed_Attempts_When_Account_Null()
        {
            var user = new Model.User
            {
                ConfigurationSettings = new Model.UserInstance.Configuration() { 
                 Account = null
                }
            };

            _mockApplicationMessage.Setup(m => m.Login_Screen_Invalid_Password())
                .ReturnsAsync(new Model.Application_Message { Message = "Invalid Password" });

            var result = await _logging.Record_Failed_Attempt(user, "testUser");

            Assert.That(result.Message, Is.EqualTo("Invalid Password"));
            Assert.That(user.ConfigurationSettings, Is.Not.Null);
            Assert.That(user.ConfigurationSettings.Account, Is.Not.Null);
            Assert.That(user.ConfigurationSettings.Account.FailedAttempts, Is.EqualTo(1));
            _mockUser.Verify(u => u.Save(It.IsAny<Model.User>()), Times.Once);
        }

        [Test]
        public async Task Record_LogIn_Attempt_Saves_Login_Attempt()
        {
            var context = new DefaultHttpContext();
            context.Connection.RemoteIpAddress = IPAddress.Parse("127.0.0.1");

            _mockHttpContextAccessor.Setup(h => h.HttpContext).Returns(context);

            await _logging.Record_LogIn_Attempt(true, "testUser", "password", 1);

            _mockUserLogin.Verify(ul => ul.Save(It.Is<Model.User_Login>(u =>
                u.User_Name == "testUser" &&
                u.Correct == true &&
                u.Password == "password" &&
                u.Ip == "127.0.0.1" &&
                u.User_Id == 1)), Times.Once);
        }
    }
}
