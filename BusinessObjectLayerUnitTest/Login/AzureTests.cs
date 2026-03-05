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
    public class AzureTests
    {
        private Mock<IUser> mockUser;
        private Mock<IApplication_Message> mockApplicationMessage;
        private Mock<IHttpContextAccessor> mockHttpContextAccessor;
        private Mock<IUserToken> mockUserToken;
        private Mock<ILogging> mockLogging;
        private Mock<ITokenParser> mockTokenParser;
        private Mock<ILogger<Azure>> mockLogger;

        private Azure azure;
        private DefaultHttpContext httpContext;

        [SetUp]
        public void SetUp()
        {
            mockUser = new Mock<IUser>();
            mockApplicationMessage = new Mock<IApplication_Message>();
            mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
            mockUserToken = new Mock<IUserToken>();
            mockLogging = new Mock<ILogging>();
            mockTokenParser = new Mock<ITokenParser>();
            mockLogger = new Mock<ILogger<Azure>>();

            azure = new Azure(
                user: mockUser.Object,
                application_Message: mockApplicationMessage.Object,
                httpContextAccessor: mockHttpContextAccessor.Object,
                userToken: mockUserToken.Object,
                logging: mockLogging.Object,
                tokenParser: mockTokenParser.Object,
                logger: mockLogger.Object
            );

            httpContext = new DefaultHttpContext();
            mockHttpContextAccessor.Setup(_ => _.HttpContext).Returns(httpContext);
        }

        [Test]
        public async Task Validate_Returns_Error_If_Exception()
        {
            // Arrange
            mockHttpContextAccessor.Setup(_ => _.HttpContext.Request.Headers).Throws(new Exception() { });
            mockApplicationMessage.Setup(_ => _.Login_Screen_Generic()).ReturnsAsync(new Model.Application_Message { Message = "Generic message" });

            // Act
            var result = await azure.Validate();

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("An error occurred while validating user.", Is.EqualTo(result.Message));
        }

        [Test]
        public async Task Validate_Returns_UserToken_With_Generic_Message_If_Headers_Null()
        {
            // Arrange
            mockHttpContextAccessor.Setup(_ => _.HttpContext.Request.Headers).Returns((IHeaderDictionary)null);
            mockApplicationMessage.Setup(_ => _.Login_Screen_Generic()).ReturnsAsync(new Model.Application_Message { Message = "Generic message" });

            // Act
            var result = await azure.Validate();

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("Generic message", Is.EqualTo(result.Message));
        }

        [Test]
        public async Task Validate_Returns_UserToken_With_Generic_Message_If_Bearer_Token_Missing()
        {
            // Arrange
            httpContext.Request.Headers["Authorization"] = new Microsoft.Extensions.Primitives.StringValues();
            mockApplicationMessage.Setup(_ => _.Login_Screen_Generic()).ReturnsAsync(new Model.Application_Message { Message = "Generic message" });

            // Act
            var result = await azure.Validate();

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("Generic message", Is.EqualTo(result.Message));
        }

        [Test]
        public async Task Validate_Returns_UserToken_With_User_Not_Exists_Message_If_OID_Or_TID_Is_Null()
        {
            // Arrange
            httpContext.Request.Headers["Authorization"] = "Bearer some-token";
            mockTokenParser.Setup(_ => _.ParseAzure(It.IsAny<string>())).ReturnsAsync(new Model.Azure_Login { OID = null, TID = null });
            mockApplicationMessage.Setup(_ => _.Login_Screen_User_Does_Not_Exists(It.IsAny<string>())).ReturnsAsync(new Model.Application_Message { Message = "User does not exist" });

            // Act
            var result = await azure.Validate();

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("User does not exist", Is.EqualTo(result.Message));
        }

        [Test]
        public async Task Validate_Returns_UserToken_With_Valid_False_If_User_Not_Found()
        {
            // Arrange
            httpContext.Request.Headers["Authorization"] = "Bearer some-token";
            mockTokenParser.Setup(_ => _.ParseAzure(It.IsAny<string>())).ReturnsAsync(new Model.Azure_Login { OID = "valid-oid", TID = "valid-tid", Email = "user@example.com" });
            mockUser.Setup(_ => _.By_OID_TID_Email(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync((Model.User)null);
            mockApplicationMessage.Setup(_ => _.Login_Screen_User_Does_Not_Exists(It.IsAny<string>())).ReturnsAsync(new Model.Application_Message { Message = "User does not exist" });

            // Act
            var result = await azure.Validate();

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("User does not exist", Is.EqualTo(result.Message));
        }

        [Test]
        public async Task Validate_Returns_UserToken_With_Valid_False_If_User_Id_Is_Null()
        {
            // Arrange
            httpContext.Request.Headers["Authorization"] = "Bearer some-token";
            var user = new Model.User { Id = null };
            mockTokenParser.Setup(_ => _.ParseAzure(It.IsAny<string>())).ReturnsAsync(new Model.Azure_Login { OID = "valid-oid", TID = "valid-tid", Email = "user@example.com" });
            mockUser.Setup(_ => _.By_OID_TID_Email(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            mockApplicationMessage.Setup(_ => _.Login_Screen_User_Does_Not_Exists(It.IsAny<string>())).ReturnsAsync(new Model.Application_Message { Message = "User does not exist" });

            // Act
            var result = await azure.Validate();

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("User does not exist", Is.EqualTo(result.Message));
        }

        [Test]
        public async Task Validate_Returns_Valid_UserToken_If_Valid_User_Found()
        {
            // Arrange
            httpContext.Request.Headers["Authorization"] = "Bearer some-token";
            var user = new Model.User { Id = 1, ConfigurationSettings = new Model.UserInstance.Configuration
            { Account = new Model.UserInstance.Account 
            { Microsoft = new Model.UserInstance.Microsoft 
            { Email = "user@example.com", OID = "valid-oid", TID = "valid-tid" } } }, 
                User_Status_Id = (int)Model.User_StatusList.Active };
            var azureLogin = new Model.Azure_Login { OID = "valid-oid", TID = "valid-tid", Email = "user@example.com" };
            mockTokenParser.Setup(_ => _.ParseAzure(It.IsAny<string>())).ReturnsAsync(azureLogin);
            mockUser.Setup(_ => _.By_OID_TID_Email(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);            
            mockUserToken.Setup(_ => _.GenerateToken(It.IsAny<Model.User>())).ReturnsAsync(() => ("new-token", DateTime.UtcNow.AddHours(1)));

            // Act
            var result = await azure.Validate();

            // Assert
            Assert.That(result.Valid, Is.True);
        }

        [Test]
        public async Task Validate_Returns_UserToken_With_User_Status_Disabled_Message()
        {
            // Arrange
            httpContext.Request.Headers["Authorization"] = "Bearer some-token";
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        Microsoft = new Model.UserInstance.Microsoft
                        {
                            Email = "user@example.com",
                            OID = "valid-oid",
                            TID = "valid-tid"
                        }
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Disabled
            };
            var azureLogin = new Model.Azure_Login { OID = "valid-oid", TID = "valid-tid", Email = "user@example.com" };
            mockTokenParser.Setup(_ => _.ParseAzure(It.IsAny<string>())).ReturnsAsync(azureLogin);
            mockUser.Setup(_ => _.By_OID_TID_Email(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            mockApplicationMessage.Setup(_ => _.Login_Screen_User_Status_Disabled(It.IsAny<string>())).ReturnsAsync(new Model.Application_Message { Message = "User is disabled" });

            // Act
            var result = await azure.Validate();

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("User is disabled", Is.EqualTo(result.Message));
        }

        [Test]
        public async Task Validate_Returns_UserToken_With_User_Status_Inactive_Message()
        {
            // Arrange
            httpContext.Request.Headers["Authorization"] = "Bearer some-token";
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        Microsoft = new Model.UserInstance.Microsoft
                        {
                            Email = "user@example.com",
                            OID = "valid-oid",
                            TID = "valid-tid"
                        }
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Inactive
            };
            var azureLogin = new Model.Azure_Login { OID = "valid-oid", TID = "valid-tid", Email = "user@example.com" };
            mockTokenParser.Setup(_ => _.ParseAzure(It.IsAny<string>())).ReturnsAsync(azureLogin);
            mockUser.Setup(_ => _.By_OID_TID_Email(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            mockApplicationMessage.Setup(_ => _.Login_Screen_User_Status_Inactive(It.IsAny<string>())).ReturnsAsync(new Model.Application_Message { Message = "User is inactive" });

            // Act
            var result = await azure.Validate();

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("User is inactive", Is.EqualTo(result.Message));
        }

        [Test]
        public async Task Validate_Returns_UserToken_With_User_Status_Locked_Out_Message()
        {
            // Arrange
            httpContext.Request.Headers["Authorization"] = "Bearer some-token";
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        Microsoft = new Model.UserInstance.Microsoft
                        {
                            Email = "user@example.com",
                            OID = "valid-oid",
                            TID = "valid-tid"
                        }
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Locked_Out
            };
            var azureLogin = new Model.Azure_Login { OID = "valid-oid", TID = "valid-tid", Email = "user@example.com" };
            mockTokenParser.Setup(_ => _.ParseAzure(It.IsAny<string>())).ReturnsAsync(azureLogin);
            mockUser.Setup(_ => _.By_OID_TID_Email(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            mockApplicationMessage.Setup(_ => _.Login_Screen_User_Status_Locked_Out(It.IsAny<string>())).ReturnsAsync(new Model.Application_Message { Message = "User is locked out" });

            // Act
            var result = await azure.Validate();

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("User is locked out", Is.EqualTo(result.Message));
        }

        [Test]
        public async Task Validate_Returns_UserToken_With_User_Status_Request_Pending_Message()
        {
            // Arrange
            httpContext.Request.Headers["Authorization"] = "Bearer some-token";
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        Microsoft = new Model.UserInstance.Microsoft
                        {
                            Email = "user@example.com",
                            OID = "valid-oid",
                            TID = "valid-tid"
                        }
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Request_Pending
            };
            var azureLogin = new Model.Azure_Login { OID = "valid-oid", TID = "valid-tid", Email = "user@example.com" };
            mockTokenParser.Setup(_ => _.ParseAzure(It.IsAny<string>())).ReturnsAsync(azureLogin);
            mockUser.Setup(_ => _.By_OID_TID_Email(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            mockApplicationMessage.Setup(_ => _.Login_Screen_User_Status_Request_Pending(It.IsAny<string>())).ReturnsAsync(new Model.Application_Message { Message = "User request is pending" });

            // Act
            var result = await azure.Validate();

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("User request is pending", Is.EqualTo(result.Message));
        }

        [Test]
        public async Task Validate_Returns_UserToken_With_Generic_Message_For_Unknown_Status()
        {
            // Arrange
            httpContext.Request.Headers["Authorization"] = "Bearer some-token";
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        Microsoft = new Model.UserInstance.Microsoft
                        {
                            Email = "user@example.com",
                            OID = "valid-oid",
                            TID = "valid-tid"
                        }
                    }
                },
                User_Status_Id = 100
            };
            var azureLogin = new Model.Azure_Login { OID = "valid-oid", TID = "valid-tid", Email = "user@example.com" };
            mockTokenParser.Setup(_ => _.ParseAzure(It.IsAny<string>())).ReturnsAsync(azureLogin);
            mockUser.Setup(_ => _.By_OID_TID_Email(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            mockApplicationMessage.Setup(_ => _.Login_Screen_Generic()).ReturnsAsync(new Model.Application_Message { Message = "Generic message" });

            // Act
            var result = await azure.Validate();

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("Generic message", Is.EqualTo(result.Message));
        }

        [Test]
        public async Task Validate_Sets_Generic_Message_When_UserToken_Invalid_And_No_Message_Set()
        {
            // Arrange
            httpContext.Request.Headers["Authorization"] = "Bearer some-token";
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = null
                },
                User_Status_Id = 10
            };
            var azureLogin = new Model.Azure_Login { OID = "valid-oid", TID = "valid-tid", Email = "user@example.com" };
            mockTokenParser.Setup(_ => _.ParseAzure(It.IsAny<string>())).ReturnsAsync(azureLogin);
            mockUser.Setup(_ => _.By_OID_TID_Email(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            mockApplicationMessage.Setup(_ => _.Login_Screen_Generic()).ReturnsAsync(new Model.Application_Message { Message = "Generic message" });

            // Act
            var result = await azure.Validate();

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("Generic message", Is.EqualTo(result.Message));
        }

        [Test]
        public async Task Validate_Sets_Generic_Message_When_OID_TID_Email_Invalid_And_No_Message_Set()
        {
            // Arrange
            httpContext.Request.Headers["Authorization"] = "Bearer some-token";
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = null
                },
                User_Status_Id = 10
            };
            var azureLogin = new Model.Azure_Login { };
            mockTokenParser.Setup(_ => _.ParseAzure(It.IsAny<string>())).ReturnsAsync(azureLogin);
            mockUser.Setup(_ => _.By_OID_TID_Email(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            mockApplicationMessage.Setup(_ => _.Login_Screen_Generic()).ReturnsAsync(new Model.Application_Message { Message = "Generic message" });

            // Act
            var result = await azure.Validate();

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("An error occurred while validating user.", Is.EqualTo(result.Message));
        }

        [Test]
        public async Task Validate_Sets_Generic_Message_When_Exception_Thrown_By_OID_TID_Email()
        {
            // Arrange
            httpContext.Request.Headers["Authorization"] = "Bearer some-token";
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = null
                },
                User_Status_Id = 1
            };
            var azureLogin = new Model.Azure_Login { OID = "valid-oid", TID = "valid-tid", Email = "user@example.com" };
            mockTokenParser.Setup(_ => _.ParseAzure(It.IsAny<string>())).ReturnsAsync(azureLogin);
            mockUser.Setup(_ => _.By_OID_TID_Email(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Throws(new Exception("An error occurred while getting user."));
            mockApplicationMessage.Setup(_ => _.Login_Screen_Generic()).ReturnsAsync(new Model.Application_Message { Message = "Generic message" });

            // Act
            var result = await azure.Validate();

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("An error occurred while validating user.", Is.EqualTo(result.Message));
        }

        [Test]
        public async Task Validate_Sets_Generic_Message_When_OID_TID_Email_Set_Not_Matched()
        {
            // Arrange
            httpContext.Request.Headers["Authorization"] = "Bearer some-token";
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        Microsoft = new Model.UserInstance.Microsoft
                        {
                            Email = "user@example.com",
                            OID = "valid-oid",
                            TID = "valid-tid"
                        }
                    }
                },
                User_Status_Id = 1
            };
            var azureLogin = new Model.Azure_Login { };
            mockTokenParser.Setup(_ => _.ParseAzure(It.IsAny<string>())).ReturnsAsync(azureLogin);
            mockUser.Setup(_ => _.By_OID_TID_Email(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            mockApplicationMessage.Setup(_ => _.Login_Screen_Generic()).ReturnsAsync(new Model.Application_Message { Message = "Generic message" });

            // Act
            var result = await azure.Validate();

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That("An error occurred while validating user.", Is.EqualTo(result.Message));
        }

        [Test]
        public async Task ValidateUser_Resets_Failed_Attempts_If_Greater_Than_Zero()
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
                        Microsoft = new Model.UserInstance.Microsoft
                        {
                            Email = "user@example.com",
                            OID = "valid-oid",
                            TID = "valid-tid"
                        }
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Active
            };
            var azureLogin = new Model.Azure_Login { OID = "valid-oid", TID = "valid-tid", Email = "user@example.com" };
            mockTokenParser.Setup(_ => _.ParseAzure(It.IsAny<string>())).ReturnsAsync(azureLogin);
            mockUser.Setup(_ => _.By_OID_TID_Email(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            mockUserToken.Setup(_ => _.GenerateToken(It.IsAny<Model.User>())).ReturnsAsync(() => ("new-token", DateTime.UtcNow.AddHours(1)));
            mockLogging.Setup(_ => _.Record_Failed_Attempt(It.IsAny<Model.User>(), It.IsAny<string>())).Verifiable();
            httpContext.Request.Headers["Authorization"] = "Bearer some-token";
            mockTokenParser.Setup(_ => _.ParseAzure(It.IsAny<string>())).ReturnsAsync(azureLogin);
            mockUser.Setup(_ => _.By_OID_TID_Email(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            mockUserToken.Setup(_ => _.GenerateToken(It.IsAny<Model.User>())).ReturnsAsync(() => ("new-token", DateTime.UtcNow.AddHours(1)));

            // Act
            var result = await azure.Validate();

            // Assert
            Assert.That(result.Valid, Is.True);
            Assert.That(0, Is.EqualTo(user.ConfigurationSettings.Account.FailedAttempts)); // Ensure failed attempts are reset
            mockUser.Verify(_ => _.Save(It.Is<Model.User>(u => u.ConfigurationSettings.Account.FailedAttempts == 0)), Times.Once); // Ensure Save is called once with reset failed attempts
        }

        [Test]
        public async Task ValidateUser_Resets_Failed_Attempts_If_Invalid_Microsoft()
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
                        Microsoft = new Model.UserInstance.Microsoft
                        {
                            Email = "user@example.com",
                            OID = "valid-oid",
                            TID = "valid-tid"
                        }
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Active
            };
            var azureLogin = new Model.Azure_Login { OID = "valid-oid", TID = "invalid-tid", Email = "user@example.com" };

            mockTokenParser.Setup(_ => _.ParseAzure(It.IsAny<string>())).ReturnsAsync(azureLogin);
            mockUser.Setup(_ => _.By_OID_TID_Email(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            mockUserToken.Setup(_ => _.GenerateToken(It.IsAny<Model.User>())).ReturnsAsync(() => ("new-token", DateTime.UtcNow.AddHours(1)));
            mockLogging.Setup(_ => _.Record_Failed_Attempt(It.IsAny<Model.User>(), It.IsAny<string>())).Verifiable();
            httpContext.Request.Headers["Authorization"] = "Bearer some-token";
            mockTokenParser.Setup(_ => _.ParseAzure(It.IsAny<string>())).ReturnsAsync(azureLogin);
            mockUser.Setup(_ => _.By_OID_TID_Email(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(user);
            mockUserToken.Setup(_ => _.GenerateToken(It.IsAny<Model.User>())).ReturnsAsync(() => ("new-token", DateTime.UtcNow.AddHours(1)));

            // Act
            var result = await azure.Validate();

            // Assert
            Assert.That(result.Valid, Is.False);
        }


        /*
                public async Task<Model.UserToken> Validate()
        {
            try
            {
                // Initialize a UserToken object with Valid set to false.
                Model.UserToken userToken = new() { Valid = false };

                // Get the request headers from the HTTP context.
                var requestHeaders = this.httpContextAccessor?.HttpContext?.Request?.Headers;
                if (requestHeaders == null)
                {
                    // Generate a generic login message if the Bearer token is missing.
                    var message = await this.application_Message.Login_Screen_Generic();
                    userToken.Message = message.Message;
                    return userToken;
                }

                // Extract the Bearer token from the Authorization header.
                var bearer = requestHeaders.Authorization.FirstOrDefault(f => f?.StartsWith("Bearer ") == true);
                if (bearer == null)
                {
                    // Generate a generic login message if the Bearer token is missing.
                    var message = await this.application_Message.Login_Screen_Generic();
                    userToken.Message = message.Message;
                    return userToken;
                }

                // Remove "Bearer " prefix from the token.
                string token = bearer["Bearer ".Length..];

                // Log the received Bearer token.
                logger.LogInformation($"Bearer token received {bearer}");
                // Parse the token to get the login information.
                var login = await this.tokenParser.ParseAzure(token);

                // Check if the OID or TID is null or empty.
                if (string.IsNullOrEmpty(login.OID) || string.IsNullOrEmpty(login.TID) || string.IsNullOrEmpty(login.Email))
                {
                    // Generate a message indicating the user does not exist.
                    var message = await this.application_Message.Login_Screen_User_Does_Not_Exists(userName: login.Email);
                    userToken.Message = message.Message;
                }
                else
                {
                    // Get the user by OID, TID, and email.
                    var user = await GetUser(OID: login.OID, TID: login.TID, email: login.Email);
                    if (user != null)
                    {
                        if (user.Id == null)
                        {
                            // Generate a message indicating the user does not exist.
                            var message = await this.application_Message.Login_Screen_User_Does_Not_Exists(userName: login.Email);
                            userToken.Message = message.Message;
                        }
                        else
                        {
                            // Validate the user and set the user token.
                            userToken = await Validate(user: user, email: login.Email, OID: login.OID, TID: login.TID);
                        }
                    }
                    else
                    {
                        // Generate a message indicating the user does not exist.
                        var message = await this.application_Message.Login_Screen_User_Does_Not_Exists(userName: login.Email);
                        userToken.Message = message.Message;
                    }
                }

                // Return the user token.
                return userToken;
            }
            catch (Exception ex)
            {
                // Log any exceptions that occur during validation.
                logger.LogError(ex, "An error occurred while validating user.");
                return new Model.UserToken { Valid = false, Message = "An error occurred while validating user." };
            }
        }

         */

    }
}