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
//using System.Diagnostics.CodeAnalysis;
//using BusinessObjectLayer.Security.JWT;

//namespace BusinessObjectLayerUnitTest
//{
//    [ExcludeFromCodeCoverage]
//    [TestFixture]
//    public class AzureTests
//    {
//        private IAzure Azure;
//        private Mock<IUser> mockUser;
//        private Mock<IApplication_Message> mockApplicationMessage;
//        private Mock<IUser_Login> mockUserLogin;
//        private Mock<IHttpContextAccessor> mockHttpContextAccessor;
//        private Mock<IUserToken> mockIUserToken;
//        private Mock<ILogging> mockLogging;
//        private Mock<ITokenParser> mockITokenParser;

//        private HeaderDictionary authorized_dictionary = new HeaderDictionary { { "Authorization", "Bearer 123456" } };

//        [SetUp]
//        public void SetUp()
//        {
//            mockUser = new Mock<IUser>();
//            mockApplicationMessage = new Mock<IApplication_Message>();
//            mockLogging = new Mock<ILogging>();
//            mockUserLogin = new Mock<IUser_Login>();
//            mockHttpContextAccessor = new Mock<IHttpContextAccessor>();
//            mockIUserToken = new Mock<IUserToken>();
//            mockITokenParser = new Mock<ITokenParser>();

//            //Azure = new BusinessObjectLayer.Login.Azure(
//            //    mockUser.Object,
//            //    mockApplicationMessage.Object,
//            //    mockHttpContextAccessor.Object,
//            //    mockIUserToken.Object,
//            //    mockLogging.Object,
//            //    mockITokenParser.Object
//            //);
//            //mockLogging.Setup(l => l.Record_Failed_Attempt(It.IsAny<Model.User>(), It.IsAny<string?>())).Verifiable();
//            //mockLogging.Setup(l => l.Record_LogIn_Attempt(It.IsAny<bool>(), It.IsAny<string?>(), It.IsAny<string?>())).Verifiable();
//            //SetupApplicationMessage();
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
//        }

//        [Test]
//        public async Task Validate_WhenUserNameAndPasswordAreInvalid_ShouldReturnMessage()
//        {
//            mockHttpContextAccessor.SetupGet(req => req.HttpContext.Request.Headers).Returns(authorized_dictionary);
//            Model.Azure_Login login = new()
//            {
//                Email = "invalid",
//                OID = "123456789",
//                TID = "123456789"
//            };
//            mockITokenParser.Setup(m => m.ParseAzure(It.IsAny<string>())).ReturnsAsync(login);

//            // Arrange

//            //// Act
//            var result = await Azure.Validate();

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsFalse(result.Valid);
//            Assert.That(result.Message, Is.EqualTo(Login_Screen_User_Does_Not_Exists(login.Email).Message));
//        }

//        [Test]
//        public async Task Validate_WhenUserNameAndPasswordAreNull_ShouldReturnMessage()
//        {
//            mockHttpContextAccessor.SetupGet(req => req.HttpContext.Request.Headers).Returns(authorized_dictionary);
//            // Arrange
//            Model.Azure_Login login = new()
//            {
//                Email = "",
//                OID = "123456789",
//                TID = "123456789",
//            };
//            mockITokenParser.Setup(m => m.ParseAzure(It.IsAny<string>())).ReturnsAsync(login);

//            // Act
//            var result = await Azure.Validate();

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsFalse(result.Valid);
//            Assert.That(result.Message, Is.EqualTo(Login_Screen_User_Does_Not_Exists(login.Email).Message));
//        }

//        // Sample test for the ValidateUser method
//        [Test]
//        public async Task Validate_WhenUserNameIsInvalid_ShouldReturnMessage()
//        {
//            mockHttpContextAccessor.SetupGet(req => req.HttpContext.Request.Headers).Returns(authorized_dictionary);
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

//            mockUser.Setup(m => m.Save(It.IsAny<Model.User>())).Verifiable();

//            Model.Azure_Login login = new()
//            {
//                Email = "invalid",
//                OID = "123456789",
//                TID = "123456789",
//            };
//            mockITokenParser.Setup(m => m.ParseAzure(It.IsAny<string>())).ReturnsAsync(login);

//            // Arrange
//            var user = new Model.User();

//            mockUser.Setup(u => u.By_OID_TID_Email(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>())).ReturnsAsync(user);
//            mockIUserToken.Setup(j => j.GenerateToken(user)).ReturnsAsync(("token", DateTime.Now.AddMinutes(60)));

//            // Act
//            var result = await Azure.Validate();

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsFalse(result.Valid);
//            Assert.That(result.Message, Is.EqualTo(Login_Screen_User_Does_Not_Exists(login.Email).Message));
//        }

//        [Test]
//        public async Task ValidateUser_WhenValidCredentialsByDisabledStatus_ShouldReturnMessage()
//        {
//            mockHttpContextAccessor.SetupGet(req => req.HttpContext.Request.Headers).Returns(authorized_dictionary);
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

//            mockUser.Setup(m => m.Save(It.IsAny<Model.User>())).Verifiable();

//            Model.Azure_Login login = new()
//            {
//                Email = "valid",
//                OID = "123456789",
//                TID = "123456789",
//            };
//            mockITokenParser.Setup(m => m.ParseAzure(It.IsAny<string>())).ReturnsAsync(login);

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
//            user.ConfigurationSettings.Account.Microsoft = new Model.UserInstance.Microsoft();
//            user.ConfigurationSettings.Account.Microsoft.TID = "1234567890";
//            user.ConfigurationSettings.Account.Microsoft.Email = "login.Email";
//            user.ConfigurationSettings.Account.Microsoft.OID = "1234567890";
//            user.ConfigurationSettings.Account.Microsoft.EmailVerified = true;
//            user.ConfigurationSettings.Account.FailedAttempts = 0;

//            user.Account_Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(user.ConfigurationSettings);

//            mockUser.Setup(u => u.By_OID_TID_Email(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>())).ReturnsAsync(user);
//            mockIUserToken.Setup(j => j.GenerateToken(user)).ReturnsAsync(("token", DateTime.Now.AddMinutes(60)));

//            // Act
//            var result = await Azure.Validate();

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsFalse(result.Valid);
//            Assert.That(result.Message, Is.EqualTo(Login_Screen_User_Status_Disabled(login.Email).Message));
//        }

//        [Test]
//        public async Task ValidateUser_WhenValidCredentialsByInActiveStatus_ShouldReturnMessage()
//        {
//            mockHttpContextAccessor.SetupGet(req => req.HttpContext.Request.Headers).Returns(authorized_dictionary);
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

//            mockUser.Setup(m => m.Save(It.IsAny<Model.User>())).Verifiable();

//            Model.Azure_Login login = new()
//            {
//                Email = "valid",
//                OID = "123456789",
//                TID = "123456789",
//            };

//            mockITokenParser.Setup(m => m.ParseAzure(It.IsAny<string>())).ReturnsAsync(login);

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
//            user.ConfigurationSettings.Account.Microsoft = new Model.UserInstance.Microsoft();
//            user.ConfigurationSettings.Account.Microsoft.TID = "1234567890";
//            user.ConfigurationSettings.Account.Microsoft.Email = "login.Email";
//            user.ConfigurationSettings.Account.Microsoft.OID = "1234567890";
//            user.ConfigurationSettings.Account.Microsoft.EmailVerified = true;
//            user.ConfigurationSettings.Account.FailedAttempts = 0;
//            user.Role_Id = 1;

//            user.Account_Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(user.ConfigurationSettings);

//            mockUser.Setup(u => u.By_OID_TID_Email(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>())).ReturnsAsync(user);
//            mockIUserToken.Setup(j => j.GenerateToken(user)).ReturnsAsync(("token", DateTime.Now.AddMinutes(60)));

//            // Act
//            var result = await Azure.Validate();

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsFalse(result.Valid);
//            Assert.That(result.Message, Is.EqualTo(Login_Screen_User_Status_Inactive(login.Email).Message));
//        }

//        [Test]
//        public async Task ValidateUser_WhenValidCredentialsByLockedOutStatus_ShouldReturnMessage()
//        {
//            mockHttpContextAccessor.SetupGet(req => req.HttpContext.Request.Headers).Returns(authorized_dictionary);
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

//            mockUser.Setup(m => m.Save(It.IsAny<Model.User>())).Verifiable();

//            Model.Azure_Login login = new()
//            {
//                Email = "valid",
//                OID = "123456789",
//                TID = "123456789",
//            };
//            mockITokenParser.Setup(m => m.ParseAzure(It.IsAny<string>())).ReturnsAsync(login);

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
//            user.ConfigurationSettings.Account.Microsoft = new Model.UserInstance.Microsoft();
//            user.ConfigurationSettings.Account.Microsoft.TID = "1234567890";
//            user.ConfigurationSettings.Account.Microsoft.Email = "login.Email";
//            user.ConfigurationSettings.Account.Microsoft.OID = "1234567890";
//            user.ConfigurationSettings.Account.Microsoft.EmailVerified = true;
//            user.ConfigurationSettings.Account.FailedAttempts = 0;
//            user.Role_Id = 1;

//            user.Account_Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(user.ConfigurationSettings);

//            mockUser.Setup(u => u.By_OID_TID_Email(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>())).ReturnsAsync(user);
//            mockIUserToken.Setup(j => j.GenerateToken(user)).ReturnsAsync(("token", DateTime.Now.AddMinutes(60)));

//            // Act
//            var result = await Azure.Validate();

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsFalse(result.Valid);
//            Assert.That(result.Message, Is.EqualTo(Login_Screen_User_Status_Locked_Out(login.Email).Message));
//        }

//        [Test]
//        public async Task ValidateUser_WhenValidCredentialsByGenericStatus_ShouldReturnMessage()
//        {
//            mockHttpContextAccessor.SetupGet(req => req.HttpContext.Request.Headers).Returns(authorized_dictionary);
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

//            mockUser.Setup(m => m.Save(It.IsAny<Model.User>())).Verifiable();

//            Model.Azure_Login login = new()
//            {
//                Email = "valid",
//                OID = "123456789",
//                TID = "123456789",
//            };
//            mockITokenParser.Setup(m => m.ParseAzure(It.IsAny<string>())).ReturnsAsync(login);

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
//            user.ConfigurationSettings.Account.Microsoft = new Model.UserInstance.Microsoft();
//            user.ConfigurationSettings.Account.Microsoft.TID = "1234567890";
//            user.ConfigurationSettings.Account.Microsoft.Email = "login.Email";
//            user.ConfigurationSettings.Account.Microsoft.OID = "1234567890";
//            user.ConfigurationSettings.Account.Microsoft.EmailVerified = true;
//            user.ConfigurationSettings.Account.FailedAttempts = 0;
//            user.Role_Id = 1;

//            user.Account_Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(user.ConfigurationSettings);

//            mockUser.Setup(u => u.By_OID_TID_Email(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>())).ReturnsAsync(user);
//            mockIUserToken.Setup(j => j.GenerateToken(user)).ReturnsAsync(("token", DateTime.Now.AddMinutes(60)));

//            // Act
//            var result = await Azure.Validate();

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsFalse(result.Valid);
//            Assert.That(result.Message, Is.EqualTo(Login_Screen_User_Status_Generic(login.Email).Message));
//        }

//        [Test]
//        public async Task ValidateUser_GenericStatus_ShouldReturnValidMessage()
//        {
//            mockHttpContextAccessor.SetupGet(req => req.HttpContext.Request.Headers).Returns(authorized_dictionary);
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

//            mockUser.Setup(m => m.Save(It.IsAny<Model.User>())).Verifiable();

//            Model.Azure_Login login = new()
//            {
//                Email = "valid",
//                OID = "123456789",
//                TID = "123456789",
//            };
//            mockITokenParser.Setup(m => m.ParseAzure(It.IsAny<string>())).ReturnsAsync(login);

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

//            mockUser.Setup(u => u.By_OID_TID_Email(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>())).ReturnsAsync(user);
//            mockIUserToken.Setup(j => j.GenerateToken(user)).ReturnsAsync(("token", DateTime.Now.AddMinutes(60)));

//            // Act
//            var result = await Azure.Validate();

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsFalse(result.Valid);
//            Assert.That(result.Message, Is.EqualTo(Login_Screen_User_Status_Generic(login.Email).Message));
//        }

//        [Test]
//        public async Task ValidateUser_WhenValidCredentialsByPendingStatus_ShouldReturnMessage()
//        {
//            mockHttpContextAccessor.SetupGet(req => req.HttpContext.Request.Headers).Returns(authorized_dictionary);
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

//            mockUser.Setup(m => m.Save(It.IsAny<Model.User>())).Verifiable();

//            Model.Azure_Login login = new()
//            {
//                Email = "valid",
//                OID = "123456789",
//                TID = "123456789",
//            };

//            mockITokenParser.Setup(m => m.ParseAzure(It.IsAny<string>())).ReturnsAsync(login);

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
//            user.ConfigurationSettings.Account.Microsoft = new Model.UserInstance.Microsoft();
//            user.ConfigurationSettings.Account.Microsoft.TID = "1234567890";
//            user.ConfigurationSettings.Account.Microsoft.Email = "login.Email";
//            user.ConfigurationSettings.Account.Microsoft.OID = "1234567890";
//            user.ConfigurationSettings.Account.Microsoft.EmailVerified = true;
//            user.ConfigurationSettings.Account.FailedAttempts = 0;
//            user.Role_Id = 1;

//            user.Account_Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(user.ConfigurationSettings);

//            mockUser.Setup(u => u.By_OID_TID_Email(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>())).ReturnsAsync(user);
//            mockIUserToken.Setup(j => j.GenerateToken(user)).ReturnsAsync(("token", DateTime.Now.AddMinutes(60)));

//            // Act
//            var result = await Azure.Validate();

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsFalse(result.Valid);
//            Assert.That(result.Message, Is.EqualTo(Login_Screen_User_Status_Request_Pending(login.Email).Message));
//        }

//        // Sample test for the ValidateUser method
//        [Test]
//        public async Task ValidateUser_WhenValidCredentials_ShouldReturnValidUserToken()
//        {
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Response.Headers.Add(It.IsAny<string>(), It.IsAny<Microsoft.Extensions.Primitives.StringValues>())).Verifiable();
//            mockHttpContextAccessor.SetupGet(req => req.HttpContext.Request.Headers).Returns(authorized_dictionary);
//            mockHttpContextAccessor.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

//            mockUser.Setup(m => m.Save(It.IsAny<Model.User>())).Verifiable();

//            Model.Application_Message application_Message = new Model.Application_Message();
//            application_Message.Message = "Valid user";

//            Model.Azure_Login login = new()
//            {
//                Email = "valid",
//                OID = "123456789",
//                TID = "123456789",
//            };
//            mockITokenParser.Setup(m => m.ParseAzure(It.IsAny<string>())).ReturnsAsync(login);

//            this.mockApplicationMessage.Setup((m) => m.Generate(It.IsAny<int?>(), It.IsAny<string>())).ReturnsAsync(() => { return application_Message; });
//            // Arrange
//            var user = new Model.User
//            {
//                Id = 1,
//                Role_Id = 1,
//                Time_Stamp = DateTime.Now,
//                User_Id_Stamp = 0,
//                User_Status_Id = 2
//            };
//            user.ConfigurationSettings = new Model.UserInstance.Configuration();
//            user.ConfigurationSettings.Account = new Model.UserInstance.Account();
//            user.User_Status_Id = 2;
//            user.ConfigurationSettings.Account.Microsoft = new Model.UserInstance.Microsoft();
//            user.ConfigurationSettings.Account.Microsoft.TID = login.TID;
//            user.ConfigurationSettings.Account.Microsoft.Email = login.Email;
//            user.ConfigurationSettings.Account.Microsoft.OID = login.OID;
//            user.ConfigurationSettings.Account.FailedAttempts = 0;
//            user.ConfigurationSettings.Account.Microsoft.EmailVerified = true;
//            user.Role_Id = 1;

//            user.Account_Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(user.ConfigurationSettings);

//            mockUser.Setup(u => u.By_OID_TID_Email(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>())).ReturnsAsync(user);
//            mockIUserToken.Setup(j => j.GenerateToken(user)).ReturnsAsync(("token", DateTime.Now.AddMinutes(60)));

//            // Act
//            var result = await Azure.Validate();

//            // Assert
//            Assert.IsNotNull(result);
//            Assert.IsTrue(result.Valid);
//        }

//        //[Test]
//        //public async Task ValidateUser_WhenValidCredentials_FailedAttempt_ShouldReturnMessage()
//        //{
//        //    //configuration.Value.Azure.LockoutAttempts
//        //    Model.AuthenticationConfiguration.Authentication options = new Model.AuthenticationConfiguration.Authentication();
//        //    options.Forms_Configuration.LockoutAttempts = 3;

//        //    mockHttpContextAccessor.SetupGet(req => req.HttpContext.Request.Headers).Returns(authorized_dictionary);
//        //    mockHttpContextAccessor.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

//        //    mockUser.Setup(m => m.Save(It.IsAny<Model.User>())).Verifiable();

//        //    Model.Azure_Login login = new()
//        //    {
//        //        Email = "valid",
//        //        OID = "123456789",
//        //        TID = "123456789"
//        //    };
//        //    mockITokenParser.Setup(m => m.ParseAzure(It.IsAny<string>())).ReturnsAsync(login);

//        //    // Arrange
//        //    var user = new Model.User
//        //    {
//        //        Authentication_Type_Id = 1,
//        //        Configuration = "",
//        //        Id = 1,
//        //        Recordstate = Model.RecordState.Current,
//        //        Role_Id = 1,
//        //        Time_Stamp = DateTime.Now,
//        //        User_Id_Stamp = 0,
//        //        User_Status_Id = 2
//        //    };
//        //    user.ConfigurationSettings = new Model.UserInstance.Configuration();
//        //    user.ConfigurationSettings.Account = new Model.UserInstance.Account();
//        //    user.ConfigurationSettings.Account.EmailVerified = true;
//        //    user.ConfigurationSettings.Account.Authentication_Type_Id = 1;
//        //    user.User_Status_Id = 2;
//        //    user.ConfigurationSettings.Account.Microsoft = new Model.UserInstance.Microsoft();
//        //    user.ConfigurationSettings.Account.Microsoft.TID = "1234567890";
//        //    user.ConfigurationSettings.Account.Microsoft.Email = "login.Email";
//        //    user.ConfigurationSettings.Account.Microsoft.OID = "1234567890";
//        //    user.ConfigurationSettings.Account.FailedAttempts = 0;
//        //    user.Role_Id = 1;

//        //    user.Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(user.ConfigurationSettings);

//        //    mockUser.Setup(u => u.By_OID_TID_Email(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>())).ReturnsAsync(user);
//        //    mockIUserToken.Setup(j => j.GenerateToken(user)).ReturnsAsync(("token", DateTime.Now.AddMinutes(60)));

//        //    // Act
//        //    var result = await Azure.Validate();

//        //    // Assert
//        //    Assert.IsNotNull(result);
//        //    Assert.IsFalse(result.Valid);
//        //    Assert.That(result.Message, Is.EqualTo(Login_Screen_User_Status_Generic(login.Email).Message));
//        //    //Assert.IsTrue(user.ConfigurationSettings.Account.FailedAttempts > 0);
//        //}

//        //[Test]
//        //public async Task ValidateUser_WhenValidCredentials_FailedAttemptAlmostLockout_ShouldReturnInValidUserToken()
//        //{
//        //                mockHttpContextAccessor.SetupGet(req => req.HttpContext.Request.Headers).Returns(authorized_dictionary);
//        //    mockHttpContextAccessor.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

//        //    mockUser.Setup(m => m.Save(It.IsAny<Model.User>())).Verifiable();

//        //    Model.Azure_Login login = new()
//        //    {
//        //        Email = "valid",
//        //        OID = "123456789",
//        //        TID = "123456789"
//        //    };

//        //    mockITokenParser.Setup(m => m.ParseAzure(It.IsAny<string>())).ReturnsAsync(login);

//        //    // Arrange
//        //    var user = new Model.User
//        //    {
//        //        Authentication_Type_Id = 1,
//        //        Configuration = "",
//        //        Id = 1,
//        //        Recordstate = Model.RecordState.Current,
//        //        Role_Id = 1,
//        //        Time_Stamp = DateTime.Now,
//        //        User_Id_Stamp = 0,
//        //        User_Status_Id = 2
//        //    };
//        //    user.ConfigurationSettings = new Model.UserInstance.Configuration();
//        //    user.ConfigurationSettings.Account = new Model.UserInstance.Account();
//        //    user.ConfigurationSettings.Account.EmailVerified = true;
//        //    user.ConfigurationSettings.Account.Authentication_Type_Id = 1;
//        //    user.User_Status_Id = 2;
//        //    user.ConfigurationSettings.Account.Microsoft = new Model.UserInstance.Microsoft();
//        //    user.ConfigurationSettings.Account.Microsoft.TID = "1234567890";
//        //    user.ConfigurationSettings.Account.Microsoft.Email = "login.Email";
//        //    user.ConfigurationSettings.Account.Microsoft.OID = "1234567890";
//        //    user.ConfigurationSettings.Account.FailedAttempts = 1;
//        //    user.Role_Id = 1;

//        //    user.Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(user.ConfigurationSettings);

//        //    mockUser.Setup(u => u.By_OID_TID_Email(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>())).ReturnsAsync(user);
//        //    mockIUserToken.Setup(j => j.GenerateToken(user)).ReturnsAsync(("token", DateTime.Now.AddMinutes(60)));

//        //    // Act
//        //    var result = await Azure.Validate();

//        //    // Assert
//        //    Assert.IsNotNull(result);
//        //    Assert.IsFalse(result.Valid);
//        //    Assert.That(result.Message, Is.EqualTo(Login_Screen_Account_Locked_Next_Attempt(login.Email).Message));
//        //    //Assert.IsTrue(user.ConfigurationSettings.Account.FailedAttempts == options.Azure_Configuration.LockoutAttempts - 1);
//        //}

//        //[Test]
//        //public async Task ValidateUser_WhenValidCredentials_FailedAttemptLockout_ShouldReturnInValidUserToken()
//        //{
//        //    //configuration.Value.Azure.LockoutAttempts

//        //                mockHttpContextAccessor.SetupGet(req => req.HttpContext.Request.Headers).Returns(authorized_dictionary);
//        //    mockHttpContextAccessor.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

//        //    mockUser.Setup(m => m.Save(It.IsAny<Model.User>())).Verifiable();

//        //    Model.Azure_Login login = new()
//        //    {
//        //        Email = "valid",
//        //        OID = "123456789",
//        //        TID = "123456789"
//        //    };

//        //    mockITokenParser.Setup(m => m.ParseAzure(It.IsAny<string>())).ReturnsAsync(login);

//        //    // Arrange
//        //    var user = new Model.User
//        //    {
//        //        Authentication_Type_Id = 1,
//        //        Configuration = "",
//        //        Id = 1,
//        //        Recordstate = Model.RecordState.Current,
//        //        Role_Id = 1,
//        //        Time_Stamp = DateTime.Now,
//        //        User_Id_Stamp = 0,
//        //        User_Status_Id = 2
//        //    };
//        //    user.ConfigurationSettings = new Model.UserInstance.Configuration();
//        //    user.ConfigurationSettings.Account = new Model.UserInstance.Account();
//        //    user.ConfigurationSettings.Account.EmailVerified = true;
//        //    user.ConfigurationSettings.Account.Authentication_Type_Id = 1;
//        //    user.User_Status_Id = 2;
//        //    user.ConfigurationSettings.Account.Microsoft = new Model.UserInstance.Microsoft();
//        //    user.ConfigurationSettings.Account.Microsoft.TID = "1234567890";
//        //    user.ConfigurationSettings.Account.Microsoft.Email = "login.Email";
//        //    user.ConfigurationSettings.Account.Microsoft.OID = "1234567890";
//        //    user.ConfigurationSettings.Account.FailedAttempts = 3;
//        //    user.Role_Id = 1;

//        //    user.Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(user.ConfigurationSettings);

//        //    mockUser.Setup(u => u.By_OID_TID_Email(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>())).ReturnsAsync(user);
//        //    mockIUserToken.Setup(j => j.GenerateToken(user)).ReturnsAsync(("token", DateTime.Now.AddMinutes(60)));

//        //    // Act
//        //    var result = await Azure.Validate();

//        //    // Assert
//        //    Assert.IsNotNull(result);
//        //    Assert.IsFalse(result.Valid);
//        //    Assert.That(result.Message, Is.EqualTo(Login_Screen_User_Status_Locked_Out(login.Email).Message));
//        //    Assert.IsTrue(user.ConfigurationSettings.Account.FailedAttempts > 0);
//        //    Assert.That(user.User_Status_Id, Is.EqualTo(4));
//        //}

//        //[Test]
//        //public async Task ValidateUser_WhenValidCredentials_FailedAttemptNull_ShouldReturnInValidUserToken()
//        //{
//        //    mockHttpContextAccessor.SetupGet(req => req.HttpContext.Request.Headers).Returns(authorized_dictionary);
//        //    mockHttpContextAccessor.Setup(m => m.HttpContext.Connection.RemoteIpAddress).Verifiable();

//        //    mockUser.Setup(m => m.Save(It.IsAny<Model.User>())).Verifiable();

//        //    Model.Azure_Login login = new()
//        //    {
//        //        Email = "valid",
//        //        OID = "123456789",
//        //        TID = "123456789"
//        //    };

//        //    // Arrange
//        //    var user = new Model.User
//        //    {
//        //        Authentication_Type_Id = 1,
//        //        Configuration = "",
//        //        Id = 1,
//        //        Recordstate = Model.RecordState.Current,
//        //        Role_Id = 1,
//        //        Time_Stamp = DateTime.Now,
//        //        User_Id_Stamp = 0,
//        //        User_Status_Id = 2
//        //    };
//        //    user.ConfigurationSettings = new Model.UserInstance.Configuration();
//        //    user.ConfigurationSettings.Account = new Model.UserInstance.Account();
//        //    user.ConfigurationSettings.Account.EmailVerified = true;
//        //    user.ConfigurationSettings.Account.Authentication_Type_Id = 1;
//        //    user.User_Status_Id = 2;
//        //    user.ConfigurationSettings.Account.Microsoft = new Model.UserInstance.Microsoft();
//        //    user.ConfigurationSettings.Account.Microsoft.TID = "1234567890";
//        //    user.ConfigurationSettings.Account.Microsoft.Email = "login.Email";
//        //    user.ConfigurationSettings.Account.Microsoft.OID = "1234567890";
//        //    user.ConfigurationSettings.Account.FailedAttempts = null;
//        //    user.Role_Id = 1;

//        //    user.Configuration = Newtonsoft.Json.JsonConvert.SerializeObject(user.ConfigurationSettings);

//        //    mockUser.Setup(u => u.By_OID_TID_Email(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>())).ReturnsAsync(user);
//        //    mockIUserToken.Setup(j => j.GenerateToken(user)).ReturnsAsync(("token", DateTime.Now.AddMinutes(60)));

//        //    // Act
//        //    var result = await Azure.Validate();

//        //    // Assert
//        //    Assert.IsNotNull(result);
//        //    Assert.IsFalse(result.Valid);
//        //    Assert.That(result.Message, Is.EqualTo(Login_Screen_Invalid_Password().Message));
//        //    Assert.IsTrue(user.ConfigurationSettings.Account.FailedAttempts > 0);
//        //}
//    }
//}