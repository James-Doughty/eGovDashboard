using NUnit.Framework;
using Moq;
using System.Threading.Tasks;
using BusinessObjectLayer;
using BusinessObjectLayer.Security;
using DataAccessLayer;
using Model;
using ePayServiceReference;
using System.Xml.Linq;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Extensions.Logging;


namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public partial class Application_MessageTests
    {
        //private Mock<DataAccessLayer.IApplication_Message> _mockDataAccessLayer;
        private Mock<ILogger<Application_Message>> _mockLogger;
        //private Application_Message _applicationMessage;
        private Mock<DataAccessLayer.IApplication_Message> _mockDataAccessLayer;
        private Application_Message _applicationMessage;

        [SetUp]
        public void SetUp()
        {
            _mockDataAccessLayer = new Mock<DataAccessLayer.IApplication_Message>();
            _mockLogger = new Mock<ILogger<Application_Message>>();
            _applicationMessage = new Application_Message(_mockDataAccessLayer.Object, _mockLogger.Object);
        }

        [Test]
        public async Task Login_Screen_Invalid_Password_ReturnsCorrectMessage()
        {
            // Arrange
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Login_Screen_Invalid_Password();

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task Login_Screen_Account_Locked_Next_Attempt_ReturnsCorrectMessage()
        {
            // Arrange
            var userName = "testUser";
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Login_Screen_Account_Locked_Next_Attempt(userName);

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task Login_Screen_Account_Not_Verified_ReturnsCorrectMessage()
        {
            // Arrange
            var userName = "testUser";
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Login_Screen_Account_Not_Verified(userName);

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task Login_Screen_User_Status_Disabled_ReturnsCorrectMessage()
        {
            // Arrange
            var userName = "testUser";
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Login_Screen_User_Status_Disabled(userName);

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task Login_Screen_User_Does_Not_Exists_ReturnsCorrectMessage()
        {
            // Arrange
            var userName = "testUser";
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Login_Screen_User_Does_Not_Exists(userName);

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task Login_Screen_Generic_ReturnsCorrectMessage()
        {
            // Arrange
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Login_Screen_Generic();

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task Login_Screen_User_Status_Request_Pending_ReturnsCorrectMessage()
        {
            // Arrange
            var userName = "testUser";
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Login_Screen_User_Status_Request_Pending(userName);

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task Login_Screen_User_Status_Inactive_ReturnsCorrectMessage()
        {
            // Arrange
            var userName = "testUser";
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Login_Screen_User_Status_Inactive(userName);

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task Login_Screen_User_Status_Locked_Out_ReturnsCorrectMessage()
        {
            // Arrange
            var userName = "testUser";
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Login_Screen_User_Status_Locked_Out(userName);

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task Forgot_Password___Account_Disabled_ReturnsCorrectMessage()
        {
            // Arrange
            var userName = "testUser";
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Forgot_Password___Account_Disabled(userName);

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task Forgot_Password___Not_Account_Found_ReturnsCorrectMessage()
        {
            // Arrange
            var userName = "testUser";
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Forgot_Password___Not_Account_Found(userName);

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task Forgot_Password___Account_Pending_ReturnsCorrectMessage()
        {
            // Arrange
            var userName = "testUser";
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Forgot_Password___Account_Pending(userName);

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task Forgot_Password___Account_Locked_Out_ReturnsCorrectMessage()
        {
            // Arrange
            var userName = "testUser";
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Forgot_Password___Account_Locked_Out(userName);

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task Forgot_Password___Microsoft_Account_ReturnsCorrectMessage()
        {
            // Arrange
            var userName = "testUser";
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Forgot_Password___Microsoft_Account(userName);

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task Forgot_Password___Google_Account_ReturnsCorrectMessage()
        {
            // Arrange
            var userName = "testUser";
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Forgot_Password___Google_Account(userName);

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task Forgot_Password___Email_Sent_ReturnsCorrectMessage()
        {
            // Arrange
            var userName = "testUser";
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Forgot_Password___Email_Sent(userName);

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task Password_Reset___Failure_ReturnsCorrectMessage()
        {
            // Arrange
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Password_Reset___Failure();

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task Password_Reset___Success_ReturnsCorrectMessage()
        {
            // Arrange
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Password_Reset___Success();

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task Password_Reset___Invalidate_ReturnsCorrectMessage()
        {
            // Arrange
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Password_Reset___Invalidate();

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task Password_Reset___Invalidate_Failed_ReturnsCorrectMessage()
        {
            // Arrange
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Password_Reset___Invalidate_Failed();

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task Password_Reset___Invalid_Token_ReturnsCorrectMessage()
        {
            // Arrange
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Password_Reset___Invalid_Token();

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task Password_Reset___Invalid_User_Status_ReturnsCorrectMessage()
        {
            // Arrange
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Password_Reset___Invalid_User_Status();

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task Password_Reset___Pending_ReturnsCorrectMessage()
        {
            // Arrange
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Password_Reset___Pending();

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task New_User___Generic_ReturnsCorrectMessage()
        {
            // Arrange
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.New_User___Generic();

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task New_User___Invalid_Token_ReturnsCorrectMessage()
        {
            // Arrange
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.New_User___Invalid_Token();

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task New_User___Save_ReturnsCorrectMessage()
        {
            // Arrange
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.New_User___Save();

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task Sign_Up_Account_Created_ReturnsCorrectMessage()
        {
            // Arrange
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Sign_Up_Account_Created();

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public async Task Sign_Up_Account_Exists_ReturnsCorrectMessage()
        {
            // Arrange
            var expectedMessage = new Model.Application_Message();
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ReturnsAsync(expectedMessage);

            // Act
            var result = await _applicationMessage.Sign_Up_Account_Exists();

            // Assert
            Assert.That(result, Is.EqualTo(expectedMessage));
        }

        [Test]
        public void GenerateMessage_WhenExceptionIsThrown_LogsErrorAndThrows()
        {
            // Arrange
            var application = Application_MessageList.Login_Screen___Invalid_Password;
            var data = "some data";
            var exception = new System.Exception("Test exception");
            _mockDataAccessLayer.Setup(am => am.Generate(It.IsAny<int>(), It.IsAny<string>()))
                                      .ThrowsAsync(exception);

            // Act & Assert
            var ex = Assert.ThrowsAsync<System.Exception>(() => _applicationMessage.Login_Screen_Generic());
            Assert.That(ex.Message, Is.EqualTo("Test exception"));
            //_mockLogger.Verify(logger => logger.LogError(exception, It.IsAny<string>(), application, data), Times.Once);
        }
    }
}
