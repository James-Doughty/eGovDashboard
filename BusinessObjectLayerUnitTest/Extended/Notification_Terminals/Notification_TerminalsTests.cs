using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Moq;
using NUnit.Framework;
using BusinessObjectLayer;
using BusinessObjectLayer.Security;
using Microsoft.Extensions.Logging;
using Model;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class Notification_TerminalsTests
    {
        private Mock<DataAccessLayer.INotification_Terminals> _mockNotificationTerminalsDataAccess;
        private Mock<DataAccessLayer.INotification> _mockNotificationDataAccess;
        private Mock<DataAccessLayer.INotification_Terminal> _mockNotificationTerminalDataAccess;
        private Mock<IUserToken> _mockUserToken;
        private Mock<ILogger<Terminal>> _mockLogger;
        private Notification_Terminals _notificationTerminals;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock objects
            _mockNotificationTerminalsDataAccess = new Mock<DataAccessLayer.INotification_Terminals>();
            _mockNotificationDataAccess = new Mock<DataAccessLayer.INotification>();
            _mockNotificationTerminalDataAccess = new Mock<DataAccessLayer.INotification_Terminal>();
            _mockUserToken = new Mock<IUserToken>();
            _mockLogger = new Mock<ILogger<Terminal>>();

            // Initialize the class under test with mocked dependencies
            _notificationTerminals = new Notification_Terminals(
                _mockNotificationTerminalsDataAccess.Object
            );
            _notificationTerminals = new Notification_Terminals(
                _mockNotificationTerminalsDataAccess.Object,
                _mockNotificationDataAccess.Object,
                _mockNotificationTerminalDataAccess.Object,
                _mockUserToken.Object,
                _mockLogger.Object
            );
        }

        [Test]
        public async Task Save_ShouldReturnValidActionResult_WhenValidDataAndUserProvided()
        {
            // Arrange
            var user = new Model.User { Id = 100 };
            var testNotificationTerminal = new Model.Notification_Terminals
            {
                Notification_Id = 1,
                Notification_Type_Id = 2,
                Configuration = "Test Configuration",
                Terminals = new List<Notification_Terminal_Terminals>
                {
                    new Notification_Terminal_Terminals { Id = 1, Merchant_Id = 1 },
                    new Notification_Terminal_Terminals { Id = 2, Merchant_Id = 2 }
                }
            };
            var Terminals = new List<Model.Notification_Terminal>
                {
                    new Notification_Terminal { Notification_Id = 1, Terminal_Id = 1 },
                    new Notification_Terminal { Notification_Id = 3, Terminal_Id = 3 }
                };

            _mockNotificationTerminalDataAccess.Setup((nt) => nt.By_Notification_Id(testNotificationTerminal.Notification_Id)).ReturnsAsync(Terminals);
            //notification_Terminal.By_Notification_Id(notificationId);

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            _mockNotificationDataAccess
                .Setup(m => m.Save(It.IsAny<Notification>()))
                .ReturnsAsync(new Notification { Id = 1 });

            // Act
            var result = await _notificationTerminals.Save(testNotificationTerminal);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Valid, Is.True, "Result should be valid");
            Assert.That(result.Object, Is.EqualTo(testNotificationTerminal), "Result object should match the input notification terminal");
        }


        [Test]
        public async Task Save_ShouldReturnValidActionResult_WhenValidDataAndUserProvidedAndNoTerminals()
        {
            // Arrange
            var user = new Model.User { Id = 100 };
            var testNotificationTerminal = new Model.Notification_Terminals
            {
                Notification_Id = 1,
                Notification_Type_Id = 2,
                Configuration = "Test Configuration",
                Terminals = null
            };
            var Terminals = new List<Model.Notification_Terminal>
                {
                    new Notification_Terminal { Notification_Id = 1, Terminal_Id = 1 },
                    new Notification_Terminal { Notification_Id = 3, Terminal_Id = 3 }
                };

            _mockNotificationTerminalDataAccess.Setup((nt) => nt.By_Notification_Id(testNotificationTerminal.Notification_Id)).ReturnsAsync(Terminals);
            //notification_Terminal.By_Notification_Id(notificationId);

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            _mockNotificationDataAccess
                .Setup(m => m.Save(It.IsAny<Notification>()))
                .ReturnsAsync(new Notification { Id = 1 });

            // Act
            var result = await _notificationTerminals.Save(testNotificationTerminal);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Valid, Is.True, "Result should be valid");
            Assert.That(result.Object, Is.EqualTo(testNotificationTerminal), "Result object should match the input notification terminal");
        }

        [Test]
        public async Task Save_ShouldReturnInValidActionResult_WhenMissingUserId()
        {
            // Arrange
            var user = new Model.User { Id = 100 };
            var testNotificationTerminal = new Model.Notification_Terminals
            {
                Notification_Id = 1,
                Notification_Type_Id = 2,
                Configuration = "Test Configuration",
                Terminals = new List<Notification_Terminal_Terminals>
                {
                    new Notification_Terminal_Terminals { Id = 1, Merchant_Id = 1 },
                    new Notification_Terminal_Terminals { Id = 2, Merchant_Id = 2 }
                }
            };
            var Terminals = new List<Model.Notification_Terminal>
                {
                    new Notification_Terminal { Notification_Id = 1, Terminal_Id = 1 },
                    new Notification_Terminal { Notification_Id = 3, Terminal_Id = 3 }
                };

            _mockNotificationTerminalDataAccess.Setup((nt) => nt.By_Notification_Id(testNotificationTerminal.Notification_Id)).ReturnsAsync(Terminals);

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(()=>null);
            _mockNotificationDataAccess
                .Setup(m => m.Save(It.IsAny<Notification>()))
                .ReturnsAsync(new Notification { Id = 1 });

            // Act
            var result = await _notificationTerminals.Save(testNotificationTerminal);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Valid, Is.False, "Result should be valid");
            Assert.That(result.Exception, Is.EqualTo("Invalid user token"), "Result should warn of missing user id");
        }

        [Test]
        public async Task Save_ShouldLogError_WhenExceptionOccurs()
        {
            // Arrange
            var user = new Model.User { Id = 100 };
            var testNotificationTerminal = new Model.Notification_Terminals { Notification_Id = 1 };

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            _mockNotificationDataAccess
                .Setup(m => m.Save(It.IsAny<Notification>()))
                .ThrowsAsync(new Exception("Test Exception"));

            // Act
            var result = await _notificationTerminals.Save(testNotificationTerminal);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Valid, Is.False, "Result should be invalid");
            Assert.That(result.Exception, Is.EqualTo("Test Exception"), "Exception message should match");
            _mockLogger.Verify(
                logger => logger.Log(
                    It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((@object, @type) => true),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.AtLeastOnce);
        }

        [Test]
        public async Task By_User_Id_ShouldReturnExpectedResult_WhenUserTokenIsValid()
        {
            // Arrange
            var user = new Model.User { Id = 100 };
            var expectedTerminals = new List<Model.Notification_Terminals>
            {
                new Model.Notification_Terminals { Notification_Id = 1 },
                new Model.Notification_Terminals { Notification_Id = 2 }
            };

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            _mockNotificationTerminalsDataAccess
                .Setup(m => m.By_User_Id(user.Id))
                .ReturnsAsync(expectedTerminals);

            // Act
            var result = await _notificationTerminals.By_User_Id();

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(expectedTerminals.Count), "Result count should match expected count");
            Assert.That(result, Is.EquivalentTo(expectedTerminals), "Result should match the expected list");
        }


        [Test]
        public async Task By_User_Id_ShouldReturnEmptyResult_WhenNoUserTokenIsValid()
        {
            // Arrange
            var user = new Model.User { Id = 100 };
            var expectedTerminals = new List<Model.Notification_Terminals>
            {
                new Model.Notification_Terminals { Notification_Id = 1 },
                new Model.Notification_Terminals { Notification_Id = 2 }
            };

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(() => null);
            _mockNotificationTerminalsDataAccess
                .Setup(m => m.By_User_Id(user.Id))
                .ReturnsAsync(expectedTerminals);

            // Act
            var result = await _notificationTerminals.By_User_Id();

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(0), "Result should be 0");
        }

        [Test]
        public async Task Delete_ShouldReturnEmptyResult_WhenNoUserTokenIsValid()
        {
            // Arrange
            var user = new Model.User { Id = 100 };
            var testNotificationId = 1;

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(() => null);
            _mockNotificationDataAccess
                .Setup(m => m.Delete(testNotificationId, user.Id))
                .ReturnsAsync(true);

            // Act
            var result = await _notificationTerminals.Delete(testNotificationId);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
        }

        [Test]
        public async Task Delete_ShouldReturnEmptyResult_WhenNoId()
        {
            // Arrange
            var user = new Model.User { Id = 100 };

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            _mockNotificationDataAccess
                .Setup(m => m.Delete(null, user.Id))
                .ReturnsAsync(true);

            // Act
            var result = await _notificationTerminals.Delete(null);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
        }

        [Test]
        public async Task Delete_ShouldReturnValidActionResult_WhenSuccessful()
        {
            // Arrange
            var user = new Model.User { Id = 100 };
            var testNotificationId = 1;

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            _mockNotificationDataAccess
                .Setup(m => m.Delete(testNotificationId, user.Id))
                .ReturnsAsync(true);

            // Act
            var result = await _notificationTerminals.Delete(testNotificationId);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Valid, Is.True, "Result should be valid");
        }

        [Test]
        public async Task Delete_ShouldLogError_WhenExceptionOccurs()
        {
            // Arrange
            var user = new Model.User { Id = 100 };
            var testNotificationId = 1;

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            _mockNotificationDataAccess
                .Setup(m => m.Delete(testNotificationId, user.Id))
                .ThrowsAsync(new Exception("Test Exception"));

            // Act
            var result = await _notificationTerminals.Delete(testNotificationId);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Valid, Is.False, "Result should be invalid");
            Assert.That(result.Exception, Is.EqualTo("Test Exception"), "Exception message should match");
            _mockLogger.Verify(
                logger => logger.Log(
                    It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((@object, @type) => true),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.AtLeastOnce);
        }
    }
}
