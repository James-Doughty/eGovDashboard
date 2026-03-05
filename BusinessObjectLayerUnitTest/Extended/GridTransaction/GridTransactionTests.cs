using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BusinessObjectLayer;
using BusinessObjectLayer.Security;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class GridTransactionTests
    {
        private Mock<DataAccessLayer.IGridTransaction> mockGridTransaction;
        private Mock<IUserToken> mockUserToken;
        private Mock<ILogger<GridTransaction>> mockLogger;
        private GridTransaction gridTransaction;

        [SetUp]
        public void Setup()
        {
            mockGridTransaction = new Mock<DataAccessLayer.IGridTransaction>();
            mockUserToken = new Mock<IUserToken>();
            mockLogger = new Mock<ILogger<GridTransaction>>();

            gridTransaction = new GridTransaction(
                _gridTransaction: mockGridTransaction.Object
            );
            gridTransaction = new GridTransaction(
                _gridTransaction: mockGridTransaction.Object,
                userToken: mockUserToken.Object,
                logger: mockLogger.Object
            );
        }

        [Test]
        public async Task Search_ReturnsResults_WhenUserTokenIsValid()
        {
            // Arrange
            var gridTransactionSearch = new Model.GridTransaction_Search
            {
                Capture_Date_Start = DateTime.Now.AddDays(-1),
                Capture_Date_End = DateTime.Now,
                Sort = "asc",
                Page = 1,
                Page_Size = 10,
                Merchant_Filter = "merchant",
                Terminal_Filter = "terminal",
                Data_Filter = "data",
                From_Amount = 10,
                To_Amount = 100,
                Iotp_Transaction_Status_Id = "status",
                Id = 1
            };

            var expectedResults = new List<Model.GridTransaction> { new Model.GridTransaction() };

            var userId = new Model.User { Id = 1 };
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);
            mockGridTransaction.Setup(x => x.Search(
                It.IsAny<DateTime?>(),
                It.IsAny<DateTime?>(),
                It.IsAny<string>(),
                It.IsAny<int?>(),
                It.IsAny<int?>(),
                It.IsAny<int?>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<decimal?>(),
                It.IsAny<decimal?>(),
                It.IsAny<string>(),
                It.IsAny<int?>()
            )).ReturnsAsync(expectedResults);

            // Act
            var results = await gridTransaction.Search(gridTransactionSearch);

            // Assert
            Assert.That(results, Is.EqualTo(expectedResults));
        }

        [Test]
        public async Task Search_ReturnsNull_WhenUserTokenIsInvalid()
        {
            // Arrange
            var gridTransactionSearch = new Model.GridTransaction_Search();
            var userId = new Model.User { Id = 1 };
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);

            // Act
            var results = await gridTransaction.Search(gridTransactionSearch);

            // Assert
            Assert.That(results, Is.Null);
        }

        [Test]
        public async Task Search_LogsError_WhenExceptionIsThrown()
        {
            // Arrange
            var gridTransactionSearch = new Model.GridTransaction_Search();
            mockUserToken.Setup(x => x.GetUser()).ThrowsAsync(new Exception("Test exception"));

            // Act
            var results = await gridTransaction.Search(gridTransactionSearch);

            // Assert
            Assert.That(results, Is.Null);
            mockLogger.Verify(
                x => x.Log(
                    It.Is<LogLevel>(l => l == LogLevel.Error),
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("An error occurred during the search operation.")),
                    It.Is<Exception>(ex => ex.Message == "Test exception"),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()
                ), Times.Once
            );
        }
    }
}
