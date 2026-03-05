//using System.Threading.Tasks;
//using NUnit.Framework;
//using Moq;
//using BusinessObjectLayer.Security;
//using Microsoft.AspNetCore.Http;
//using Microsoft.Extensions.Options;
//using BusinessObjectLayer.Login;
//using BusinessObjectLayer;
//using static System.Net.Mime.MediaTypeNames;
//using Microsoft.VisualStudio.TestPlatform.CommunicationUtilities;
//using Model;

//using BusinessObjectLayer.Security;

//using System.Diagnostics.CodeAnalysis;

//namespace BusinessObjectLayerUnitTest
//{
//    [TestFixture]
//    [ExcludeFromCodeCoverage]
//    public class FormsTests
//    {
//        private Forms forms;
//        private Mock<IUser> mockUser;
//        private Mock<IApplication_Message> mockApplicationMessage;
//        private Mock<IUser_Login> mockUserLogin;
//        private Mock<IHttpContextAccessor> mockHttpContextAccessor;
//        private Mock<IUserToken> mockIUserToken;
//        private Mock<ILogging> mockLogging;
//        private Mock<IContact> mockIContact;

//        [SetUp]
//        public void SetUp()
//        {
//            mockUser = new Mock<IUser>();
//            mockApplicationMessage = new Mock<IApplication_Message>();
//            mockLogging = new Mock<ILogging>();
//            mockUserLogin = new Mock<IUser_Login>();
//            mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
//            mockIUserToken = new Mock<IUserToken>();
//            mockIContact = new Mock<IContact>();

//            forms = new Forms(
//                mockUser.Object,
//                mockApplicationMessage.Object,
//                mockLogging.Object,
//                mockHttpContextAccessor.Object,
//                mockIUserToken.Object,
//                mockIContact.Object,
//                null
//            );
//            mockLogging.Setup(l => l.Record_Failed_Attempt(It.IsAny<Model.User>(), It.IsAny<string?>())).Verifiable();
//            mockLogging.Setup(l => l.Record_LogIn_Attempt(It.IsAny<bool>(), It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<int?>())).Verifiable();
//            mockIContact.Setup(c => c.By_User_Id(It.IsAny<int?>())).ReturnsAsync(() =>
//            {
//                return new Model.Contact()
//                {
//                    Id = 1,
//                    First = "Test F",
//                    Last = "Test L",
//                    User_Id = 1,
//                };
//            });
//            SetupApplicationMessage();
//        }

//        public Model.Application_Message Login_Screen_Invalid_Password()
//        {
//            return new Model.Application_Message()
//            {
//                Message = "Invalid Password"
//            };
//        }

//        public Model.Application_Message Login_Screen_Account_Locked_Next_Attempt(string? userName)
//        {
//            return new Model.Application_Message()
//            {
//                Message = $"The user account {userName} will be locked after 1 more attempt."
//            };
//        }

//        public Model.Application_Message Login_Screen_Account_Not_Verified(string? userName)
//        {
//            return new Model.Application_Message()
//            {
//                Message = $"This email has not been verified. Please hit resend to get a new verification email."
//            };
//        }

//        public Model.Application_Message Login_Screen_User_Does_Not_Exists(string? userName)
//        {
//            return new Model.Application_Message()
//            {
//                Message = $"The user account {userName} does not exists."
//            };
//        }

//        public Model.Application_Message Login_Screen_User_Status_Disabled(string? userName)
//        {
//            return new Model.Application_Message()
//            {
//                Message = $"The account {userName} has been disabled."
//            };
//        }

//        public Model.Application_Message Login_Screen_User_Status_Generic(string? userName)
//        {
//            return new Model.Application_Message()
//            {
//                Message = $"You must contact the WVSTO in order to access your account."
//            };
//        }

//        public Model.Application_Message Login_Screen_User_Status_Locked_Out(string? userName)
//        {
//            return new Model.Application_Message()
//            {
//                Message = $"The user account {userName} has been locked due mutiple password failed attempts."
//            };
//        }

//        public Model.Application_Message Login_Screen_User_Status_Request_Pending(string? userName)
//        {
//            return new Model.Application_Message()
//            {
//                Message = $"This account is currently pending approval"
//            };
//        }

//        public Model.Application_Message Login_Screen_User_Status_Inactive(string? userName)
//        {
//            return new Model.Application_Message()
//            {
//                Message = $"The account {userName} has not had activity for 90 days. You must contact the WVSTO"
//            };
//        }

//        private void SetupApplicationMessage()
//        {
//            this.mockApplicationMessage.Setup((m) => m.Login_Screen_Invalid_Password()).ReturnsAsync(Login_Screen_Invalid_Password());

//            this.mockApplicationMessage.Setup((m) => m.Login_Screen_Account_Locked_Next_Attempt(It.IsAny<string?>())).ReturnsAsync((string? username) =>
//            Login_Screen_Account_Locked_Next_Attempt(username));

//            this.mockApplicationMessage.Setup((m) => m.Login_Screen_Account_Not_Verified(It.IsAny<string?>())).ReturnsAsync((string? username) =>
//            Login_Screen_Account_Not_Verified(username));

//            this.mockApplicationMessage.Setup((m) => m.Login_Screen_User_Does_Not_Exists(It.IsAny<string?>())).ReturnsAsync((string? username) =>
//            Login_Screen_User_Does_Not_Exists(username));

//            this.mockApplicationMessage.Setup((m) => m.Login_Screen_User_Status_Disabled(It.IsAny<string?>())).ReturnsAsync((string? username) =>
//            Login_Screen_User_Status_Disabled(username));

//            this.mockApplicationMessage.Setup((m) => m.Login_Screen_User_Status_Generic(It.IsAny<string?>())).ReturnsAsync((string? username) =>
//            Login_Screen_User_Status_Generic(username));

//            this.mockApplicationMessage.Setup((m) => m.Login_Screen_User_Status_Locked_Out(It.IsAny<string?>())).ReturnsAsync((string? username) =>
//            Login_Screen_User_Status_Locked_Out(username));

//            this.mockApplicationMessage.Setup((m) => m.Login_Screen_User_Status_Request_Pending(It.IsAny<string?>())).ReturnsAsync((string? username) =>
//            Login_Screen_User_Status_Request_Pending(username));

//            this.mockApplicationMessage.Setup((m) => m.Login_Screen_User_Status_Inactive(It.IsAny<string?>())).ReturnsAsync((string? username) =>
//            Login_Screen_User_Status_Inactive(username));

//            //Task<Model.Application_Message> Login_Screen_User_Status_Request_Pending(string? userName);

//            //Task<Model.Application_Message> Forgot_Password___Account_Disabled(string? userName);
//            //Task<Model.Application_Message> Forgot_Password___Not_Account_Found(string? userName);
//            //Task<Model.Application_Message> Forgot_Password___Account_Pending(string? userName);
//            //Task<Model.Application_Message> Forgot_Password___Account_Locked_Out(string? userName);
//            //Task<Model.Application_Message> Forgot_Password___Microsoft_Account(string? userName);
//            //Task<Model.Application_Message> Forgot_Password___Google_Account(string? userName);
//            //Task<Model.Application_Message> Forgot_Password___Email_Sent(string? userName);
//        }

//        [Test]
//        public async Task Validate_WhenUserNameAndPasswordAreInvalid_ShouldReturnMessage()
//        {
//            Model.Forms_Login login = new()
//            {
//                UserName = "invalid",
//                Password = "user"
//            };

//            // Arrange

//            // Act
//            var result = await forms.Validate(login);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsFalse(result.Valid);
//            Assert.That(result.Message, Is.EqualTo(Login_Screen_User_Does_Not_Exists(login.UserName).Message));
//        }

//        [Test]
//        public async Task Validate_WhenUserNameAndPasswordAreNull_ShouldReturnMessage()
//        {
//            // Arrange
//            Model.Forms_Login login = new()
//            {
//                UserName = "",
//                Password = ""
//            };

//            // Act
//            var result = await forms.Validate(login);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsFalse(result.Valid);
//            Assert.That(result.Message, Is.EqualTo(Login_Screen_User_Does_Not_Exists(login.UserName).Message));
//        }

//        // Sample test for the ValidateUser method
//        [Test]
//        public async Task Validate_WhenUserNameIsInvalid_ShouldReturnMessage()
//        {
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Response.Headers.Add(It.IsAny<string>(), It.IsAny<Microsoft.Extensions.Primitives.StringValues>())).Verifiable();
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

//            mockUser.Setup(m => m.Save(It.IsAny<Model.User>())).Verifiable();

//            Model.Forms_Login login = new()
//            {
//                UserName = "invalid",
//                Password = Guid.NewGuid().ToString()
//            };

//            // Arrange
//            var user = new Model.User();

//            mockUser.Setup(u => u.By_Email(login.UserName)).ReturnsAsync(user);
//            //mockIUserToken.Setup(j => j.GenerateToken(user)).ReturnsAsync("token");

//            // Act
//            var result = await forms.Validate(login);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsFalse(result.Valid);
//            Assert.That(result.Message, Is.EqualTo(Login_Screen_User_Does_Not_Exists(login.UserName).Message));
//        }

//        [Test]
//        public async Task ValidateUser_WhenValidCredentialsByDisabledStatus_ShouldReturnMessage()
//        {
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Response.Headers.Add(It.IsAny<string>(), It.IsAny<Microsoft.Extensions.Primitives.StringValues>())).Verifiable();
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

//            mockUser.Setup(m => m.Save(It.IsAny<Model.User>())).Verifiable();

//            Model.Forms_Login login = new()
//            {
//                UserName = "valid",
//                Password = Guid.NewGuid().ToString()
//            };

//            // Arrange
//            var user = new Model.User
//            {
//                Account_Configuration = "",
//                Id = 1,
//                Role_Id = 1,
//                Time_Stamp = DateTime.Now,
//                User_Id_Stamp = 0,
//                User_Status_Id = 5
//            };
//            user.ConfigurationSettings = new Model.UserInstance.Configuration();
//            user.ConfigurationSettings.Account = new Model.UserInstance.Account();
//            user.User_Status_Id = 5;
//            user.ConfigurationSettings.Account.Forms = new Model.UserInstance.Forms();
//            user.ConfigurationSettings.Account.Forms.PasswordExpired = false; ;
//            user.ConfigurationSettings.Account.Forms.PasswordExpiration = DateTime.Now.AddDays(1);
//            user.ConfigurationSettings.Account.Forms.UserName = login.UserName;
//            user.ConfigurationSettings.Account.Forms.EmailVerified = true;
//            user.ConfigurationSettings.Account.FailedAttempts = 0;
//            user.ConfigurationSettings.Account.Forms.Password = BCrypt.Net.BCrypt.HashPassword(login.Password);
//            user.Role_Id = 1;

//            user.Account_Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(user.ConfigurationSettings);

//            mockUser.Setup(u => u.By_Email(login.UserName)).ReturnsAsync(user);
//            //mockIUserToken.Setup(j => j.GenerateToken(user)).ReturnsAsync("token");

//            // Act
//            var result = await forms.Validate(login);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsFalse(result.Valid);
//            Assert.That(result.Message, Is.EqualTo(Login_Screen_User_Status_Disabled(login.UserName).Message));
//        }

//        [Test]
//        public async Task ValidateUser_WhenValidCredentialsByInActiveStatus_ShouldReturnMessage()
//        {
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Response.Headers.Add(It.IsAny<string>(), It.IsAny<Microsoft.Extensions.Primitives.StringValues>())).Verifiable();
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

//            mockUser.Setup(m => m.Save(It.IsAny<Model.User>())).Verifiable();

//            Model.Forms_Login login = new()
//            {
//                UserName = "valid",
//                Password = Guid.NewGuid().ToString()
//            };

//            // Arrange
//            var user = new Model.User
//            {
//                Account_Configuration = "",
//                Id = 1,
//                Role_Id = 1,
//                Time_Stamp = DateTime.Now,
//                User_Id_Stamp = 0,
//                User_Status_Id = 3
//            };
//            user.ConfigurationSettings = new Model.UserInstance.Configuration();
//            user.ConfigurationSettings.Account = new Model.UserInstance.Account();
//            user.User_Status_Id = 3;
//            user.ConfigurationSettings.Account.Forms = new Model.UserInstance.Forms();
//            user.ConfigurationSettings.Account.Forms.EmailVerified = true;
//            user.ConfigurationSettings.Account.Forms.PasswordExpired = false; ;
//            user.ConfigurationSettings.Account.Forms.PasswordExpiration = DateTime.Now.AddDays(1);
//            user.ConfigurationSettings.Account.Forms.UserName = login.UserName;
//            user.ConfigurationSettings.Account.FailedAttempts = 0;
//            user.ConfigurationSettings.Account.Forms.Password = BCrypt.Net.BCrypt.HashPassword(login.Password);
//            user.Role_Id = 1;

//            user.Account_Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(user.ConfigurationSettings);

//            mockUser.Setup(u => u.By_Email(login.UserName)).ReturnsAsync(user);
//            //mockIUserToken.Setup(j => j.GenerateToken(user)).ReturnsAsync("token");

//            // Act
//            var result = await forms.Validate(login);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsFalse(result.Valid);
//            Assert.That(result.Message, Is.EqualTo(Login_Screen_User_Status_Inactive(login.UserName).Message));
//        }

//        [Test]
//        public async Task ValidateUser_WhenValidCredentialsByLockedOutStatus_ShouldReturnMessage()
//        {
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Response.Headers.Add(It.IsAny<string>(), It.IsAny<Microsoft.Extensions.Primitives.StringValues>())).Verifiable();
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

//            mockUser.Setup(m => m.Save(It.IsAny<Model.User>())).Verifiable();

//            Model.Forms_Login login = new()
//            {
//                UserName = "valid",
//                Password = Guid.NewGuid().ToString()
//            };

//            // Arrange
//            var user = new Model.User
//            {
//                Account_Configuration = "",
//                Id = 1,
//                Role_Id = 1,
//                Time_Stamp = DateTime.Now,
//                User_Id_Stamp = 0,
//                User_Status_Id = 4
//            };
//            user.ConfigurationSettings = new Model.UserInstance.Configuration();
//            user.ConfigurationSettings.Account = new Model.UserInstance.Account();
//            user.User_Status_Id = 4;
//            user.ConfigurationSettings.Account.Forms = new Model.UserInstance.Forms();
//            user.ConfigurationSettings.Account.Forms.EmailVerified = true;
//            user.ConfigurationSettings.Account.Forms.PasswordExpired = false; ;
//            user.ConfigurationSettings.Account.Forms.PasswordExpiration = DateTime.Now.AddDays(1);
//            user.ConfigurationSettings.Account.Forms.UserName = login.UserName;
//            user.ConfigurationSettings.Account.FailedAttempts = 0;
//            user.ConfigurationSettings.Account.Forms.Password = BCrypt.Net.BCrypt.HashPassword(login.Password);
//            user.Role_Id = 1;

//            user.Account_Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(user.ConfigurationSettings);

//            mockUser.Setup(u => u.By_Email(login.UserName)).ReturnsAsync(user);
//            //mockIUserToken.Setup(j => j.GenerateToken(user)).ReturnsAsync("token");

//            // Act
//            var result = await forms.Validate(login);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsFalse(result.Valid);
//            Assert.That(result.Message, Is.EqualTo(Login_Screen_User_Status_Locked_Out(login.UserName).Message));
//        }

//        [Test]
//        public async Task ValidateUser_WhenValidCredentialsByGenericStatus_ShouldReturnMessage()
//        {
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Response.Headers.Add(It.IsAny<string>(), It.IsAny<Microsoft.Extensions.Primitives.StringValues>())).Verifiable();
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

//            mockUser.Setup(m => m.Save(It.IsAny<Model.User>())).Verifiable();

//            Model.Forms_Login login = new()
//            {
//                UserName = "valid",
//                Password = Guid.NewGuid().ToString()
//            };

//            // Arrange
//            var user = new Model.User
//            {
//                Account_Configuration = "",
//                Id = 1,
//                Role_Id = 1,
//                Time_Stamp = DateTime.Now,
//                User_Id_Stamp = 0,
//                User_Status_Id = 8
//            };
//            user.ConfigurationSettings = new Model.UserInstance.Configuration();
//            user.ConfigurationSettings.Account = new Model.UserInstance.Account();
//            user.User_Status_Id = 8;
//            user.ConfigurationSettings.Account.Forms = new Model.UserInstance.Forms();
//            user.ConfigurationSettings.Account.Forms.PasswordExpired = false; ;
//            user.ConfigurationSettings.Account.Forms.EmailVerified = true;
//            user.ConfigurationSettings.Account.Forms.PasswordExpiration = DateTime.Now.AddDays(1);
//            user.ConfigurationSettings.Account.Forms.UserName = login.UserName;
//            user.ConfigurationSettings.Account.FailedAttempts = 0;
//            user.ConfigurationSettings.Account.Forms.Password = BCrypt.Net.BCrypt.HashPassword(login.Password);
//            user.Role_Id = 1;

//            user.Account_Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(user.ConfigurationSettings);

//            mockUser.Setup(u => u.By_Email(login.UserName)).ReturnsAsync(user);
//            //mockIUserToken.Setup(j => j.GenerateToken(user)).ReturnsAsync("token");

//            // Act
//            var result = await forms.Validate(login);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsFalse(result.Valid);
//            Assert.That(result.Message, Is.EqualTo(Login_Screen_User_Status_Generic(login.UserName).Message));
//        }

//        [Test]
//        public async Task ValidateUser_GenericStatus_ShouldReturnValidMessage()
//        {
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Response.Headers.Add(It.IsAny<string>(), It.IsAny<Microsoft.Extensions.Primitives.StringValues>())).Verifiable();
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

//            mockUser.Setup(m => m.Save(It.IsAny<Model.User>())).Verifiable();

//            Model.Forms_Login login = new()
//            {
//                UserName = "valid",
//                Password = Guid.NewGuid().ToString()
//            };

//            // Arrange
//            var user = new Model.User
//            {
//                Account_Configuration = "",
//                Id = 1,
//                Role_Id = 1,
//                Time_Stamp = DateTime.Now,
//                User_Id_Stamp = 0,
//                User_Status_Id = 8
//            };
//            user.ConfigurationSettings = new Model.UserInstance.Configuration();
//            user.ConfigurationSettings.Account = null;

//            user.Account_Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(user.ConfigurationSettings);

//            mockUser.Setup(u => u.By_Email(login.UserName)).ReturnsAsync(user);
//            //mockIUserToken.Setup(j => j.GenerateToken(user)).ReturnsAsync("token");

//            // Act
//            var result = await forms.Validate(login);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsFalse(result.Valid);
//            Assert.That(result.Message, Is.EqualTo(Login_Screen_User_Status_Generic(login.UserName).Message));
//        }

//        [Test]
//        public async Task ValidateUser_WhenValidCredentialsByPendingStatus_ShouldReturnMessage()
//        {
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Response.Headers.Add(It.IsAny<string>(), It.IsAny<Microsoft.Extensions.Primitives.StringValues>())).Verifiable();
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

//            mockUser.Setup(m => m.Save(It.IsAny<Model.User>())).Verifiable();

//            Model.Forms_Login login = new()
//            {
//                UserName = "valid",
//                Password = Guid.NewGuid().ToString()
//            };

//            // Arrange
//            var user = new Model.User
//            {
//                Account_Configuration = "",
//                Id = 1,
//                Role_Id = 1,
//                Time_Stamp = DateTime.Now,
//                User_Id_Stamp = 0,
//                User_Status_Id = 1
//            };
//            user.ConfigurationSettings = new Model.UserInstance.Configuration();
//            user.ConfigurationSettings.Account = new Model.UserInstance.Account();
//            user.User_Status_Id = 1;
//            user.ConfigurationSettings.Account.Forms = new Model.UserInstance.Forms();
//            user.ConfigurationSettings.Account.Forms.EmailVerified = true;
//            user.ConfigurationSettings.Account.Forms.PasswordExpired = false; ;
//            user.ConfigurationSettings.Account.Forms.PasswordExpiration = DateTime.Now.AddDays(1);
//            user.ConfigurationSettings.Account.Forms.UserName = login.UserName;
//            user.ConfigurationSettings.Account.FailedAttempts = 0;
//            user.ConfigurationSettings.Account.Forms.Password = BCrypt.Net.BCrypt.HashPassword(login.Password);
//            user.Role_Id = 1;

//            user.Account_Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(user.ConfigurationSettings);

//            mockUser.Setup(u => u.By_Email(login.UserName)).ReturnsAsync(user);
//            //mockIUserToken.Setup(j => j.GenerateToken(user)).ReturnsAsync("token");

//            // Act
//            var result = await forms.Validate(login);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsFalse(result.Valid);
//            Assert.That(result.Message, Is.EqualTo(Login_Screen_User_Status_Request_Pending(login.UserName).Message));
//        }

//        // Sample test for the ValidateUser method
//        [Test]
//        public async Task ValidateUser_WhenValidCredentials_ShouldReturnValidUserToken()
//        {
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Response.Headers.Add(It.IsAny<string>(), It.IsAny<Microsoft.Extensions.Primitives.StringValues>())).Verifiable();
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

//            mockUser.Setup(m => m.Save(It.IsAny<Model.User>())).Verifiable();

//            Model.Application_Message application_Message = new Model.Application_Message();
//            application_Message.Message = "Valid user";

//            Model.Forms_Login login = new()
//            {
//                UserName = "valid",
//                Password = Guid.NewGuid().ToString()
//            };

//            this.mockApplicationMessage.Setup((m) => m.Generate(It.IsAny<int?>(), It.IsAny<string>())).ReturnsAsync(() => { return application_Message; });
//            // Arrange
//            var user = new Model.User
//            {
//                Account_Configuration = "",
//                Id = 1,
//                Role_Id = 1,
//                Time_Stamp = DateTime.Now,
//                User_Id_Stamp = 0,
//                User_Status_Id = 2
//            };
//            user.ConfigurationSettings = new Model.UserInstance.Configuration();
//            user.ConfigurationSettings.Account = new Model.UserInstance.Account();
//            user.User_Status_Id = 2;
//            user.ConfigurationSettings.Account.Forms = new Model.UserInstance.Forms();
//            user.ConfigurationSettings.Account.Forms.EmailVerified = true;
//            user.ConfigurationSettings.Account.Forms.PasswordExpired = false; ;
//            user.ConfigurationSettings.Account.Forms.PasswordExpiration = DateTime.Now.AddDays(1);
//            user.ConfigurationSettings.Account.Forms.UserName = login.UserName;
//            user.ConfigurationSettings.Account.FailedAttempts = 0;
//            user.ConfigurationSettings.Account.Forms.Password = BCrypt.Net.BCrypt.HashPassword(login.Password);
//            user.Role_Id = 1;

//            user.Account_Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(user.ConfigurationSettings);

//            mockUser.Setup(u => u.By_Email(login.UserName)).ReturnsAsync(user);
//            //mockIUserToken.Setup(j => j.GenerateToken(user)).ReturnsAsync("token");

//            // Act
//            var result = await forms.Validate(login);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsTrue(result.Valid);
//        }

//        [Test]
//        public async Task ValidateUser_WhenValidCredentials_FailedAttempt_ShouldReturnMessage()
//        {
//            //configuration.Value.Forms.LockoutAttempts
//            Model.AuthenticationConfiguration.Authentication options = new Model.AuthenticationConfiguration.Authentication();
//            options.Forms_Configuration.LockoutAttempts = 3;

//            mockHttpContextAccessor.Setup(m => m.HttpContext.Response.Headers.Add(It.IsAny<string>(), It.IsAny<Microsoft.Extensions.Primitives.StringValues>())).Verifiable();
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

//            mockUser.Setup(m => m.Save(It.IsAny<Model.User>())).Verifiable();

//            Model.Forms_Login login = new()
//            {
//                UserName = "valid",
//                Password = Guid.NewGuid().ToString()
//            };

//            // Arrange
//            var user = new Model.User
//            {
//                Account_Configuration = "",
//                Id = 1,
//                Role_Id = 1,
//                Time_Stamp = DateTime.Now,
//                User_Id_Stamp = 0,
//                User_Status_Id = 2
//            };
//            user.ConfigurationSettings = new Model.UserInstance.Configuration();
//            user.ConfigurationSettings.Account = new Model.UserInstance.Account();
//            user.User_Status_Id = 2;
//            user.ConfigurationSettings.Account.Forms = new Model.UserInstance.Forms();
//            user.ConfigurationSettings.Account.Forms.EmailVerified = true;
//            user.ConfigurationSettings.Account.Forms.PasswordExpired = false; ;
//            user.ConfigurationSettings.Account.Forms.PasswordExpiration = DateTime.Now.AddDays(1);
//            user.ConfigurationSettings.Account.Forms.UserName = login.UserName;
//            user.ConfigurationSettings.Account.FailedAttempts = 0;
//            user.ConfigurationSettings.Account.Forms.Password = BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString());
//            user.Role_Id = 1;

//            user.Account_Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(user.ConfigurationSettings);

//            mockUser.Setup(u => u.By_Email(login.UserName)).ReturnsAsync(user);
//            //mockIUserToken.Setup(j => j.GenerateToken(user)).ReturnsAsync("token");
//            mockLogging.Setup((l) => l.Record_Failed_Attempt(It.IsAny<Model.User>(), It.IsAny<string?>())).ReturnsAsync(Login_Screen_Invalid_Password());

//            // Act
//            var result = await forms.Validate(login);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsFalse(result.Valid);
//            Assert.That(result.Message, Is.EqualTo(Login_Screen_Invalid_Password().Message));
//        }

//        [Test]
//        public async Task ValidateUser_WhenValidCredentials_FailedAttemptAlmostLockout_ShouldReturnInValidUserToken()
//        {
//            Model.AuthenticationConfiguration.Authentication options = new Model.AuthenticationConfiguration.Authentication();
//            options.Forms_Configuration.LockoutAttempts = 3;

//            mockHttpContextAccessor.Setup(m => m.HttpContext.Response.Headers.Add(It.IsAny<string>(), It.IsAny<Microsoft.Extensions.Primitives.StringValues>())).Verifiable();
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

//            mockUser.Setup(m => m.Save(It.IsAny<Model.User>())).Verifiable();

//            Model.Forms_Login login = new()
//            {
//                UserName = "valid",
//                Password = Guid.NewGuid().ToString()
//            };

//            // Arrange
//            var user = new Model.User
//            {
//                Account_Configuration = "",
//                Id = 1,
//                Role_Id = 1,
//                Time_Stamp = DateTime.Now,
//                User_Id_Stamp = 0,
//                User_Status_Id = 2
//            };
//            user.ConfigurationSettings = new Model.UserInstance.Configuration();
//            user.ConfigurationSettings.Account = new Model.UserInstance.Account();
//            user.User_Status_Id = 2;
//            user.ConfigurationSettings.Account.Forms = new Model.UserInstance.Forms();
//            user.ConfigurationSettings.Account.Forms.EmailVerified = true;
//            user.ConfigurationSettings.Account.Forms.PasswordExpired = false; ;
//            user.ConfigurationSettings.Account.Forms.PasswordExpiration = DateTime.Now.AddDays(1);
//            user.ConfigurationSettings.Account.Forms.UserName = login.UserName;
//            user.ConfigurationSettings.Account.FailedAttempts = 1;
//            user.ConfigurationSettings.Account.Forms.Password = BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString());
//            user.Role_Id = 1;

//            user.Account_Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(user.ConfigurationSettings);

//            mockUser.Setup(u => u.By_Email(login.UserName)).ReturnsAsync(user);
//            //mockIUserToken.Setup(j => j.GenerateToken(user)).ReturnsAsync("token");
//            mockLogging.Setup((l) => l.Record_Failed_Attempt(It.IsAny<Model.User>(), It.IsAny<string?>())).ReturnsAsync(Login_Screen_Account_Locked_Next_Attempt(login.UserName));

//            // Act
//            var result = await forms.Validate(login);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsFalse(result.Valid);
//            Assert.That(result.Message, Is.EqualTo(Login_Screen_Account_Locked_Next_Attempt(login.UserName).Message));
//        }

//        [Test]
//        public async Task ValidateUser_WhenValidCredentials_FailedAttemptLockout_ShouldReturnInValidUserToken()
//        {
//            //configuration.Value.Forms.LockoutAttempts
//            Model.AuthenticationConfiguration.Authentication options = new Model.AuthenticationConfiguration.Authentication();
//            options.Forms_Configuration.LockoutAttempts = 3;

//            mockHttpContextAccessor.Setup(m => m.HttpContext.Response.Headers.Add(It.IsAny<string>(), It.IsAny<Microsoft.Extensions.Primitives.StringValues>())).Verifiable();
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

//            mockUser.Setup(m => m.Save(It.IsAny<Model.User>())).Verifiable();

//            Model.Forms_Login login = new()
//            {
//                UserName = "valid",
//                Password = Guid.NewGuid().ToString()
//            };

//            // Arrange
//            var user = new Model.User
//            {
//                Account_Configuration = "",
//                Id = 1,
//                Role_Id = 1,
//                Time_Stamp = DateTime.Now,
//                User_Id_Stamp = 0,
//                User_Status_Id = 2
//            };
//            user.ConfigurationSettings = new Model.UserInstance.Configuration();
//            user.ConfigurationSettings.Account = new Model.UserInstance.Account();
//            user.User_Status_Id = 2;
//            user.ConfigurationSettings.Account.Forms = new Model.UserInstance.Forms();
//            user.ConfigurationSettings.Account.Forms.EmailVerified = true;
//            user.ConfigurationSettings.Account.Forms.PasswordExpired = false; ;
//            user.ConfigurationSettings.Account.Forms.PasswordExpiration = DateTime.Now.AddDays(1);
//            user.ConfigurationSettings.Account.Forms.UserName = login.UserName;
//            user.ConfigurationSettings.Account.FailedAttempts = 3;
//            user.ConfigurationSettings.Account.Forms.Password = BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString());
//            user.Role_Id = 1;

//            user.Account_Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(user.ConfigurationSettings);

//            mockUser.Setup(u => u.By_Email(login.UserName)).ReturnsAsync(user);
//            //mockIUserToken.Setup(j => j.GenerateToken(user)).ReturnsAsync("token");
//            mockLogging.Setup((l) => l.Record_Failed_Attempt(It.IsAny<Model.User>(), It.IsAny<string?>())).ReturnsAsync(Login_Screen_User_Status_Locked_Out(login.UserName));

//            // Act
//            var result = await forms.Validate(login);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsFalse(result.Valid);
//            Assert.That(result.Message, Is.EqualTo(Login_Screen_User_Status_Locked_Out(login.UserName).Message));
//        }

//        [Test]
//        public async Task ValidateUser_WhenValidCredentials_FailedAttemptNull_ShouldReturnInValidUserToken()
//        {
//            //configuration.Value.Forms.LockoutAttempts
//            Model.AuthenticationConfiguration.Authentication options = new Model.AuthenticationConfiguration.Authentication();
//            options.Forms_Configuration.LockoutAttempts = 3;

//            mockHttpContextAccessor.Setup(m => m.HttpContext.Response.Headers.Add(It.IsAny<string>(), It.IsAny<Microsoft.Extensions.Primitives.StringValues>())).Verifiable();
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

//            mockUser.Setup(m => m.Save(It.IsAny<Model.User>())).Verifiable();

//            Model.Forms_Login login = new()
//            {
//                UserName = "valid",
//                Password = Guid.NewGuid().ToString()
//            };

//            // Arrange
//            var user = new Model.User
//            {
//                Account_Configuration = "",
//                Id = 1,
//                Role_Id = 1,
//                Time_Stamp = DateTime.Now,
//                User_Id_Stamp = 0,
//                User_Status_Id = 2
//            };
//            user.ConfigurationSettings = new Model.UserInstance.Configuration();
//            user.ConfigurationSettings.Account = new Model.UserInstance.Account();
//            user.User_Status_Id = 2;
//            user.ConfigurationSettings.Account.Forms = new Model.UserInstance.Forms();
//            user.ConfigurationSettings.Account.Forms.EmailVerified = true;
//            user.ConfigurationSettings.Account.Forms.PasswordExpired = false; ;
//            user.ConfigurationSettings.Account.Forms.PasswordExpiration = DateTime.Now.AddDays(1);
//            user.ConfigurationSettings.Account.Forms.UserName = login.UserName;
//            user.ConfigurationSettings.Account.FailedAttempts = null;
//            user.ConfigurationSettings.Account.Forms.Password = BCrypt.Net.BCrypt.HashPassword(Guid.NewGuid().ToString());
//            user.Role_Id = 1;

//            user.Account_Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(user.ConfigurationSettings);

//            mockUser.Setup(u => u.By_Email(login.UserName)).ReturnsAsync(user);
//            //mockIUserToken.Setup(j => j.GenerateToken(user)).ReturnsAsync("token");
//            mockLogging.Setup((l) => l.Record_Failed_Attempt(It.IsAny<Model.User>(), It.IsAny<string?>())).ReturnsAsync(Login_Screen_Invalid_Password());
//            // Act
//            var result = await forms.Validate(login);

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsFalse(result.Valid);
//            Assert.That(result.Message, Is.EqualTo(Login_Screen_Invalid_Password().Message));
//        }
//    }
//}