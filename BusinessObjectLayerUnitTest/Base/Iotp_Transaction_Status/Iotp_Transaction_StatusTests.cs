using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using NUnit.Framework;
using BusinessObjectLayer;
using Model;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class Iotp_Transaction_StatusTests
    {
        private Mock<DataAccessLayer.IIotp_Transaction_Status> _mockTransactionStatusDataAccess;
        private Iotp_Transaction_Status _transactionStatus;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock object
            _mockTransactionStatusDataAccess = new Mock<DataAccessLayer.IIotp_Transaction_Status>();

            // Initialize the class under test with mocked dependencies
            _transactionStatus = new Iotp_Transaction_Status(_mockTransactionStatusDataAccess.Object);
        }

        [Test]
        public async Task By_Id_ShouldReturnExpectedResult()
        {
            // Arrange
            int testId = 1;
            var expectedStatus = new Model.Iotp_Transaction_Status
            {
                Id = testId,
                Transaction_State = "Completed",
                Status_Description = "Transaction has been completed successfully",
                Time_Stamp = DateTime.UtcNow,
                User_Id_Stamp = 100
            };

            _mockTransactionStatusDataAccess
                .Setup(m => m.By_Id(testId))
                .ReturnsAsync(expectedStatus);

            // Act
            var result = await _transactionStatus.By_Id(testId);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Id, Is.EqualTo(expectedStatus.Id), "Status ID should match the expected value");
            Assert.That(result.Transaction_State, Is.EqualTo(expectedStatus.Transaction_State), "Transaction State should match the expected value");
            Assert.That(result.Status_Description, Is.EqualTo(expectedStatus.Status_Description), "Status Description should match the expected value");
        }

        [Test]
        public async Task By_Id_ShouldReturnNull_WhenStatusNotFound()
        {
            // Arrange
            int testId = 9999; // Non-existent status ID
            _mockTransactionStatusDataAccess
                .Setup(m => m.By_Id(testId))
                .ReturnsAsync((Model.Iotp_Transaction_Status)null);

            // Act
            var result = await _transactionStatus.By_Id(testId);

            // Assert
            Assert.That(result, Is.Null, "Result should be null for a non-existent status ID");
        }

        [Test]
        public async Task List_ShouldReturnExpectedResults()
        {
            // Arrange
            var expectedStatuses = new List<Model.Iotp_Transaction_Status>
            {
                new Model.Iotp_Transaction_Status { Id = 1, Transaction_State = "Completed", Status_Description = "Transaction completed" },
                new Model.Iotp_Transaction_Status { Id = 2, Transaction_State = "Pending", Status_Description = "Transaction is pending" }
            };

            _mockTransactionStatusDataAccess
                .Setup(m => m.List())
                .ReturnsAsync(expectedStatuses);

            // Act
            var result = await _transactionStatus.List();

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(expectedStatuses.Count), "Result count should match the expected count");
            Assert.That(result, Is.EquivalentTo(expectedStatuses), "Result list should match the expected list");
        }

        [Test]
        public async Task List_ShouldHandleEmptyResults()
        {
            // Arrange
            _mockTransactionStatusDataAccess
                .Setup(m => m.List())
                .ReturnsAsync(new List<Model.Iotp_Transaction_Status>());

            // Act
            var result = await _transactionStatus.List();

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(0), "Result list should be empty");
        }

        [Test]
        public void By_Id_ShouldThrowException_WhenDataAccessFails()
        {
            // Arrange
            int testId = 1;
            _mockTransactionStatusDataAccess
                .Setup(m => m.By_Id(testId))
                .ThrowsAsync(new Exception("Data access error"));

            // Act & Assert
            Assert.ThrowsAsync<Exception>(
                async () => await _transactionStatus.By_Id(testId),
                "Calling By_Id should throw an exception when the data access layer fails"
            );
        }
    }
}
