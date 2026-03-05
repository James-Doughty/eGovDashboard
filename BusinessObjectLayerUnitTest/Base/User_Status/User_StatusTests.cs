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
    public class User_StatusTests
    {
        private Mock<DataAccessLayer.IUser_Status> _mockDataAccess;
        private User_Status _userStatus;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock object
            _mockDataAccess = new Mock<DataAccessLayer.IUser_Status>();

            // Initialize the class under test with mocked dependencies
            _userStatus = new User_Status(_mockDataAccess.Object);
        }

        [Test]
        public async Task By_Id_ShouldReturnExpectedUserStatus()
        {
            // Arrange
            int testId = 1;
            var expectedStatus = new Model.User_Status
            {
                Id = testId,
                Status = "Active",
                Time_Stamp = DateTime.UtcNow
            };

            _mockDataAccess
                .Setup(m => m.By_Id(testId))
                .ReturnsAsync(expectedStatus);

            // Act
            var result = await _userStatus.By_Id(testId);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Id, Is.EqualTo(expectedStatus.Id), "Status ID should match the expected value");
            Assert.That(result.Status, Is.EqualTo(expectedStatus.Status), "Status should match the expected value");
        }

        [Test]
        public async Task By_Id_ShouldReturnNull_WhenIdNotFound()
        {
            // Arrange
            int testId = 99;

            _mockDataAccess
                .Setup(m => m.By_Id(testId))
                .ReturnsAsync((Model.User_Status)null);

            // Act
            var result = await _userStatus.By_Id(testId);

            // Assert
            Assert.That(result, Is.Null, "Result should be null when the ID is not found");
        }

        [Test]
        public async Task List_ShouldReturnExpectedStatuses()
        {
            // Arrange
            var expectedStatuses = new List<Model.User_Status>
            {
                new Model.User_Status { Id = 1, Status = "Active", Time_Stamp = DateTime.UtcNow },
                new Model.User_Status { Id = 2, Status = "Inactive", Time_Stamp = DateTime.UtcNow }
            };

            _mockDataAccess
                .Setup(m => m.List())
                .ReturnsAsync(expectedStatuses);

            // Act
            var result = await _userStatus.List();

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(2), "The count of statuses should match the expected value");
            Assert.That(result[0].Status, Is.EqualTo("Active"), "The first status should match");
            Assert.That(result[1].Status, Is.EqualTo("Inactive"), "The second status should match");
        }

        [Test]
        public async Task List_ShouldReturnEmptyList_WhenNoStatusesExist()
        {
            // Arrange
            var expectedStatuses = new List<Model.User_Status>();

            _mockDataAccess
                .Setup(m => m.List())
                .ReturnsAsync(expectedStatuses);

            // Act
            var result = await _userStatus.List();

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(0), "The count should be zero when no statuses exist");
        }
    }
}
