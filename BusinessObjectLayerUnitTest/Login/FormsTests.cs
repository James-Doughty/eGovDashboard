using NUnit.Framework;
using BusinessObjectLayer;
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

namespace BusinessObjectLayerUnitTest.Login
{
    [TestFixture]
    public class FormsTests
    {
        private Mock<DataAccessLayer.IUser> mockUser;
        private Mock<IApplication_Message> mockApplicationMessage;
        private Mock<ILogging> mockLogging;
        private Mock<IHttpContextAccessor> mockHttpContextAccessor;
        private Mock<IUserToken> mockUserToken;
        private Mock<DataAccessLayer.IContact> mockContact;
        private Mock<ILogger<BusinessObjectLayer.Login.Forms>> mockLogger;

        private BusinessObjectLayer.Login.Forms forms;
        private DefaultHttpContext httpContext;

        [SetUp]
        public void SetUp()
        {
            mockUser = new Mock<DataAccessLayer.IUser>();
            mockApplicationMessage = new Mock<IApplication_Message>();
            mockLogging = new Mock<ILogging>();
            mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            mockUserToken = new Mock<IUserToken>();
            mockContact = new Mock<DataAccessLayer.IContact>();
            mockLogger = new Mock<ILogger<BusinessObjectLayer.Login.Forms>>();

            forms = new BusinessObjectLayer.Login.Forms(
                user: mockUser.Object,
                application_Message: mockApplicationMessage.Object,
                logging: mockLogging.Object,
                httpContextAccessor: mockHttpContextAccessor.Object,
                userToken: mockUserToken.Object,
                contact: mockContact.Object,
                logger: mockLogger.Object
            );

            httpContext = new DefaultHttpContext();
            mockHttpContextAccessor.Setup(_ => _.HttpContext).Returns(httpContext);
        }

        [Test]
        public async Task Validate_Returns_UserToken_With_User_Does_Not_Exist_Message_When_UserName_Or_Password_Is_Null_Or_Empty()
        {
            // Arrange
            var login = new Model.Forms_Login { UserName = null, Password = null };
            mockApplicationMessage.Setup(_ => _.Login_Screen_User_Does_Not_Exists(It.IsAny<string>())).ReturnsAsync(new Model.Application_Message { Message = "User does not exist" });

            // Act
            var result = await forms.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("User does not exist", Is.EqualTo(result.Message));
        }

        [Test]
        public async Task Validate_Returns_UserToken_With_User_Does_Not_Exist_Message_When_User_Not_Found()
        {
            // Arrange
            var login = new Model.Forms_Login { UserName = "user@example.com", Password = "password" };
            mockUser.Setup(_ => _.By_UserName(It.IsAny<string>())).ReturnsAsync((Model.User)null);
            mockUser.Setup(_ => _.By_Email(It.IsAny<string>())).ReturnsAsync((Model.User)null);
            mockApplicationMessage.Setup(_ => _.Login_Screen_User_Does_Not_Exists(It.IsAny<string>())).ReturnsAsync(new Model.Application_Message { Message = "User does not exist" });

            // Act
            var result = await forms.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("User does not exist", Is.EqualTo(result.Message));
        }


        [Test]
        public async Task Validate_Throws_User_Exception()
        {
            // Arrange
            var user = new Model.User
            {
                Id = null,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        FailedAttempts = 3, // Set failed attempts greater than 0
                        Forms = new Model.UserInstance.Forms
                        {
                            UserName = "user@example.com",
                            Password = BCrypt.Net.BCrypt.HashPassword("password")
                        }
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Active
            };
            // Arrange
            var login = new Model.Forms_Login { UserName = "user@example.com", Password = "password" };
            mockUser.Setup(_ => _.By_UserName(It.IsAny<string>())).Throws(new Exception("An error occurred while validating user."));
            mockUser.Setup(_ => _.By_Email(It.IsAny<string>())).ReturnsAsync((Model.User)null);
            mockApplicationMessage.Setup(_ => _.Login_Screen_User_Does_Not_Exists(It.IsAny<string>())).ReturnsAsync(new Model.Application_Message { Message = "User does not exist" });

            // Act
            var result = await forms.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("User does not exist", Is.EqualTo(result.Message));
        }



        [Test]
        public async Task Validate_Forms_Null_Exception()
        {
            // Arrange
            var user = new Model.User
            {
                Id = null,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        FailedAttempts = 3, // Set failed attempts greater than 0
                        Forms = new Model.UserInstance.Forms
                        {
                            UserName = "user@example.com",
                            Password = BCrypt.Net.BCrypt.HashPassword("password")
                        }
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Active
            };
            // Arrange
            var login = new Model.Forms_Login { UserName = "user@example.com", Password = "password" };
            mockApplicationMessage.Setup(_ => _.Login_Screen_Generic()).ReturnsAsync(new Model.Application_Message { Message = "User does not exist" });

            // Act
            var result = await forms.Validate(null);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("User does not exist", Is.EqualTo(result.Message));
        }


        [Test]
        public async Task Validate_Forms_UserStatus_Null_Exception()
        {
            // Arrange
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        FailedAttempts = 3, // Set failed attempts greater than 0
                        Forms = new Model.UserInstance.Forms
                        {
                            UserName = "user@example.com",
                            Password = BCrypt.Net.BCrypt.HashPassword("password")
                        }
                    }
                },
                User_Status_Id = null
            };
            // Arrange
            var login = new Model.Forms_Login { UserName = "user@example.com", Password = "password" };
            mockApplicationMessage.Setup(_ => _.Login_Screen_Generic()).ReturnsAsync(new Model.Application_Message { Message = "User does not exist" });
            mockUser.Setup(_ => _.By_UserName(It.IsAny<string>())).ReturnsAsync((Model.User)user);

            // Act
            var result = await forms.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("User does not exist", Is.EqualTo(result.Message));
        }


        [Test]
        public async Task Validate_Forms_Throw_Exception()
        {
            // Arrange
            var user = new Model.User
            {
                Id = null,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        FailedAttempts = 3, // Set failed attempts greater than 0
                        Forms = new Model.UserInstance.Forms
                        {
                            UserName = "user@example.com",
                            Password = BCrypt.Net.BCrypt.HashPassword("password")
                        }
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Active
            };
            // Arrange
            var login = new Model.Forms_Login { UserName = "user@example.com", Password = "password" };
            mockApplicationMessage.Setup(_ => _.Login_Screen_Generic()).Throws(new Exception("An error occurred while validating user."));

            // Act
            var result = await forms.Validate(null);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("An error occurred while validating user.", Is.EqualTo(result.Message));
        }

        [Test]
        public async Task Validate_Returns_UserToken_With_User_Does_Not_Exist_Message_When_User_Found_But_Id_Null()
        {
            // Arrange
            var user = new Model.User
            {
                Id = null,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        FailedAttempts = 3, // Set failed attempts greater than 0
                        Forms = new Model.UserInstance.Forms
                        {
                            UserName = "user@example.com",
                            Password = BCrypt.Net.BCrypt.HashPassword("password")
                        }
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Active
            };
            // Arrange
            var login = new Model.Forms_Login { UserName = "user@example.com", Password = "password" };
            mockUser.Setup(_ => _.By_UserName(It.IsAny<string>())).ReturnsAsync((Model.User)user);
            mockUser.Setup(_ => _.By_Email(It.IsAny<string>())).ReturnsAsync((Model.User)user);
            mockApplicationMessage.Setup(_ => _.Login_Screen_User_Does_Not_Exists(It.IsAny<string>())).ReturnsAsync(new Model.Application_Message { Message = "User does not exist" });

            // Act
            var result = await forms.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("User does not exist", Is.EqualTo(result.Message));
        }

        [Test]
        public async Task ValidateUser_Resets_Failed_Password()
        {
            var login = new Model.Forms_Login { UserName = "user@example.com", Password = "password1" };
            // Arrange
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        FailedAttempts = 3, // Set failed attempts greater than 0
                        Forms = new Model.UserInstance.Forms
                        {
                            UserName = "user@example.com",
                            Password = BCrypt.Net.BCrypt.HashPassword("password")
                        }
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Active
            };
            var contact = new Model.Contact { Email = "user@example.com" };
            //var jwtToken = new JwtToken { token = "new-token", expiration = DateTime.UtcNow.AddHours(1) };

            mockContact.Setup(_ => _.By_User_Id(It.IsAny<int>())).ReturnsAsync(contact);
            mockUser.Setup(_ => _.By_UserName(It.IsAny<string>())).ReturnsAsync(user);
            mockUserToken.Setup(_ => _.GenerateToken(It.IsAny<Model.User>())).ReturnsAsync(() => ("new-token", DateTime.UtcNow.AddHours(1)));

            // Act
            var result = await forms.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
        }


        [Test]
        public async Task ValidateUser_Resets_Failed_Attempts_If_Greater_Than_Zero()
        {
            var login = new Model.Forms_Login { UserName = "user@example.com", Password = "password" };
            // Arrange
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        FailedAttempts = 3, // Set failed attempts greater than 0
                        Forms = new Model.UserInstance.Forms
                        {
                            UserName = "user@example.com",
                            Password = BCrypt.Net.BCrypt.HashPassword("password")
                        }
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Active
            };
            var contact = new Model.Contact { Email = "user@example.com" };
            //var jwtToken = new JwtToken { token = "new-token", expiration = DateTime.UtcNow.AddHours(1) };

            mockContact.Setup(_ => _.By_User_Id(It.IsAny<int>())).ReturnsAsync(contact);
            mockUser.Setup(_ => _.By_UserName(It.IsAny<string>())).ReturnsAsync(user);
            mockUserToken.Setup(_ => _.GenerateToken(It.IsAny<Model.User>())).ReturnsAsync(() => ("new-token", DateTime.UtcNow.AddHours(1)));

            // Act
            var result = await forms.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.True);
            Assert.That(0, Is.EqualTo(user.ConfigurationSettings.Account.FailedAttempts)); // Ensure failed attempts are reset
            mockUser.Verify(_ => _.Save(It.Is<Model.User>(u => u.ConfigurationSettings.Account.FailedAttempts == 0)), Times.Once); // Ensure Save is called once with reset failed attempts
        }

        [Test]
        public async Task ValidateUser_Resets_Valid_Old_System()
        {
            var login = new Model.Forms_Login { UserName = "user@example.com", Password = "password" };
            // Arrange

            var password = "" ;
            byte[] hashedPasswordBytes = EncryptData(login.Password);
            password = System.Convert.ToBase64String(hashedPasswordBytes);


            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        FailedAttempts = 3, // Set failed attempts greater than 0
                        Forms = new Model.UserInstance.Forms
                        {
                            UserName = "user@example.com",
                            Password = password
                        }
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Active
            };
            var contact = new Model.Contact { Email = "user@example.com" };
            //var jwtToken = new JwtToken { token = "new-token", expiration = DateTime.UtcNow.AddHours(1) };

            mockContact.Setup(_ => _.By_User_Id(It.IsAny<int>())).ReturnsAsync(contact);
            mockUser.Setup(_ => _.By_UserName(It.IsAny<string>())).ReturnsAsync(user);
            mockUserToken.Setup(_ => _.GenerateToken(It.IsAny<Model.User>())).ReturnsAsync(() => ("new-token", DateTime.UtcNow.AddHours(1)));
            mockUser.Setup(_ => _.Save(It.IsAny<Model.User>())).Verifiable();

            // Act
            var result = await forms.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.True);
        }


        [Test]
        public async Task ValidateUser_Resets_Valid_Old_System_Failure()
        {
            var login = new Model.Forms_Login { UserName = "user@example.com", Password = "password" };
            // Arrange

            var password = "";
            byte[] hashedPasswordBytes = EncryptData(login.Password);
            password = System.Convert.ToBase64String(hashedPasswordBytes);


            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        FailedAttempts = 3, // Set failed attempts greater than 0
                        Forms = new Model.UserInstance.Forms
                        {
                            UserName = "user@example.com",
                            Password = password
                        }
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Active
            };
            var contact = new Model.Contact { Email = "user@example.com" };
            //var jwtToken = new JwtToken { token = "new-token", expiration = DateTime.UtcNow.AddHours(1) };

            mockContact.Setup(_ => _.By_User_Id(It.IsAny<int>())).ReturnsAsync(contact);
            mockUser.Setup(_ => _.By_UserName(It.IsAny<string>())).ReturnsAsync(user);
            mockUserToken.Setup(_ => _.GenerateToken(It.IsAny<Model.User>())).ReturnsAsync(() => ("new-token", DateTime.UtcNow.AddHours(1)));
            mockUser.Setup(_ => _.Save(It.IsAny<Model.User>())).Throws(new Exception(""));

            // Act
            var result = await forms.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
        }

        private Byte[] EncryptData(string Data)
        {
            //The array of bytes that will contain the encrypted value of strPlainText
            Byte[] hashedDataBytes;
            //'The encoder class used to convert strPlainText to an array of bytes
            UTF8Encoding encoder = new UTF8Encoding();

            //Create an instance of the MD5CryptoServiceProvider class
            var md5Hasher = new System.Security.Cryptography.MD5CryptoServiceProvider();

            //Call ComputeHash, passing in the plain-text string as an array of bytes
            //The return value is the encrypted value, as an array of bytes
            hashedDataBytes = md5Hasher.ComputeHash(encoder.GetBytes(Data));

            return hashedDataBytes;
        }


        [Test]
        public async Task ValidateUser_Returns_UserToken_With_User_Status_Disabled_Message()
        {
            var login = new Model.Forms_Login { UserName = "user@example.com", Password = "password" };
            // Arrange
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        Forms = new Model.UserInstance.Forms
                        {
                            UserName = "user@example.com",
                            Password = BCrypt.Net.BCrypt.HashPassword("password")
                        }
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Disabled
            };

            mockApplicationMessage.Setup(_ => _.Login_Screen_User_Status_Disabled(It.IsAny<string>())).ReturnsAsync(new Model.Application_Message { Message = "User is disabled" });
            mockUser.Setup(_ => _.By_UserName(It.IsAny<string>())).ReturnsAsync(user);

            // Act
            var result = await forms.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("User is disabled", Is.EqualTo(result.Message));
        }

        // Additional tests for other user statuses: Inactive, Locked_Out, Request_Pending, etc.

        [Test]
        public async Task ValidateUser_Returns_UserToken_With_User_Status_Inactive_Message()
        {
            var login = new Model.Forms_Login { UserName = "user@example.com", Password = "password" };
            // Arrange
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        Forms = new Model.UserInstance.Forms
                        {
                            UserName = "user@example.com",
                            Password = BCrypt.Net.BCrypt.HashPassword("password")
                        }
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Inactive
            };

            mockApplicationMessage.Setup(_ => _.Login_Screen_User_Status_Inactive(It.IsAny<string>())).ReturnsAsync(new Model.Application_Message { Message = "User is inactive" });
            mockUser.Setup(_ => _.By_UserName(It.IsAny<string>())).ReturnsAsync(user);

            // Act
            var result = await forms.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("User is inactive", Is.EqualTo(result.Message));
        }

        [Test]
        public async Task ValidateUser_Returns_UserToken_With_User_Status_Locked_Out_Message()
        {
            var login = new Model.Forms_Login { UserName = "user@example.com", Password = "password" };
            // Arrange
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        Forms = new Model.UserInstance.Forms
                        {
                            UserName = "user@example.com",
                            Password = BCrypt.Net.BCrypt.HashPassword("password")
                        }
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Locked_Out
            };

            mockApplicationMessage.Setup(_ => _.Login_Screen_User_Status_Locked_Out(It.IsAny<string>())).ReturnsAsync(new Model.Application_Message { Message = "User is locked out" });
            mockUser.Setup(_ => _.By_UserName(It.IsAny<string>())).ReturnsAsync(user);

            // Act
            var result = await forms.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("User is locked out", Is.EqualTo(result.Message));
        }

        [Test]
        public async Task ValidateUser_Returns_UserToken_With_User_Status_Request_Pending_Message()
        {
            var login = new Model.Forms_Login { UserName = "user@example.com", Password = "password" };
            // Arrange
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        Forms = new Model.UserInstance.Forms
                        {
                            UserName = "user@example.com",
                            Password = BCrypt.Net.BCrypt.HashPassword("password")
                        }
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Request_Pending
            };

            mockApplicationMessage.Setup(_ => _.Login_Screen_User_Status_Request_Pending(It.IsAny<string>())).ReturnsAsync(new Model.Application_Message { Message = "User request is pending" });
            mockUser.Setup(_ => _.By_UserName(It.IsAny<string>())).ReturnsAsync(user);

            // Act
            var result = await forms.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("User request is pending", Is.EqualTo(result.Message));
        }

        [Test]
        public async Task ValidateUser_Returns_UserToken_With_User_Status_Unknown_Message()
        {
            var login = new Model.Forms_Login { UserName = "user@example.com", Password = "password" };
            // Arrange
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        Forms = new Model.UserInstance.Forms
                        {
                            UserName = "user@example.com",
                            Password = BCrypt.Net.BCrypt.HashPassword("password")
                        }
                    }
                },
                User_Status_Id = 10
            };

            mockUser.Setup(_ => _.By_UserName(It.IsAny<string>())).ReturnsAsync(user);
            mockApplicationMessage.Setup(_ => _.Login_Screen_Generic()).ReturnsAsync(new Model.Application_Message { Message = "User does not exist" });

            // Act
            var result = await forms.Validate(login);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("User does not exist", Is.EqualTo(result.Message));
        }
    }
}
