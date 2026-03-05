using System;
using System.Threading.Tasks;
using Moq;
using NUnit.Framework;
using BusinessObjectLayer;
using Model;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class Iotp_Transaction_DetailTests
    {
        private Mock<DataAccessLayer.IIotp_Transaction_Detail> _mockTransactionDetailDataAccess;
        private Iotp_Transaction_Detail _transactionDetail;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock object
            _mockTransactionDetailDataAccess = new Mock<DataAccessLayer.IIotp_Transaction_Detail>();

            // Initialize the class under test with mocked dependencies
            _transactionDetail = new Iotp_Transaction_Detail(_mockTransactionDetailDataAccess.Object);
        }

        [Test]
        public async Task By_Id_ShouldReturnExpectedResult()
        {
            // Arrange
            int testUserId = 101;
            int testTransactionId = 1001;

            var expectedTransactionDetail = new Model.Iotp_Transaction_Detail
            {
                Id = 1,
                Iotp_Transaction = "Transaction 1001",
                Iotp_Transaction_Detail_Card = "Card Detail",
                Iotp_Transaction_Detail_Ach = "ACH Detail",
                Iotp_Customer = "Customer Detail",
                Iotp_Trans_History = "History Detail",
                Iotp_Trans_Refund = "Refund Detail",
                Merchant_Terminal_Split = "Terminal Split",
                Oasis = "Oasis Data",
                Comments = "Transaction Comments"
            };

            _mockTransactionDetailDataAccess
                .Setup(m => m.By_Id(testUserId, testTransactionId))
                .ReturnsAsync(expectedTransactionDetail);

            // Act
            var result = await _transactionDetail.By_Id(testUserId, testTransactionId);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Id, Is.EqualTo(expectedTransactionDetail.Id), "Transaction ID should match the expected value");
            Assert.That(result.Iotp_Transaction, Is.EqualTo(expectedTransactionDetail.Iotp_Transaction), "Transaction detail should match the expected value");
            Assert.That(result.Comments, Is.EqualTo(expectedTransactionDetail.Comments), "Comments should match the expected value");
        }

        [Test]
        public async Task By_Id_ShouldReturnNull_WhenTransactionNotFound()
        {
            // Arrange
            int testUserId = 101;
            int testTransactionId = 9999; // Non-existent transaction ID

            _mockTransactionDetailDataAccess
                .Setup(m => m.By_Id(testUserId, testTransactionId))
                .ReturnsAsync((Model.Iotp_Transaction_Detail)null);

            // Act
            var result = await _transactionDetail.By_Id(testUserId, testTransactionId);

            // Assert
            Assert.That(result, Is.Null, "Result should be null for a non-existent transaction");
        }

        [Test]
        public void By_Id_ShouldThrowException_WhenDataAccessFails()
        {
            // Arrange
            int testUserId = 101;
            int testTransactionId = 1001;

            _mockTransactionDetailDataAccess
                .Setup(m => m.By_Id(testUserId, testTransactionId))
                .ThrowsAsync(new Exception("Data access error"));

            // Act & Assert
            Assert.ThrowsAsync<Exception>(
                async () => await _transactionDetail.By_Id(testUserId, testTransactionId),
                "Calling By_Id should throw an exception when the data access layer fails"
            );
        }
    }
}
