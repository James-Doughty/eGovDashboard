using System;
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
    public class TransactionQueueTests
    {
        private Mock<DataAccessLayer.ITransaction_Queue> _mockTransactionQueue;
        private Mock<DataAccessLayer.IUser_Connection> _mockUserConnection;
        private Mock<IUserToken> _mockUserToken;
        private Mock<ILogger<Transaction_Queue>> _mockLogger;
        private Transaction_Queue _transactionQueue;

        [SetUp]
        public void Setup()
        {
            // Initialize mock objects
            _mockTransactionQueue = new Mock<DataAccessLayer.ITransaction_Queue>();
            _mockUserConnection = new Mock<DataAccessLayer.IUser_Connection>();
            _mockUserToken = new Mock<IUserToken>();
            _mockLogger = new Mock<ILogger<Transaction_Queue>>();

            // Initialize the class under test with mocked dependencies
            _transactionQueue = new Transaction_Queue(
                _mockTransactionQueue.Object,
                _mockUserToken.Object,
                _mockLogger.Object,
                _mockUserConnection.Object
            );
        }

        [Test]
        public async Task StartMonitoring_ShouldReturnValidActionResult_WhenUserIsAuthenticated()
        {
            // Arrange
            var testConnectionId = "test-connection-id";
            var testUser = new Model.User { Id = 42 };
            var expectedUserConnection = new User_Connection
            {
                Connection_Id = testConnectionId,
                User_Id = testUser.Id,
                User_Id_Stamp = testUser.Id,
                Time_Stamp = DateTime.Now
            };

            _mockUserToken.Setup(m => m.GetUser()).ReturnsAsync(testUser);
            _mockUserConnection.Setup(m => m.Save(It.IsAny<User_Connection>()))
                .ReturnsAsync(expectedUserConnection);

            // Act
            var result = await _transactionQueue.StartMonitoring(testConnectionId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.True, "Action result should be valid");
            Assert.That(result.Object, Is.EqualTo(expectedUserConnection), "Returned object should match the expected user connection");
            _mockTransactionQueue.Verify(m => m.StartMonitoring(), Times.Once, "StartMonitoring should be called once");
        }

        [Test]
        public async Task StartMonitoring_ShouldFail_WhenUserIsNull()
        {
            // Arrange
            var testConnectionId = "test-connection-id";

            _mockUserToken.Setup(m => m.GetUser()).ReturnsAsync((Model.User?)null);

            // Act & Assert
            var result = await _transactionQueue.StartMonitoring(testConnectionId);
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.False, "Action result should be invalid");
            Assert.That(result.Exception, Is.EqualTo("Missing User Token"), "Missing User Token");
        }

        [Test]
        public async Task StartMonitoring_ShouldLogError_WhenExceptionIsThrown()
        {
            // Arrange
            var testConnectionId = "test-connection-id";
            var testUser = new Model.User { Id = 42 };

            _mockUserToken.Setup(m => m.GetUser()).ReturnsAsync(testUser);
            _mockUserConnection
                .Setup(m => m.Save(It.IsAny<User_Connection>()))
                .ThrowsAsync(new Exception("Test exception"));

            // Act
            var result = await _transactionQueue.StartMonitoring(testConnectionId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.False, "Action result should be invalid");
            Assert.That(result.Exception, Is.EqualTo("Test exception"), "Exception message should be returned");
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
        public void StopMonitoring_ShouldCallStopMonitoringInDataAccessLayer()
        {
            // Act
            _transactionQueue.StopMonitoring();

            // Assert
            _mockTransactionQueue.Verify(m => m.StopMonitoring(), Times.Once, "StopMonitoring should be called once");
        }

    }
}

