using BusinessObjectLayer;
using BusinessObjectLayer.Security;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class GridTerminalTests
    {
        private Mock<DataAccessLayer.IGridTerminal> _mockGridTerminalDataAccess;
        private Mock<IUserToken> _mockUserToken;
        private Mock<ILogger<GridTerminal>> _mockLogger;
        private GridTerminal _gridTerminal;

        [SetUp]
        public void Setup()
        {
            _mockGridTerminalDataAccess = new Mock<DataAccessLayer.IGridTerminal>();
            _mockUserToken = new Mock<IUserToken>();
            _mockLogger = new Mock<ILogger<GridTerminal>>();

            _gridTerminal = new GridTerminal(
                _gridTerminal: _mockGridTerminalDataAccess.Object
            );

            _gridTerminal = new GridTerminal(
                _gridTerminal: _mockGridTerminalDataAccess.Object,
                userToken: _mockUserToken.Object,
                logger: _mockLogger.Object
            );
        }

        [Test]
        public async Task Search_WithValidUserToken_ReturnsSearchResults()
        {
            // Arrange
            var userId = new Model.User { Id = 1 };
            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);
            var searchResults = new List<Model.GridTerminal> { new Model.GridTerminal() };
            _mockGridTerminalDataAccess.Setup(dal => dal.Search(
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(),
                It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()
            )).ReturnsAsync(searchResults);

            var searchCriteria = new Model.GridTerminal_Search
            {
                Sort = "Column",
                Sort_Order = "ASC",
                TID = "123",
                Terminal_Name = "Terminal",
                Accounting_Template = "Template",
                Merchant_Id = 1
            };

            // Act
            var result = await _gridTerminal.Search(searchCriteria);

            // Assert
            Assert.That(result, Is.EqualTo(searchResults));
        }

        [Test]
        public async Task Search_WithNullUserToken_LogsWarningAndReturnsNull()
        {
            // Arrange
            var userId = new Model.User { Id = 1 };
            _gridTerminal = new GridTerminal(
                _gridTerminal: _mockGridTerminalDataAccess.Object,
                userToken: null,
                logger: _mockLogger.Object
            );
            var searchCriteria = new Model.GridTerminal_Search();

            // Act
            var result = await _gridTerminal.Search(searchCriteria);

            // Assert
            Assert.That(result, Is.Null);
            _mockLogger.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Warning),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("User token is null")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Once);
        }

        [Test]
        public async Task Search_WithException_LogsErrorAndReturnsNull()
        {
            // Arrange
            _mockUserToken.Setup(ut => ut.GetUser()).ThrowsAsync(new Exception("Test exception"));
            var searchCriteria = new Model.GridTerminal_Search();

            // Act
            var result = await _gridTerminal.Search(searchCriteria);

            // Assert
            Assert.That(result, Is.Null);
            _mockLogger.Verify(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the search operation")),
                It.IsAny<Exception>(),
                It.Is<Func<It.IsAnyType, Exception, string>>((v, t) => true)), Times.Once);
        }
    }
}
