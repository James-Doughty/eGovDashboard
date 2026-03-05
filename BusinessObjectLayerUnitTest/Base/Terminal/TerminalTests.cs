using System;
using System.Collections.Generic;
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
    public class TerminalTests
    {
        private Mock<DataAccessLayer.ITerminal> _mockTerminalDataAccess;
        private Mock<IUserToken> _mockUserToken;
        private Mock<ILogger<Terminal>> _mockLogger;
        private Terminal _terminal;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock objects
            _mockTerminalDataAccess = new Mock<DataAccessLayer.ITerminal>();
            _mockUserToken = new Mock<IUserToken>();
            _mockLogger = new Mock<ILogger<Terminal>>();

            // Initialize the class under test with mocked dependencies
            _terminal = new Terminal(_mockTerminalDataAccess.Object);
            _terminal = new Terminal(_mockTerminalDataAccess.Object, _mockUserToken.Object, _mockLogger.Object);
        }

        [Test]
        public async Task Save_ShouldReturnValidActionResult_WhenUserTokenIsValid()
        {
            // Arrange
            var testTerminal = new Model.Terminal
            {
                Id = 1,
                Tid = "TID123",
                Terminal_Name = "Test Terminal"
            };
            var user = new Model.User { Id = 100 };

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            _mockTerminalDataAccess.Setup(m => m.Save(testTerminal, It.IsAny<DataAccessLayer.ITransaction>())).ReturnsAsync(testTerminal);

            // Act
            var result = await _terminal.Save(testTerminal);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Valid, Is.True, "Result should be valid");
            Assert.That(result.Object, Is.EqualTo(testTerminal), "Result object should match the input terminal");
        }

        [Test]
        public async Task Save_ShouldReturnInvalidActionResult_WhenUserTokenIsNull()
        {
            // Arrange
            var testTerminal = new Model.Terminal { Id = 1, Tid = "TID123", Terminal_Name = "Test Terminal" };

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync((Model.User)null);

            // Act
            var result = await _terminal.Save(testTerminal);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Valid, Is.False, "Result should be invalid");
            Assert.That(result.Exception, Is.EqualTo("User token is null."), "Exception message should indicate null user token");
        }

        [Test]
        public async Task Save_ShouldLogError_WhenExceptionOccurs()
        {
            // Arrange
            var testTerminal = new Model.Terminal { Id = 1, Tid = "TID123", Terminal_Name = "Test Terminal" };
            var user = new Model.User { Id = 100 };

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);

            _mockTerminalDataAccess
                .Setup(m => m.Save(testTerminal, It.IsAny<DataAccessLayer.ITransaction>()))
                .ThrowsAsync(new Exception("Data access error"));

            // Act & Assert
            await _terminal.Save(testTerminal);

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
        public async Task By_Id_ShouldReturnExpectedResult()
        {
            // Arrange
            int testId = 1;
            var expectedTerminal = new Model.Terminal { Id = testId, Terminal_Name = "Test Terminal" };

            _mockTerminalDataAccess.Setup(m => m.By_Id(testId)).ReturnsAsync(expectedTerminal);

            // Act
            var result = await _terminal.By_Id(testId);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Id, Is.EqualTo(expectedTerminal.Id), "Terminal ID should match the expected value");
            Assert.That(result.Terminal_Name, Is.EqualTo(expectedTerminal.Terminal_Name), "Terminal name should match the expected value");
        }

        [Test]
        public async Task By_Merchant_Id_ShouldReturnExpectedResults()
        {
            // Arrange
            int testMerchantId = 1;
            var expectedTerminals = new List<Model.Terminal>
            {
                new Model.Terminal { Id = 1, Merchant_Id = testMerchantId, Terminal_Name = "Terminal A" },
                new Model.Terminal { Id = 2, Merchant_Id = testMerchantId, Terminal_Name = "Terminal B" }
            };

            _mockTerminalDataAccess.Setup(m => m.By_Merchant_Id(testMerchantId)).ReturnsAsync(expectedTerminals);

            // Act
            var result = await _terminal.By_Merchant_Id(testMerchantId);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(expectedTerminals.Count), "Result count should match the expected count");
            Assert.That(result, Is.EquivalentTo(expectedTerminals), "Result list should match the expected terminals");
        }

        [Test]
        public async Task List_ShouldReturnExpectedResults()
        {
            // Arrange
            var expectedTerminals = new List<Model.Terminal>
            {
                new Model.Terminal { Id = 1, Terminal_Name = "Terminal A" },
                new Model.Terminal { Id = 2, Terminal_Name = "Terminal B" }
            };

            _mockTerminalDataAccess.Setup(m => m.List()).ReturnsAsync(expectedTerminals);

            // Act
            var result = await _terminal.List();

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(expectedTerminals.Count), "Result count should match the expected count");
            Assert.That(result, Is.EquivalentTo(expectedTerminals), "Result should match the expected list");
        }
    }
}
