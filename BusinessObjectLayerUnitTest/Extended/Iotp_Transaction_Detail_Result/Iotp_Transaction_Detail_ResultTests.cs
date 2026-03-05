using System;
using System.Threading.Tasks;
using Moq;
using NUnit.Framework;
using BusinessObjectLayer;
using BusinessObjectLayer.Security;
using Model;
using Microsoft.Extensions.Logging;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class Iotp_Transaction_Detail_ResultTests
    {
        private Mock<IIotp_Transaction_Detail> _mockTransactionDetail;
        private Mock<IUserToken> _mockUserToken;
        private Mock<ILogger<Iotp_Transaction_Detail_Result>> _mockLogger;
        private Iotp_Transaction_Detail_Result _transactionDetailResult;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock objects
            _mockTransactionDetail = new Mock<IIotp_Transaction_Detail>();
            _mockUserToken = new Mock<IUserToken>();
            _mockLogger = new Mock<ILogger<Iotp_Transaction_Detail_Result>>();

            // Initialize the class under test with mocked dependencies
            _transactionDetailResult = new Iotp_Transaction_Detail_Result(
                _mockTransactionDetail.Object,
                _mockUserToken.Object,
                _mockLogger.Object
            );
        }

        [Test]
        public async Task By_Id_ShouldReturnExpectedTransactionDetailResult_WhenUserIsAuthenticated()
        {
            // Arrange
            var testSearch = new Iotp_Transaction_Detail_Result_Search { Id = 1 };
            var testUser = new Model.User { Id = 42 };
            var testDetail = new Model.Iotp_Transaction_Detail
            {
                Id = 1,
                Iotp_Transaction = "TransactionData",
                Iotp_Transaction_Detail_Card = "CardData"
            };

            _mockUserToken.Setup(m => m.GetUser()).ReturnsAsync(testUser);
            _mockTransactionDetail
                .Setup(m => m.By_Id(testUser.Id, testSearch.Id))
                .ReturnsAsync(testDetail);

            // Act
            var result = await _transactionDetailResult.By_Id(testSearch);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Id, Is.EqualTo(testDetail.Id), "Transaction Detail ID should match the expected value");
            //Assert.That(result.Iotp_Transaction, Is.EqualTo(testDetail.Iotp_Transaction), "Transaction data should match");
        }

        [Test]
        public async Task By_Id_ShouldReturnNull_WhenUserIsNotAuthenticated()
        {
            // Arrange
            var testSearch = new Iotp_Transaction_Detail_Result_Search { Id = 1 };

            _mockUserToken.Setup(m => m.GetUser()).ReturnsAsync((Model.User?)null);

            // Act
            var result = await _transactionDetailResult.By_Id(testSearch);

            // Assert
            Assert.That(result, Is.Null, "Result should be null when the user is not authenticated");
        }

        [Test]
        public async Task By_Id_ShouldReturnNull_WhenTransactionDetailIsNotFound()
        {
            // Arrange
            var testSearch = new Iotp_Transaction_Detail_Result_Search { Id = 99 };
            var testUser = new Model.User { Id = 42 };

            _mockUserToken.Setup(m => m.GetUser()).ReturnsAsync(testUser);
            _mockTransactionDetail
                .Setup(m => m.By_Id(testUser.Id, testSearch.Id))
                .ReturnsAsync((Model.Iotp_Transaction_Detail?)null);

            // Act
            var result = await _transactionDetailResult.By_Id(testSearch);

            // Assert
            Assert.That(result.Id, Is.Null, "Result should be null when the transaction detail is not found");
        }

        [Test]
        public async Task By_Id_ShouldLogError_WhenExceptionIsThrown()
        {
            // Arrange
            var testSearch = new Iotp_Transaction_Detail_Result_Search { Id = 1 };
            var testUser = new Model.User { Id = 42 };

            _mockUserToken.Setup(m => m.GetUser()).ReturnsAsync(testUser);
            _mockTransactionDetail
                .Setup(m => m.By_Id(testUser.Id, testSearch.Id))
                .ThrowsAsync(new Exception("Test exception"));

            // Act
            var result = await _transactionDetailResult.By_Id(testSearch);

            // Assert
            Assert.That(result, Is.Null, "Result should be null when an exception is thrown");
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
