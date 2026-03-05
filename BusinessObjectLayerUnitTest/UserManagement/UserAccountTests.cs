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
using BusinessObjectLayer;
using Twilio.TwiML.Messaging;
using Twilio.Rest.Serverless.V1.Service;


namespace BusinessObjectLayerUnitTest.UserManagement
{
    [ExcludeFromCodeCoverage]
    [TestFixture]
    public class UserAccountTests
    {
        private Mock<DataAccessLayer.IUser> mockUser;
        private Mock<DataAccessLayer.IContact> mockContact;
        private Mock<IUserToken> mockUserToken;
        private Mock<DataAccessLayer.IApplication_Email> mockApplicationEmail;
        private Mock<DataAccessLayer.IConfiguration> mockConfiguration;
        private Mock<BusinessObjectLayer.IEmailSender> mockEmailSender;
        private Mock<DataAccessLayer.IUser_Merchant> mockUserMerchant;
        private Mock<IUser_Terminal> mockUserTerminal;
        private Mock<DataAccessLayer.IUser_Password_Reset> mockUserPasswordReset;
        private Mock<IPasswordReset> mockPasswordReset;
        private Mock<DataAccessLayer.IPassword_Expiration> mockPasswordExpiration;
        private Mock<DataAccessLayer.IUser_Password> mockUserPassword;
        private Mock<BusinessObjectLayer.UserAccount.IUser_Payload> mockUserPayload;
        private Mock<ILogger<BusinessObjectLayer.UserManagement.User_Account>> mockLogger;
        private Mock<IApplication_Message> mockApplicationMessage;

        private BusinessObjectLayer.UserManagement.User_Account userAccount;

        [SetUp]
        public void SetUp()
        {
            mockUser = new Mock<DataAccessLayer.IUser>();
            mockContact = new Mock<DataAccessLayer.IContact>();
            mockUserToken = new Mock<IUserToken>();
            mockApplicationEmail = new Mock<DataAccessLayer.IApplication_Email>();
            mockConfiguration = new Mock<DataAccessLayer.IConfiguration>();
            mockEmailSender = new Mock<BusinessObjectLayer.IEmailSender>();
            mockUserMerchant = new Mock<DataAccessLayer.IUser_Merchant>();
            mockUserTerminal = new Mock<IUser_Terminal>();
            mockUserPasswordReset = new Mock<DataAccessLayer.IUser_Password_Reset>();
            mockPasswordReset = new Mock<IPasswordReset>();
            mockPasswordExpiration = new Mock<DataAccessLayer.IPassword_Expiration>();
            mockUserPassword = new Mock<DataAccessLayer.IUser_Password>();
            mockUserPayload = new Mock<BusinessObjectLayer.UserAccount.IUser_Payload>();
            mockLogger = new Mock<ILogger<BusinessObjectLayer.UserManagement.User_Account>>();
            mockApplicationMessage = new Mock<IApplication_Message>();

            userAccount = new BusinessObjectLayer.UserManagement.User_Account(
                mockUserToken.Object,
                mockUserPasswordReset.Object,
                mockUser.Object,
                mockContact.Object,
                mockConfiguration.Object,
                mockApplicationEmail.Object,
                mockEmailSender.Object,
                mockUserMerchant.Object,
                mockUserTerminal.Object,
                mockPasswordReset.Object,
                mockPasswordExpiration.Object,
                mockUserPassword.Object,
                mockUserPayload.Object,
                mockLogger.Object,
                mockApplicationMessage.Object);
        }

        [Test]
        public async Task Current_WhenUserIsAuthenticated_ReturnsUserAccount()
        {
            // Arrange
            var userId = 1;
            var user = new Model.User { Id = userId };
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            var userAccountModel = new Model.User_Account { Id = userId };
            mockUser.Setup(u => u.By_Id(userId)).ReturnsAsync(new Model.User { Id = userId });

            // Act
            var result = await userAccount.Current();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(userId));
        }

        [Test]
        public async Task Current_WhenUserIsNotAuthenticated_ReturnsNull()
        {
            // Arrange
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync((Model.User)null);

            // Act
            var result = await userAccount.Current();

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public void Current_WhenExceptionThrown_LogsErrorAndThrows()
        {
            // Arrange
            var exceptionMessage = "Test exception";
            mockUserToken.Setup(ut => ut.GetUser()).ThrowsAsync(new Exception(exceptionMessage));

            // Act & Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await userAccount.Current());
            Assert.That(ex.Message, Is.EqualTo(exceptionMessage));
            //mockLogger.Verify(l => l.LogError(It.IsAny<Exception>(), "An error occurred while retrieving the current user account."), Times.Once);
        }

        [Test]
        public async Task Current_WhenExceptionThrown_LogsErrorAndThrows_2()
        {
            // Arrange
            var exceptionMessage = "An error occurred while retrieving the user account for ID";
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(new Model.User() { Id = 1 });
            mockUser.Setup(ut => ut.By_Id(It.IsAny<int?>())).ThrowsAsync(new Exception(exceptionMessage));

            // Act & Assert
            Model.User_Account? result = null;
            result = await userAccount.Current();

            //An error occurred while retrieving the user account for ID
            Assert.That(result, Is.Null);
            mockLogger.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred while retrieving the user account for ID")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Once);
        }


        [Test]
        public async Task Sign_Up_WhenSaveUserFails_ReturnsInvalidResult()
        {
            // Arrange
            var userAccountModel = new Model.User_Account
            {
                Forms = new Model.UserInstance.Forms()
                {
                    UserName = "test@example.com",
                    Password = ""
                },
                Email = "test@example.com"
            };
            mockUser.Setup(u => u.By_UserName(userAccountModel.Email)).ReturnsAsync(new Model.User { Id = null });
            mockConfiguration.Setup(c => c.Default_Role()).ReturnsAsync(new Model.Configuration { Value = "1" });
            mockUser.Setup(u => u.Save(It.IsAny<Model.User>())).ReturnsAsync(new Model.User { Id = null }); ;

            // Act
            var result = await userAccount.Sign_Up(userAccountModel);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo("Failed to save user details."));
            //mockLogger.Verify(l => l.LogError("Failed to save user details."), Times.Once);
        }

        [Test]
        public async Task Sign_Up_WhenExceptionThrown_LogsErrorAndReturnsInvalidResult()
        {
            // Arrange
            var exceptionMessage = "Test exception";
            var userAccountModel = new Model.User_Account
            {
                Forms = new Model.UserInstance.Forms()
                {
                    UserName = "test@example.com",
                    Password = ""
                },
                Email = "test@example.com"
            };
            mockUser.Setup(u => u.By_UserName(userAccountModel.Email)).ReturnsAsync(new Model.User { Id = null });
            mockConfiguration.Setup(c => c.Default_Role()).ReturnsAsync(new Model.Configuration { Value = "1" });
            mockUser.Setup(u => u.Save(It.IsAny<Model.User>())).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await userAccount.Sign_Up(userAccountModel);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo(exceptionMessage));
            //mockLogger.Verify(l => l.LogError(It.IsAny<Exception>(), "An error occurred during the user account save process."), Times.Once);
        }


        [Test]
        public async Task Sign_Up_WhenUserAlreadyExists_ReturnsInvalidResult()
        {
            // Arrange
            var userAccountModel = new Model.User_Account
            {
                Forms = new Model.UserInstance.Forms()
                {
                    UserName = "test@example.com"
                },
                Email = "test@example.com"
            };
            mockUser.Setup(u => u.By_UserName(userAccountModel.Email)).ReturnsAsync(new Model.User { Id = 1 });
            mockApplicationMessage.Setup(am => am.Sign_Up_Account_Exists()).ReturnsAsync(new Model.Application_Message { Message = "User already exists" });

            // Act
            var result = await userAccount.Sign_Up(userAccountModel);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo("User already exists"));
        }

        [Test]
        public async Task Sign_Up_WhenUserDoesNotExist_ReturnsValidResult()
        {
            // Arrange
            var userAccountModel = new Model.User_Account
            {
                Forms = new Model.UserInstance.Forms()
                {
                    UserName = "test@example.com",
                    Password = Guid.NewGuid().ToString()
                },
                Email = "test@example.com",
                Merchant_Terminal_Access = new List<Model.UserMerchant>()
                {
                    new UserMerchant(){
                        Id = 0,
                        MID = "1234567890",
                        Terminals= new List<UserTerminal>(){
                            new UserTerminal() {
                            Id = 0,
                            TID = "1234567890",
                            Terminal_Name ="Test Terminal",
                            Terminal_Level_Access  = true
                            }
                        },
                        Merchant_Name = "Test Merchant",
                        Short_Name  = "Test Merchant",
                        Merchant_Level_Access = false
                    }
                }
            };
            mockUser.Setup(u => u.By_UserName(userAccountModel.Email)).ReturnsAsync(new Model.User { Id = null });
            mockConfiguration.Setup(c => c.Default_Role()).ReturnsAsync(new Model.Configuration { Value = "1" });
            mockApplicationMessage.Setup(am => am.Sign_Up_Account_Created()).ReturnsAsync(new Model.Application_Message { Message = "Account created" });
            mockUser.Setup(u => u.Save(It.IsAny<Model.User>())).ReturnsAsync(new Model.User { Id = 1 });
            mockUser.Setup(u => u.By_Id(It.IsAny<int?>())).ReturnsAsync(new Model.User { Id = 1 });
            mockContact.Setup(c => c.Save(It.IsAny<Model.Contact>())).ReturnsAsync(new Model.Contact { Id = 1 });
            mockUserMerchant.Setup(um => um.Save(It.IsAny<Model.User_Merchant>())).ReturnsAsync(new Model.User_Merchant { User_Id = 1 });
            mockUserMerchant.Setup(um => um.By_User_ID((It.IsAny<int?>()))).ReturnsAsync(new List<Model.User_Merchant>() { new Model.User_Merchant { User_Id = 1, Merchant_Id = 1 } });

            mockUserTerminal.Setup(um => um.Save(It.IsAny<Model.User_Terminal>())).ReturnsAsync(new Model.User_Terminal { User_Id = 1 });
            mockUserTerminal.Setup(um => um.By_User_ID((It.IsAny<int?>()))).ReturnsAsync(new List<Model.User_Terminal>() { new Model.User_Terminal { User_Id = 1, Terminal_Id = 1 } });
            mockPasswordExpiration.Setup(pe => pe.Generate()).ReturnsAsync(new Model.Password_Expiration() { Expiration = DateTime.Now.AddDays(1) });
            mockApplicationEmail.Setup(ae => ae.Generate((int)Application_EmailList.Sign_Up, It.IsAny<string>())).ReturnsAsync(
                new Model.Application_Email()
                {
                    Id = 0,
                    Message = "Generated Signup Message",
                    Name = "Signup Message",
                    Subject = "Signup",
                    Time_Stamp = DateTime.Now,
                    User_Id_Stamp = 0
                });

            List<Model.Contact> agency_admin = new List<Model.Contact>();
            agency_admin.Add(new Model.Contact()
            {
                Email = "test.com",
                First = "First",
                Last = "Last",
                Phone = "1234567890",
                User_Id = 1
            });

            mockContact.Setup(c => c.Agency_Admin(It.IsAny<int?>())).ReturnsAsync(
                agency_admin);

            mockContact.Setup(c => c.By_User_Id(It.IsAny<int?>())).ReturnsAsync(
                new Model.Contact()
                {
                    Email = "test.com",
                    First = "First",
                    Last = "Last",
                    Phone = "1234567890",
                    User_Id = 1
                });
            mockEmailSender.Setup(e => e.SendEmail(
                It.IsAny<IList<Model.EmailAddress>>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<IList<Model.EmailAddress?>>(),
                It.IsAny<int?>())).ReturnsAsync(() => true);
            // Act
            var result = await userAccount.Sign_Up(userAccountModel);

            // Assert
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Message, Is.EqualTo("Account created"));

            mockLogger.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Information),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Email sent successfully to user ID")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Once);
        }

        [Test]
        public async Task Sign_Up_WhenUserDoesExistMicrosoft_ReturnsValidResult()
        {
            // Arrange
            var userAccountModel = new Model.User_Account
            {
                Microsoft = new Model.UserInstance.Microsoft()
                {
                     TID = "",
                     OID="",
                     Email= "test@example.com",
                     EmailVerified=false
                },
                Email = "test@example.com",
                Merchant_Terminal_Access = new List<Model.UserMerchant>()
                {
                    new UserMerchant(){
                        Id = 0,
                        MID = "1234567890",
                        Terminals= new List<UserTerminal>(){
                            new UserTerminal() {
                            Id = 0,
                            TID = "1234567890",
                            Terminal_Name ="Test Terminal",
                            Terminal_Level_Access  = true
                            }
                        },
                        Merchant_Name = "Test Merchant",
                        Short_Name  = "Test Merchant",
                        Merchant_Level_Access = false
                    }
                }
            };
            mockUser.Setup(u => u.By_OID_TID_Email(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(new Model.User { Id = 1 });
            mockConfiguration.Setup(c => c.Default_Role()).ReturnsAsync(new Model.Configuration { Value = "1" });
            mockApplicationMessage.Setup(am => am.Sign_Up_Account_Exists()).ReturnsAsync(new Model.Application_Message { Message = "Account exists" });
            var result = await userAccount.Sign_Up(userAccountModel);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo("Account exists"));
        }

        [Test]
        public async Task Sign_Up_WhenUserDoesExistGoogle_ReturnsValidResult()
        {
            // Arrange
            var userAccountModel = new Model.User_Account
            {
                Google = new Model.UserInstance.Google() { 
                 UserId = "abc",
                  Email="abc@abc.com",
                   EmailVerified=false
                },
                Email = "test@example.com",
                Merchant_Terminal_Access = new List<Model.UserMerchant>()
                {
                    new UserMerchant(){
                        Id = 0,
                        MID = "1234567890",
                        Terminals= new List<UserTerminal>(){
                            new UserTerminal() {
                            Id = 0,
                            TID = "1234567890",
                            Terminal_Name ="Test Terminal",
                            Terminal_Level_Access  = true
                            }
                        },
                        Merchant_Name = "Test Merchant",
                        Short_Name  = "Test Merchant",
                        Merchant_Level_Access = false
                    }
                }
            };
            mockUser.Setup(u => u.By_UserId_Email(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync(new Model.User { Id = 1 });
            mockConfiguration.Setup(c => c.Default_Role()).ReturnsAsync(new Model.Configuration { Value = "1" });
            mockApplicationMessage.Setup(am => am.Sign_Up_Account_Exists()).ReturnsAsync(new Model.Application_Message { Message = "Account exists" });
            //mockUser.Setup(u => u.Save(It.IsAny<Model.User>())).ReturnsAsync(new Model.User { Id = 1 });
            //mockUser.Setup(u => u.By_Id(It.IsAny<int?>())).ReturnsAsync(new Model.User { Id = 1 });
            //mockContact.Setup(c => c.Save(It.IsAny<Model.Contact>())).ReturnsAsync(new Model.Contact { Id = 1 });
            //mockUserMerchant.Setup(um => um.Save(It.IsAny<Model.User_Merchant>())).ReturnsAsync(new Model.User_Merchant { User_Id = 1 });
            //mockUserMerchant.Setup(um => um.By_User_ID((It.IsAny<int?>()))).ReturnsAsync(new List<Model.User_Merchant>() { new Model.User_Merchant { User_Id = 1, Merchant_Id = 1 } });

            //mockUserTerminal.Setup(um => um.Save(It.IsAny<Model.User_Terminal>())).ReturnsAsync(new Model.User_Terminal { User_Id = 1 });
            //mockUserTerminal.Setup(um => um.By_User_ID((It.IsAny<int?>()))).ReturnsAsync(new List<Model.User_Terminal>() { new Model.User_Terminal { User_Id = 1, Terminal_Id = 1 } });
            //mockPasswordExpiration.Setup(pe => pe.Generate()).ReturnsAsync(new Model.Password_Expiration() { Expiration = DateTime.Now.AddDays(1) });
            //mockApplicationEmail.Setup(ae => ae.Generate((int)Application_EmailList.Sign_Up, It.IsAny<string>())).ReturnsAsync(
            //    new Model.Application_Email()
            //    {
            //        Id = 0,
            //        Message = "Generated Signup Message",
            //        Name = "Signup Message",
            //        Subject = "Signup",
            //        Time_Stamp = DateTime.Now,
            //        User_Id_Stamp = 0
            //    });

            //List<Model.Contact> agency_admin = new List<Model.Contact>();
            //agency_admin.Add(new Model.Contact()
            //{
            //    Email = "test.com",
            //    First = "First",
            //    Last = "Last",
            //    Phone = "1234567890",
            //    User_Id = 1
            //});

            //mockContact.Setup(c => c.Agency_Admin(It.IsAny<int?>())).ReturnsAsync(
            //    agency_admin);

            //mockContact.Setup(c => c.By_User_Id(It.IsAny<int?>())).ReturnsAsync(
            //    new Model.Contact()
            //    {
            //        Email = "test.com",
            //        First = "First",
            //        Last = "Last",
            //        Phone = "1234567890",
            //        User_Id = 1
            //    });
            //mockEmailSender.Setup(e => e.SendEmail(
            //    It.IsAny<IList<Model.EmailAddress>>(),
            //    It.IsAny<string>(),
            //    It.IsAny<string>(),
            //    It.IsAny<IList<Model.EmailAddress?>>(),
            //    It.IsAny<int?>())).ReturnsAsync(() => true);
            // Act
            var result = await userAccount.Sign_Up(userAccountModel);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo("Account exists"));
        }

        [Test]
        public async Task Sign_Up_WhenUserDoesNotExist_ThrowsException()
        {
            // Arrange
            var userAccountModel = new Model.User_Account
            {
                Forms = new Model.UserInstance.Forms()
                {
                    UserName = "test@example.com",
                    Password = Guid.NewGuid().ToString()
                },
                Email = "test@example.com",
                Merchant_Terminal_Access = new List<Model.UserMerchant>()
                {
                    new UserMerchant(){
                        Id = 0,
                        MID = "1234567890",
                        Terminals= new List<UserTerminal>(){
                            new UserTerminal() {
                            Id = 0,
                            TID = "1234567890",
                            Terminal_Name ="Test Terminal",
                            Terminal_Level_Access  = true
                            }
                        },
                        Merchant_Name = "Test Merchant",
                        Short_Name  = "Test Merchant",
                        Merchant_Level_Access = false
                    }
                }
            };
            mockUser.Setup(u => u.By_UserName(userAccountModel.Email)).ReturnsAsync(new Model.User { Id = null });
            mockConfiguration.Setup(c => c.Default_Role()).ReturnsAsync(new Model.Configuration { Value = "1" });
            mockApplicationMessage.Setup(am => am.Sign_Up_Account_Created()).ReturnsAsync(new Model.Application_Message { Message = "Account created" });
            mockUser.Setup(u => u.Save(It.IsAny<Model.User>())).ReturnsAsync(new Model.User { Id = 1 });
            mockUser.Setup(u => u.By_Id(It.IsAny<int?>())).ReturnsAsync(new Model.User { Id = 1 });
            mockContact.Setup(c => c.Save(It.IsAny<Model.Contact>())).ReturnsAsync(new Model.Contact { Id = 1 });
            mockUserMerchant.Setup(um => um.Save(It.IsAny<Model.User_Merchant>())).ReturnsAsync(new Model.User_Merchant { User_Id = 1 });
            mockUserMerchant.Setup(um => um.By_User_ID((It.IsAny<int?>()))).ReturnsAsync(new List<Model.User_Merchant>() { new Model.User_Merchant { User_Id = 1, Merchant_Id = 1 } });

            mockUserTerminal.Setup(um => um.Save(It.IsAny<Model.User_Terminal>())).ReturnsAsync(new Model.User_Terminal { User_Id = 1 });
            mockUserTerminal.Setup(um => um.By_User_ID((It.IsAny<int?>()))).ReturnsAsync(new List<Model.User_Terminal>() { new Model.User_Terminal { User_Id = 1, Terminal_Id = 1 } });
            mockPasswordExpiration.Setup(pe => pe.Generate()).ReturnsAsync(new Model.Password_Expiration() { Expiration = DateTime.Now.AddDays(1) });
            mockApplicationEmail.Setup(ae => ae.Generate((int)Application_EmailList.Sign_Up, It.IsAny<string>())).ReturnsAsync(
                new Model.Application_Email()
                {
                    Id = 0,
                    Message = "Generated Signup Message",
                    Name = "Signup Message",
                    Subject = "Signup",
                    Time_Stamp = DateTime.Now,
                    User_Id_Stamp = 0
                });

            List<Model.Contact> agency_admin = new List<Model.Contact>();
            agency_admin.Add(new Model.Contact()
            {
                Email = "test.com",
                First = "First",
                Last = "Last",
                Phone = "1234567890",
                User_Id = 1
            });

            mockContact.Setup(c => c.Agency_Admin(It.IsAny<int?>())).ReturnsAsync(
                agency_admin);

            mockContact.Setup(c => c.By_User_Id(It.IsAny<int?>())).ReturnsAsync(
                new Model.Contact()
                {
                    Email = "test.com",
                    First = "First",
                    Last = "Last",
                    Phone = "1234567890",
                    User_Id = 1
                });
            mockEmailSender.Setup(e => e.SendEmail(
                It.IsAny<IList<Model.EmailAddress>>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<IList<Model.EmailAddress?>>(),
                It.IsAny<int?>())).ThrowsAsync(new Exception("Email failed to send"));
            // Act
            var result = await userAccount.Sign_Up(userAccountModel);

            // Assert
            Assert.That(result.Valid, Is.False);
            //Assert.That(result.Message, Is.EqualTo("Account created"));

            mockLogger.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Exception occurred during email sending for user ID")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Once);
        }


        [Test]
        public async Task By_Id_WhenUserIdIsNull_ReturnsUserAccountWithWarning()
        {
            // Arrange
            var userAccountModel = new Model.User_Account();

            // Act
            var result = await userAccount.By_Id(userAccountModel);

            // Assert
            Assert.That(result, Is.Not.Null);
            //mockLogger.Verify(l => l.LogWarning(It.IsAny<string>()), Times.Once);
        }

        [Test]
        public async Task By_Id_WhenUserIdIsNotNull_ReturnsUserAccount()
        {;
            // Arrange
            var userAccountModel = new Model.User_Account { Id = 1, Forms = new Model.UserInstance.Forms() { Password="a1b2c3" } };
            mockUser.Setup(u => u.By_Id(1)).ReturnsAsync(new Model.User { Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration() {
                 Account = new Account()
                 { 
                  Forms = new Model.UserInstance.Forms() { 
                   Password = "XXXXXX"
                  }
                 }
                } });
            mockContact.Setup(c => c.By_User_Id(1)).ReturnsAsync(new Model.Contact { Email = "test@example.com" });
            mockUserPayload.Setup(up => up.GetUser(1)).ReturnsAsync(new Model.UserAccess_Payload { });

            // Act
            var result = await userAccount.By_Id(userAccountModel);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(1));
        }

        [Test]
        public async Task Update_Password_ReturnsUserAccount()
        {
            // Arrange
            var userAccountModel = new Model.User_Account { Id = 1, Forms = new Model.UserInstance.Forms() { UserName = "", Password = "a1b2c3" } };
            mockUser.Setup(u => u.By_Id(1)).ReturnsAsync(new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration()
                {
                    Account = new Account()
                    {
                        Forms = new Model.UserInstance.Forms()
                        {
                            Password = "XXXXXX",
                            UserName = ""
                        }
                    }
                }
            });
            mockContact.Setup(c => c.By_User_Id(1)).ReturnsAsync(new Model.Contact { Email = "test@example.com" });
            mockUserPayload.Setup(up => up.GetUser(1)).ReturnsAsync(new Model.UserAccess_Payload { });
            var userId = 1;
            var user = new Model.User { Id = userId };
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            var generatedToken = (token: "newToken", expiration: DateTime.UtcNow.AddHours(1));
            mockUserToken.Setup(ut => ut.GenerateToken(It.IsAny<int?>(), It.IsAny<int?>())).ReturnsAsync(generatedToken);
            mockPasswordExpiration.Setup(pe => pe.Generate()).ReturnsAsync(new Model.Password_Expiration() { Expiration = DateTime.Now.AddDays(1) });
            mockUser.Setup(u => u.Save(It.IsAny<Model.User>())).ReturnsAsync(user);
            mockContact.Setup(c => c.Save(It.IsAny<Model.Contact>())).ReturnsAsync(new Model.Contact());
            mockUserMerchant.Setup(um => um.Save(It.IsAny<Model.User_Merchant>())).ReturnsAsync(new Model.User_Merchant());
            mockUserTerminal.Setup(ut => ut.Save(It.IsAny<Model.User_Terminal>())).ReturnsAsync(new Model.User_Terminal());

            // Act
            var result = await userAccount.Update_Password("xxxx");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.True);
        }

        [Test]
        public async Task Update_Password_ReturnsFailed()
        {
            // Arrange
            var userAccountModel = new Model.User_Account { Id = 1, Microsoft = new Model.UserInstance.Microsoft() };
            mockUser.Setup(u => u.By_Id(1)).ReturnsAsync(new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration()
                {
                    Account = new Account()
                    {
                        Microsoft = new Model.UserInstance.Microsoft() { 
                        }
                    }
                }
            });
            mockContact.Setup(c => c.By_User_Id(1)).ReturnsAsync(new Model.Contact { Email = "test@example.com" });
            mockUserPayload.Setup(up => up.GetUser(1)).ReturnsAsync(new Model.UserAccess_Payload { });
            var userId = 1;
            var user = new Model.User { Id = userId };
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            var generatedToken = (token: "newToken", expiration: DateTime.UtcNow.AddHours(1));
            mockUserToken.Setup(ut => ut.GenerateToken(It.IsAny<int?>(), It.IsAny<int?>())).ReturnsAsync(generatedToken);
            mockPasswordExpiration.Setup(pe => pe.Generate()).ReturnsAsync(new Model.Password_Expiration() { Expiration = DateTime.Now.AddDays(1) });
            mockUser.Setup(u => u.Save(It.IsAny<Model.User>())).ReturnsAsync(user);
            mockContact.Setup(c => c.Save(It.IsAny<Model.Contact>())).ReturnsAsync(new Model.Contact());
            mockUserMerchant.Setup(um => um.Save(It.IsAny<Model.User_Merchant>())).ReturnsAsync(new Model.User_Merchant());
            mockUserTerminal.Setup(ut => ut.Save(It.IsAny<Model.User_Terminal>())).ReturnsAsync(new Model.User_Terminal());

            // Act
            var result = await userAccount.Update_Password("xxxx");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.False);
            Assert.That( result.Message,  Is.EqualTo("Failed to update user password."));            
        }

        [Test]
        public async Task By_Id_WhenUserNull_ReturnsNull()
        {
            // Arrange
            var userAccountModel = new Model.User_Account { Id = 1 };
            mockUser.Setup(u => u.By_Id(1)).ReturnsAsync(()=> null);
            mockContact.Setup(c => c.By_User_Id(1)).ReturnsAsync(new Model.Contact { Email = "test@example.com" });
            mockUserPayload.Setup(up => up.GetUser(1)).ReturnsAsync(new Model.UserAccess_Payload { });

            // Act
            var result = await userAccount.By_Id(userAccountModel);

            // Assert
            Assert.That(result.User_Status_Id, Is.Null);
            mockLogger.Verify(
            logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Warning),
            It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains($"User details not found for user ID")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);
        }

        [Test]
        public async Task By_Id_WhenUserIdIsNotNull_ThrowsException()
        {
            
            // Arrange
            var userAccountModel = new Model.User_Account { Id = 1 };
            mockUser.Setup(u => u.By_Id(1)).ReturnsAsync(new Model.User { Id = 1 });
            mockContact.Setup(c => c.By_User_Id(1)).ReturnsAsync(new Model.Contact { Email = "test@example.com" });
            mockUserPayload.Setup(up => up.GetUser(1)).ThrowsAsync(new Exception("Connection Issues"));

            try
            {
                // Act
                var result = await userAccount.By_Id(userAccountModel);
            }
            catch (Exception ex)
            {
                // Assert
                Assert.That(ex.Message, Is.EqualTo("Connection Issues"));
            }
        }

        [Test]
        public async Task Reset_Password_WhenUserRetrievedSuccessfully_SendsEmailAndReturnsValidResult()
        {
            // Arrange
            var userId = 1;
            var passwordReset = new Model.Password_Reset { Id = userId };
            var user = new Model.User { Id = userId, User_Status_Id = (int)Model.User_StatusList.Active };
            var contact = new Model.Contact { User_Id = userId, Email = "test@example.com" };
            var generatedToken = (token: "newToken", expiration: DateTime.UtcNow.AddHours(1));

            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            mockUserToken.Setup(ut => ut.GenerateToken(It.IsAny<int?>(), It.IsAny<int?>())).ReturnsAsync(generatedToken);
            mockUser.Setup(u => u.By_Id(userId)).ReturnsAsync(user);
            mockContact.Setup(c => c.By_User_Id(userId)).ReturnsAsync(contact);
            mockConfiguration.Setup(c => c.By_Id((int)Model.ConfigurationList.New_Account_Lifetime)).ReturnsAsync(new Model.Configuration { Value = "1" });

            // Act
            var result = await userAccount.Reset_Password(passwordReset);

            // Assert
            Assert.That(result.Valid, Is.True);
            //mockLogger.Verify(l => l.LogInformation("Starting password reset process."), Times.Once);
            //mockLogger.Verify(l => l.LogInformation($"User retrieved successfully for password reset. User ID: {userId}"), Times.Once);
            //mockLogger.Verify(l => l.LogInformation($"User details retrieved successfully for password reset. User ID: {userId}"), Times.Once);
            //mockLogger.Verify(l => l.LogInformation($"Contact details retrieved successfully for password reset. User ID: {userId}"), Times.Once);
            //mockLogger.Verify(l => l.LogInformation($"Email notification sent successfully for password reset. User ID: {userId}, Email: {contact.Email}"), Times.Once);
            //mockLogger.Verify(l => l.LogInformation("Password reset process completed."), Times.Once);
        }

        [Test]
        public async Task Reset_Password_WhenUserRetrievedSuccessfully_SendsEmailAndReturnsValidResult_1()
        {
            // Arrange
            var userId = 1;
            var passwordReset = new Model.Password_Reset { Id = userId };
            var user = new Model.User { Id = userId, User_Status_Id = (int)Model.User_StatusList.Request_Pending };
            var contact = new Model.Contact { User_Id = userId, Email = "test@example.com" };
            var generatedToken = (token: "newToken", expiration: DateTime.UtcNow.AddHours(1));

            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            mockUserToken.Setup(ut => ut.GenerateToken(It.IsAny<int?>(), It.IsAny<int?>())).ReturnsAsync(generatedToken);
            mockUser.Setup(u => u.By_Id(userId)).ReturnsAsync(user);
            mockContact.Setup(c => c.By_User_Id(userId)).ReturnsAsync(contact);
            mockConfiguration.Setup(c => c.By_Id((int)Model.ConfigurationList.New_Account_Lifetime)).ReturnsAsync(new Model.Configuration { Value = "1" });

            // Act
            var result = await userAccount.Reset_Password(passwordReset);

            // Assert
            Assert.That(result.Valid, Is.True);
            //mockLogger.Verify(l => l.LogInformation("Starting password reset process."), Times.Once);
            //mockLogger.Verify(l => l.LogInformation($"User retrieved successfully for password reset. User ID: {userId}"), Times.Once);
            //mockLogger.Verify(l => l.LogInformation($"User details retrieved successfully for password reset. User ID: {userId}"), Times.Once);
            //mockLogger.Verify(l => l.LogInformation($"Contact details retrieved successfully for password reset. User ID: {userId}"), Times.Once);
            //mockLogger.Verify(l => l.LogInformation($"Email notification sent successfully for password reset. User ID: {userId}, Email: {contact.Email}"), Times.Once);
            //mockLogger.Verify(l => l.LogInformation("Password reset process completed."), Times.Once);
        }

        [Test]
        public async Task Reset_Password_WhenUserNotFound_ReturnsInvalidResult()
        {
            // Arrange
            var passwordReset = new Model.Password_Reset { Id = 1 };

            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync((Model.User)null);

            // Act
            var result = await userAccount.Reset_Password(passwordReset);

            // Assert
            Assert.That(result.Valid, Is.False);
            //mockLogger.Verify(l => l.LogWarning("Unable to retrieve the current user for password reset."), Times.Once);
            //mockLogger.Verify(l => l.LogInformation("Password reset process completed."), Times.Once);
        }

        [Test]
        public async Task Reset_Password_WhenUserDetailsNotFound_ThrowsException()
        {
            // Arrange
            var userId = 1;
            var passwordReset = new Model.Password_Reset { Id = userId };
            var user = new Model.User { Id = userId };

            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            mockUser.Setup(u => u.By_Id(userId)).ReturnsAsync((Model.User)null);

            // Act & Assert
            var result = await userAccount.Reset_Password(passwordReset);
            Assert.That(result.Valid, Is.False);
            //var ex = Assert.ThrowsAsync<Exception>(async () => await userAccount.Reset_Password(passwordReset));
            //Assert.That(ex.Message, Is.EqualTo("Failed to retrieve user details for password reset."));
            //mockLogger.Verify(l => l.LogError("Failed to retrieve user details for password reset."), Times.Once);
        }

        [Test]
        public async Task Reset_Password_WhenContactDetailsNotFound_ThrowsException()
        {
            // Arrange
            var userId = 1;
            var passwordReset = new Model.Password_Reset { Id = userId };
            var user = new Model.User { Id = userId };

            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            mockUser.Setup(u => u.By_Id(userId)).ReturnsAsync(user);
            mockContact.Setup(c => c.By_User_Id(userId)).ReturnsAsync((Model.Contact)null);

            // Act & Assert
            var result = await userAccount.Reset_Password(passwordReset);
            Assert.That(result.Valid, Is.False);
            //var ex = Assert.ThrowsAsync<Exception>(async () => await userAccount.Reset_Password(passwordReset));
            //Assert.That(ex.Message, Is.EqualTo("Failed to retrieve contact details for password reset."));
            //mockLogger.Verify(l => l.LogError("Failed to retrieve contact details for password reset."), Times.Once);
        }

        [Test]
        public async Task Reset_Password_WhenExceptionThrown_LogsErrorAndReturnsInvalidResult()
        {
            // Arrange
            var exceptionMessage = "Test exception";
            var passwordReset = new Model.Password_Reset { Id = 1 };

            mockUserToken.Setup(ut => ut.GetUser()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await userAccount.Reset_Password(passwordReset);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo(exceptionMessage));
            //mockLogger.Verify(l => l.LogError(It.IsAny<Exception>(), "An error occurred during the password reset process."), Times.Once);
            //mockLogger.Verify(l => l.LogInformation("Password reset process completed."), Times.Once);
        }

        [Test]
        public async Task Save_WhenUserRetrievedSuccessfully_SavesUserAndReturnsValidResult()
        {
            // Arrange
            var userAccountModel = new Model.User_Account
            {
                Forms = new Model.UserInstance.Forms()
                {
                    UserName = null,
                    Password = ""
                },
                Google = null,
                Microsoft = null,
                Email = "test@example.com",
                RoleId = 1,
                User_Status_Id = 2,
                Id = 1,
                Merchant_Terminal_Access = new List<UserMerchant>() {
                 new UserMerchant(){
                  Id = 1,
                   Merchant_Level_Access = true,
                    Merchant_Name="Test",
                     MID = "12345678",
                      Short_Name="Test",
                 },
                 new UserMerchant(){
                  Id = 2,
                   Merchant_Level_Access = false,
                    Merchant_Name="Test",
                     MID = "12345678",
                      Short_Name="Test",
                       Terminals = new List<UserTerminal>(){
                         new UserTerminal(){
                          Id = 14,
                           Terminal_Level_Access = true,
                            Terminal_Name="Test",
                             TID="12345678"
                         }
                       }
                 },
                 new Model.UserMerchant(){
                  Id = 3,
                   Merchant_Level_Access = true,
                    Merchant_Name="Test",
                     MID = "12345678",
                      Short_Name="Test",
                       Terminals = new List<Model.UserTerminal>(){
                         new Model.UserTerminal(){
                          Id = 1,
                           Terminal_Level_Access = true,
                            Terminal_Name="Test",
                             TID="12345678"
                         }
                       }
                 },
                 new Model.UserMerchant(){
                  Id = 13,
                   Merchant_Level_Access = false,
                    Merchant_Name="Test",
                     MID = "12345678",
                      Short_Name="Test",
                       Terminals  = new List<Model.UserTerminal>(){
                         new Model.UserTerminal(){
                          Id = 1,
                           Terminal_Level_Access = false,
                            Terminal_Name="Test",
                             TID="12345678"
                         }
                       }
                 }
                }
            };
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Account()
                    {
                        Forms = new Model.UserInstance.Forms()
                        {

                        },
                        Google = null,
                        FailedAttempts = 0,
                        Microsoft = null
                    }
                }
            };

            mockUserMerchant.Setup(u => u.By_User_ID(user.Id)).ReturnsAsync(new List<Model.User_Merchant>() {
                new Model.User_Merchant()
                {
                    Merchant_Id = 1,
                     Time_Stamp= DateTime.Now,
                      User_Id = 1,
                       User_Id_Stamp = 1
                },
                new Model.User_Merchant()
                {
                    Merchant_Id = 4,
                     Time_Stamp= DateTime.Now,
                      User_Id = 1,
                       User_Id_Stamp = 1
                },
                new Model.User_Merchant()
                {
                    Merchant_Id = 13,
                     Time_Stamp= DateTime.Now,
                      User_Id = 1,
                       User_Id_Stamp = 1
                }
            });

            mockUserTerminal.Setup(u => u.By_User_ID(user.Id)).ReturnsAsync(new List<Model.User_Terminal>(){
                         new Model.User_Terminal(){
                             Terminal_Id = 1,
                             Time_Stamp = DateTime.Now,
                             User_Id = 1,
                             User_Id_Stamp = 1
                         },
                         new Model.User_Terminal(){
                             Terminal_Id = 10,
                             Time_Stamp = DateTime.Now,
                             User_Id = 1,
                             User_Id_Stamp = 1
                         }
                       });

            mockUser.Setup(u => u.By_Id(1)).ReturnsAsync(user);
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            mockUser.Setup(u => u.Save(It.IsAny<Model.User>())).ReturnsAsync(user);
            mockContact.Setup(c => c.Save(It.IsAny<Model.Contact>())).ReturnsAsync(new Model.Contact());
            mockUserMerchant.Setup(um => um.Save(It.IsAny<Model.User_Merchant>())).ReturnsAsync(new Model.User_Merchant());
            mockUserTerminal.Setup(ut => ut.Save(It.IsAny<Model.User_Terminal>())).ReturnsAsync(new Model.User_Terminal());
            mockApplicationEmail.Setup(ae => ae.Generate((int)Application_EmailList.Sign_Up, It.IsAny<string>())).ReturnsAsync(new Model.Application_Email()
            {
                Id = 0,
                Message = "Test Email Message",
                Name = "Test",
                Subject = "Test Email Subject",
                Time_Stamp = DateTime.Now,
                User_Id_Stamp = 0
            });

            // Act
            var result = await userAccount.Save(userAccountModel);

            // Assert
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Object, Is.EqualTo(userAccountModel));
            mockLogger.Verify(
            logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Information),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains($"User details saved successfully. User ID: {user.Id}")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);
            mockLogger.Verify(
            logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Information),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Starting user details saving process.")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);
            mockLogger.Verify(
            logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Information),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Starting user details saving process.")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);
            mockLogger.Verify(
            logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Information),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Added new merchant with ID")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);
            mockLogger.Verify(
            logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Information),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Deleted obsolete merchant with ID")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);
            mockLogger.Verify(
            logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Information),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Added new terminal with ID")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);
            mockLogger.Verify(
            logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Information),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Deleted obsolete terminal with ID")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);
        }

        [Test]
        public async Task Save_WhenUserRetrievedSuccessfully_SavesNewUserAndReturnsValidResult()
        {
            // Arrange
            var userAccountModel = new Model.User_Account
            {
                Forms = new Model.UserInstance.Forms()
                {
                    UserName = null,
                    Password = ""
                },
                Google = null,
                Microsoft = null,
                Email = "test@example.com",
                RoleId = 1,
                User_Status_Id = (int)Model.User_StatusList.Request_Pending,
                Merchant_Terminal_Access = new List<UserMerchant>() {
                 new UserMerchant(){
                  Id = 1,
                   Merchant_Level_Access = true,
                    Merchant_Name="Test",
                     MID = "12345678",
                      Short_Name="Test",
                 },
                 new UserMerchant(){
                  Id = 2,
                   Merchant_Level_Access = false,
                    Merchant_Name="Test",
                     MID = "12345678",
                      Short_Name="Test",
                       Terminals = new List<UserTerminal>(){
                         new UserTerminal(){
                          Id = 14,
                           Terminal_Level_Access = true,
                            Terminal_Name="Test",
                             TID="12345678"
                         }
                       }
                 },
                 new Model.UserMerchant(){
                  Id = 3,
                   Merchant_Level_Access = true,
                    Merchant_Name="Test",
                     MID = "12345678",
                      Short_Name="Test",
                       Terminals = new List<Model.UserTerminal>(){
                         new Model.UserTerminal(){
                          Id = 1,
                           Terminal_Level_Access = true,
                            Terminal_Name="Test",
                             TID="12345678"
                         }
                       }
                 },
                 new Model.UserMerchant(){
                  Id = 13,
                   Merchant_Level_Access = false,
                    Merchant_Name="Test",
                     MID = "12345678",
                      Short_Name="Test",
                       Terminals  = new List<Model.UserTerminal>(){
                         new Model.UserTerminal(){
                          Id = 1,
                           Terminal_Level_Access = false,
                            Terminal_Name="Test",
                             TID="12345678"
                         }
                       }
                 }
                }
            };
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Account()
                    {
                        Forms = new Model.UserInstance.Forms()
                        {

                        },
                        Google = null,
                        FailedAttempts = 0,
                        Microsoft = null
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Request_Pending
            };

            mockUserMerchant.Setup(u => u.By_User_ID(user.Id)).ReturnsAsync(new List<Model.User_Merchant>() {
                new Model.User_Merchant()
                {
                    Merchant_Id = 1,
                     Time_Stamp= DateTime.Now,
                      User_Id = 1,
                       User_Id_Stamp = 1
                },
                new Model.User_Merchant()
                {
                    Merchant_Id = 4,
                     Time_Stamp= DateTime.Now,
                      User_Id = 1,
                       User_Id_Stamp = 1
                },
                new Model.User_Merchant()
                {
                    Merchant_Id = 13,
                     Time_Stamp= DateTime.Now,
                      User_Id = 1,
                       User_Id_Stamp = 1
                }
            });

            mockUserTerminal.Setup(u => u.By_User_ID(user.Id)).ReturnsAsync(new List<Model.User_Terminal>(){
                         new Model.User_Terminal(){
                             Terminal_Id = 1,
                             Time_Stamp = DateTime.Now,
                             User_Id = 1,
                             User_Id_Stamp = 1
                         },
                         new Model.User_Terminal(){
                             Terminal_Id = 10,
                             Time_Stamp = DateTime.Now,
                             User_Id = 1,
                             User_Id_Stamp = 1
                         }
                       });

            //mockUserMerchant.Setup(u => u.By_User_ID(user.Id)).ReturnsAsync(userMerchants);
            //mockUserMerchant.Setup(u => u.By_User_ID(user.Id)).ReturnsAsync(() => { return userMerchants; });
            Model.Contact contact = new Model.Contact()
            {
                Address = "",
                City = "",
                Contact_Type_Id = 1,
                Email = "test@test.com",
                Fax = null,
                First = "Test",
                Id = 1,
                Last = "Tester",
                Phone = "1234567890",
                State = "",
                Time_Stamp = DateTime.Now,
                User_Id = 1,
                User_Id_Stamp = 1,
                Zip = "12345"
            };

            mockUser.Setup(u => u.By_Id(1)).ReturnsAsync(() => new Model.User());
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(() => new Model.User());
            mockUser.Setup(u => u.Save(It.IsAny<Model.User>())).ReturnsAsync(user);
            mockContact.Setup(c => c.Save(It.IsAny<Model.Contact>())).ReturnsAsync(contact);
            mockContact.Setup(c => c.By_User_Id(It.IsAny<int?>())).ReturnsAsync(contact);
            mockUserMerchant.Setup(um => um.Save(It.IsAny<Model.User_Merchant>())).ReturnsAsync(new Model.User_Merchant());
            mockUserTerminal.Setup(ut => ut.Save(It.IsAny<Model.User_Terminal>())).ReturnsAsync(new Model.User_Terminal());
            mockApplicationEmail.Setup(ae => ae.Generate((int)Application_EmailList.New_User_Account, It.IsAny<string>())).ReturnsAsync(new Model.Application_Email()
            {
                Id = 0,
                Message = "Test Email Message",
                Name = "Test",
                Subject = "Test Email Subject",
                Time_Stamp = DateTime.Now,
                User_Id_Stamp = 0
            });

            mockConfiguration.Setup(c => c.By_Id((int)Model.ConfigurationList.New_Account_Lifetime)).ReturnsAsync(new Model.Configuration { Value = "100" });
            var generatedToken = (token: "newToken", expiration: DateTime.UtcNow.AddHours(1));
            mockUserToken.Setup(ut => ut.GenerateToken(It.IsAny<int?>(), It.IsAny<int?>())).ReturnsAsync(generatedToken);
            mockEmailSender.Setup(e => e.SendEmail(
                It.IsAny<IList<Model.EmailAddress>>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<IList<Model.EmailAddress?>>(),
                It.IsAny<int?>())).ReturnsAsync(() => true);

            // Act
            var result = await userAccount.Save(userAccountModel);

            // Assert
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Object, Is.EqualTo(userAccountModel));
            mockLogger.Verify(
            logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Information),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains($"User details saved successfully. User ID: {user.Id}")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);
            mockLogger.Verify(
            logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Information),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Starting user details saving process.")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);
            mockLogger.Verify(
            logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Information),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Starting user details saving process.")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);
            mockLogger.Verify(
            logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Information),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Added new merchant with ID")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);
            mockLogger.Verify(
            logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Information),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Deleted obsolete merchant with ID")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);
            mockLogger.Verify(
            logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Information),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Added new terminal with ID")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);
            mockLogger.Verify(
            logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Information),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Deleted obsolete terminal with ID")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
            Times.AtLeastOnce);

            mockLogger.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Information),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Email sent successfully to user ID")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Once);
        }

        [Test]
        public async Task Save_WhenUserRetrievedSuccessfully_SavesNewUserEmailThrewException()
        {
            // Arrange
            var userAccountModel = new Model.User_Account
            {
                Forms = new Model.UserInstance.Forms()
                {
                    UserName = null,
                    Password = ""
                },
                Google = null,
                Microsoft = null,
                Email = "test@example.com",
                RoleId = 1,
                User_Status_Id = (int)Model.User_StatusList.Request_Pending,
                Merchant_Terminal_Access = new List<UserMerchant>() {
                 new UserMerchant(){
                  Id = 1,
                   Merchant_Level_Access = true,
                    Merchant_Name="Test",
                     MID = "12345678",
                      Short_Name="Test",
                 },
                 new UserMerchant(){
                  Id = 2,
                   Merchant_Level_Access = false,
                    Merchant_Name="Test",
                     MID = "12345678",
                      Short_Name="Test",
                       Terminals = new List<UserTerminal>(){
                         new UserTerminal(){
                          Id = 14,
                           Terminal_Level_Access = true,
                            Terminal_Name="Test",
                             TID="12345678"
                         }
                       }
                 },
                 new Model.UserMerchant(){
                  Id = 3,
                   Merchant_Level_Access = true,
                    Merchant_Name="Test",
                     MID = "12345678",
                      Short_Name="Test",
                       Terminals = new List<Model.UserTerminal>(){
                         new Model.UserTerminal(){
                          Id = 1,
                           Terminal_Level_Access = true,
                            Terminal_Name="Test",
                             TID="12345678"
                         }
                       }
                 },
                 new Model.UserMerchant(){
                  Id = 13,
                   Merchant_Level_Access = false,
                    Merchant_Name="Test",
                     MID = "12345678",
                      Short_Name="Test",
                       Terminals  = new List<Model.UserTerminal>(){
                         new Model.UserTerminal(){
                          Id = 1,
                           Terminal_Level_Access = false,
                            Terminal_Name="Test",
                             TID="12345678"
                         }
                       }
                 }
                }
            };
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Account()
                    {
                        Forms = new Model.UserInstance.Forms()
                        {

                        },
                        Google = null,
                        FailedAttempts = 0,
                        Microsoft = null
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Request_Pending
            };

            mockUserMerchant.Setup(u => u.By_User_ID(user.Id)).ReturnsAsync(new List<Model.User_Merchant>() {
                new Model.User_Merchant()
                {
                    Merchant_Id = 1,
                     Time_Stamp= DateTime.Now,
                      User_Id = 1,
                       User_Id_Stamp = 1
                },
                new Model.User_Merchant()
                {
                    Merchant_Id = 4,
                     Time_Stamp= DateTime.Now,
                      User_Id = 1,
                       User_Id_Stamp = 1
                },
                new Model.User_Merchant()
                {
                    Merchant_Id = 13,
                     Time_Stamp= DateTime.Now,
                      User_Id = 1,
                       User_Id_Stamp = 1
                }
            });

            mockUserTerminal.Setup(u => u.By_User_ID(user.Id)).ReturnsAsync(new List<Model.User_Terminal>(){
                         new Model.User_Terminal(){
                             Terminal_Id = 1,
                             Time_Stamp = DateTime.Now,
                             User_Id = 1,
                             User_Id_Stamp = 1
                         },
                         new Model.User_Terminal(){
                             Terminal_Id = 10,
                             Time_Stamp = DateTime.Now,
                             User_Id = 1,
                             User_Id_Stamp = 1
                         }
                       });

            //mockUserMerchant.Setup(u => u.By_User_ID(user.Id)).ReturnsAsync(userMerchants);
            //mockUserMerchant.Setup(u => u.By_User_ID(user.Id)).ReturnsAsync(() => { return userMerchants; });
            Model.Contact contact = new Model.Contact()
            {
                Address = "",
                City = "",
                Contact_Type_Id = 1,
                Email = "test@test.com",
                Fax = null,
                First = "Test",
                Id = 1,
                Last = "Tester",
                Phone = "1234567890",
                State = "",
                Time_Stamp = DateTime.Now,
                User_Id = 1,
                User_Id_Stamp = 1,
                Zip = "12345"
            };

            mockUser.Setup(u => u.By_Id(1)).ReturnsAsync(() => new Model.User());
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(() => new Model.User());
            mockUser.Setup(u => u.Save(It.IsAny<Model.User>())).ReturnsAsync(user);
            mockContact.Setup(c => c.Save(It.IsAny<Model.Contact>())).ReturnsAsync(contact);
            mockContact.Setup(c => c.By_User_Id(It.IsAny<int?>())).ReturnsAsync(contact);
            mockUserMerchant.Setup(um => um.Save(It.IsAny<Model.User_Merchant>())).ReturnsAsync(new Model.User_Merchant());
            mockUserTerminal.Setup(ut => ut.Save(It.IsAny<Model.User_Terminal>())).ReturnsAsync(new Model.User_Terminal());
            mockApplicationEmail.Setup(ae => ae.Generate((int)Application_EmailList.New_User_Account, It.IsAny<string>())).ReturnsAsync(new Model.Application_Email()
            {
                Id = 0,
                Message = "Test Email Message",
                Name = "Test",
                Subject = "Test Email Subject",
                Time_Stamp = DateTime.Now,
                User_Id_Stamp = 0
            });

            mockConfiguration.Setup(c => c.By_Id((int)Model.ConfigurationList.New_Account_Lifetime)).ReturnsAsync(new Model.Configuration { Value = "100" });
            var generatedToken = (token: "newToken", expiration: DateTime.UtcNow.AddHours(1));
            mockUserToken.Setup(ut => ut.GenerateToken(It.IsAny<int?>(), It.IsAny<int?>())).ReturnsAsync(generatedToken);
            mockEmailSender.Setup(e => e.SendEmail(
                It.IsAny<IList<Model.EmailAddress>>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<IList<Model.EmailAddress?>>(),
                It.IsAny<int?>())).ThrowsAsync(new Exception("Email failed to send"));

            // Act
            var result = await userAccount.Save(userAccountModel);

            // Assert
            Assert.That(result.Valid, Is.False);
            //Assert.That(result.Message, Is.EqualTo("Account created"));

            mockLogger.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Exception occurred during email sending for user ID")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Once);

        }

        [Test]
        public async Task Save_WhenUserRetrievedSuccessfully_SavesNewUserFailsDueToExisting()
        {
            // Arrange
            var userAccountModel = new Model.User_Account
            {
                Forms = new Model.UserInstance.Forms()
                {
                    UserName = "test",
                    Password = ""
                },
                Google = null,
                Microsoft = null,
                Email = "test@example.com",
                RoleId = 1,
                Id = null,
                User_Status_Id = (int)Model.User_StatusList.Request_Pending,
                Merchant_Terminal_Access = new List<UserMerchant>() {
                 new UserMerchant(){
                  Id = 1,
                   Merchant_Level_Access = true,
                    Merchant_Name="Test",
                     MID = "12345678",
                      Short_Name="Test",
                 },
                 new UserMerchant(){
                  Id = 2,
                   Merchant_Level_Access = false,
                    Merchant_Name="Test",
                     MID = "12345678",
                      Short_Name="Test",
                       Terminals = new List<UserTerminal>(){
                         new UserTerminal(){
                          Id = 14,
                           Terminal_Level_Access = true,
                            Terminal_Name="Test",
                             TID="12345678"
                         }
                       }
                 },
                 new Model.UserMerchant(){
                  Id = 3,
                   Merchant_Level_Access = true,
                    Merchant_Name="Test",
                     MID = "12345678",
                      Short_Name="Test",
                       Terminals = new List<Model.UserTerminal>(){
                         new Model.UserTerminal(){
                          Id = 1,
                           Terminal_Level_Access = true,
                            Terminal_Name="Test",
                             TID="12345678"
                         }
                       }
                 },
                 new Model.UserMerchant(){
                  Id = 13,
                   Merchant_Level_Access = false,
                    Merchant_Name="Test",
                     MID = "12345678",
                      Short_Name="Test",
                       Terminals  = new List<Model.UserTerminal>(){
                         new Model.UserTerminal(){
                          Id = 1,
                           Terminal_Level_Access = false,
                            Terminal_Name="Test",
                             TID="12345678"
                         }
                       }
                 }
                }
            };
            var user = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Account()
                    {
                        Forms = new Model.UserInstance.Forms()
                        {

                        },
                        Google = null,
                        FailedAttempts = 0,
                        Microsoft = null
                    }
                },
                User_Status_Id = (int)Model.User_StatusList.Request_Pending
            };

            mockUserMerchant.Setup(u => u.By_User_ID(user.Id)).ReturnsAsync(new List<Model.User_Merchant>() {
                new Model.User_Merchant()
                {
                    Merchant_Id = 1,
                     Time_Stamp= DateTime.Now,
                      User_Id = 1,
                       User_Id_Stamp = 1
                },
                new Model.User_Merchant()
                {
                    Merchant_Id = 4,
                     Time_Stamp= DateTime.Now,
                      User_Id = 1,
                       User_Id_Stamp = 1
                },
                new Model.User_Merchant()
                {
                    Merchant_Id = 13,
                     Time_Stamp= DateTime.Now,
                      User_Id = 1,
                       User_Id_Stamp = 1
                }
            });

            mockUserTerminal.Setup(u => u.By_User_ID(user.Id)).ReturnsAsync(new List<Model.User_Terminal>(){
                         new Model.User_Terminal(){
                             Terminal_Id = 1,
                             Time_Stamp = DateTime.Now,
                             User_Id = 1,
                             User_Id_Stamp = 1
                         },
                         new Model.User_Terminal(){
                             Terminal_Id = 10,
                             Time_Stamp = DateTime.Now,
                             User_Id = 1,
                             User_Id_Stamp = 1
                         }
                       });

            //mockUserMerchant.Setup(u => u.By_User_ID(user.Id)).ReturnsAsync(userMerchants);
            //mockUserMerchant.Setup(u => u.By_User_ID(user.Id)).ReturnsAsync(() => { return userMerchants; });
            Model.Contact contact = new Model.Contact()
            {
                Address = "",
                City = "",
                Contact_Type_Id = 1,
                Email = "test@test.com",
                Fax = null,
                First = "Test",
                Id = 1,
                Last = "Tester",
                Phone = "1234567890",
                State = "",
                Time_Stamp = DateTime.Now,
                User_Id = 1,
                User_Id_Stamp = 1,
                Zip = "12345"
            };

            mockUser.Setup(u => u.By_UserName(It.IsAny<string>())).ReturnsAsync(new Model.User { Id = 1 });
            mockUser.Setup(u => u.By_Id(1)).ReturnsAsync(() => new Model.User());
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(() => new Model.User());
            mockUser.Setup(u => u.Save(It.IsAny<Model.User>())).ReturnsAsync(user);
            mockContact.Setup(c => c.Save(It.IsAny<Model.Contact>())).ReturnsAsync(contact);
            mockContact.Setup(c => c.By_User_Id(It.IsAny<int?>())).ReturnsAsync(contact);
            mockUserMerchant.Setup(um => um.Save(It.IsAny<Model.User_Merchant>())).ReturnsAsync(new Model.User_Merchant());
            mockUserTerminal.Setup(ut => ut.Save(It.IsAny<Model.User_Terminal>())).ReturnsAsync(new Model.User_Terminal());
            mockApplicationEmail.Setup(ae => ae.Generate((int)Application_EmailList.New_User_Account, It.IsAny<string>())).ReturnsAsync(new Model.Application_Email()
            {
                Id = 0,
                Message = "Test Email Message",
                Name = "Test",
                Subject = "Test Email Subject",
                Time_Stamp = DateTime.Now,
                User_Id_Stamp = 0
            });

            mockConfiguration.Setup(c => c.By_Id((int)Model.ConfigurationList.New_Account_Lifetime)).ReturnsAsync(new Model.Configuration { Value = "100" });
            var generatedToken = (token: "newToken", expiration: DateTime.UtcNow.AddHours(1));
            mockUserToken.Setup(ut => ut.GenerateToken(It.IsAny<int?>(), It.IsAny<int?>())).ReturnsAsync(generatedToken);
            mockEmailSender.Setup(e => e.SendEmail(
                It.IsAny<IList<Model.EmailAddress>>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<IList<Model.EmailAddress?>>(),
                It.IsAny<int?>())).ThrowsAsync(new Exception("Email failed to send"));
            mockApplicationMessage.Setup(am => am.Sign_Up_Account_Exists()).ReturnsAsync(new Model.Application_Message { Message = "User already exists" });
            // Act
            var result = await userAccount.Save(userAccountModel);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo("User already exists"));
        }

        [Test]
        public async Task Save_WhenUserNotRetrieved_ReturnsInvalidResult()
        {
            // Arrange
            var userAccountModel = new Model.User_Account
            {
                Forms = new Model.UserInstance.Forms()
                {
                    UserName = "test@example.com",
                    Password = ""
                },
                Email = "test@example.com",
                RoleId = 1,
                User_Status_Id = 2,
                Id = 1
            };
            var user = new Model.User { Id = 1 };

            mockUser.Setup(u => u.By_Id(1)).ReturnsAsync(user);

            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync((Model.User)null);

            // Act
            var result = await userAccount.Save(userAccountModel);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo("Failed to save user details."));
            //mockLogger.Verify(l => l.LogWarning("Unable to retrieve the current user for saving user account."), Times.Once);
            //mockLogger.Verify(l => l.LogInformation("User account save process completed."), Times.Once);
        }

        [Test]
        public async Task Save_WhenExceptionThrown_LogsErrorAndReturnsInvalidResult()
        {
            // Arrange
            var exceptionMessage = "Test exception";
            var userAccountModel = new Model.User_Account { Email = "test@example.com" };

            mockUserToken.Setup(ut => ut.GetUser()).ThrowsAsync(new Exception(exceptionMessage));

            // Act
            var result = await userAccount.Save(userAccountModel);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Message, Is.EqualTo(exceptionMessage));
            //mockLogger.Verify(l => l.LogError(It.IsAny<Exception>(), "An error occurred during the user account save process."), Times.Once);
            //mockLogger.Verify(l => l.LogInformation("User account save process completed."), Times.Once);
        }

        //       [Test]
        //       public async Task Save_Merchant_WhenCalled_AddsAndDeletesMerchantsCorrectly()
        //       {
        //           // Arrange
        //           var userId = 1;
        //           var userAccountModel = new Model.User_Account
        //           {
        //               Forms = new Model.UserInstance.Forms()
        //               {
        //                   UserName = "test@example.com",
        //                   Password = ""
        //               },
        //               Email = "test@example.com",
        //               RoleId = 1,
        //               User_Status_Id = 2,
        //               Id = 1,
        //               Merchant_Terminal_Access = new List<Model.UserMerchant>
        //               {
        //                   new UserMerchant{
        //                    Id = 1,
        //                     Merchant_Level_Access = true,
        //                      Merchant_Name="Test Merchant",
        //                       MID="12345",
        //                        Short_Name="Test",
        //Terminals = new List<UserTerminal>(){
        //    new UserTerminal(){
        //     Id = 1,
        //      Terminal_Level_Access = true,
        //       Terminal_Name="Test Terminal"        ,
        //        TID="12345"
        //    }
        //}
        //                   }
        //               }
        //           };
        //           var user = new Model.User { Id = 1, Role_Id = 1, User_Status_Id = 2 };

        //           mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);

        //           mockUserMerchant.Setup(um => um.By_User_ID(userId)).ReturnsAsync(new List<Model.User_Merchant>
        //           {
        //               new Model.User_Merchant { Merchant_Id = 2, User_Id = userId },
        //               new Model.User_Merchant { Merchant_Id = 3, User_Id = userId }
        //           });

        //           // Act
        //           await userAccount.Save(userAccountModel);

        //           // Assert
        //           mockUserMerchant.Verify(um => um.Save(It.Is<Model.User_Merchant>(m => m.Merchant_Id == 1 && m.User_Id == userId)), Times.Once);
        //           mockUserMerchant.Verify(um => um.Delete(3, userId, user.Id), Times.Once);
        //           mockLogger.Verify(l => l.LogInformation(It.IsAny<string>(), It.IsAny<object[]>()), Times.AtLeastOnce);
        //       }

        //[Test]
        //public async Task Save_Merchant_WhenExceptionThrown_LogsErrorAndThrows()
        //{
        //    // Arrange
        //    var userId = 1;
        //    var userAccountModel = new Model.User_Account { Id = userId };
        //    var user = new Model.User { Id = 1 };
        //    var exceptionMessage = "Test exception";

        //    mockUserMerchant.Setup(um => um.By_User_ID(userId)).ThrowsAsync(new Exception(exceptionMessage));

        //    // Act & Assert
        //    var ex = Assert.ThrowsAsync<Exception>(async () => await userAccount.Save_Merchant(userAccountModel, user));
        //    Assert.That(ex.Message, Is.EqualTo(exceptionMessage));
        //    mockLogger.Verify(l => l.LogError(It.IsAny<Exception>(), It.IsAny<string>(), It.IsAny<object[]>()), Times.Once);
        //}

        //[Test]
        //public async Task Save_Terminal_WhenCalled_AddsAndDeletesTerminalsCorrectly()
        //{
        //    // Arrange
        //    var userId = 1;
        //    var userAccountModel = new Model.User_Account
        //    {
        //        Id = userId,
        //        Merchant_Terminal_Access = new List<Merchant_Terminal_Access>
        //        {
        //            new Merchant_Terminal_Access
        //            {
        //                Id = 1,
        //                Terminals = new List<Terminal_Access>
        //                {
        //                    new Terminal_Access { Id = 1, Terminal_Level_Access = true },
        //                    new Terminal_Access { Id = 2, Terminal_Level_Access = true }
        //                }
        //            }
        //        }
        //    };
        //    var user = new Model.User { Id = 1 };

        //    mockUserTerminal.Setup(ut => ut.By_User_ID(userId)).ReturnsAsync(new List<Model.User_Terminal>
        //    {
        //        new Model.User_Terminal { Terminal_Id = 2, User_Id = userId },
        //        new Model.User_Terminal { Terminal_Id = 3, User_Id = userId }
        //    });

        //    // Act
        //    await userAccount.Save_Terminal(userAccountModel, user);

        //    // Assert
        //    mockUserTerminal.Verify(ut => ut.Save(It.Is<Model.User_Terminal>(t => t.Terminal_Id == 1 && t.User_Id == userId)), Times.Once);
        //    mockUserTerminal.Verify(ut => ut.Delete(3, userId, user.Id), Times.Once);
        //    mockLogger.Verify(l => l.LogInformation(It.IsAny<string>(), It.IsAny<object[]>()), Times.AtLeastOnce);
        //}

        //[Test]
        //public async Task Save_Terminal_WhenExceptionThrown_LogsErrorAndThrows()
        //{
        //    // Arrange
        //    var userId = 1;
        //    var userAccountModel = new Model.User_Account { Id = userId };
        //    var user = new Model.User { Id = 1 };
        //    var exceptionMessage = "Test exception";

        //    mockUserTerminal.Setup(ut => ut.By_User_ID(userId)).ThrowsAsync(new Exception(exceptionMessage));

        //    // Act & Assert
        //    var ex = Assert.ThrowsAsync<Exception>(async () => await userAccount.Save_Terminal(userAccountModel, user));
        //    Assert.That(ex.Message, Is.EqualTo(exceptionMessage));
        //    mockLogger.Verify(l => l.LogError(It.IsAny<Exception>(), It.IsAny<string>(), It.IsAny<object[]>()), Times.Once);
        //}
    }
}