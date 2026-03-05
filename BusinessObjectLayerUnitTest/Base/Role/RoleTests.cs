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
    public class RoleTests
    {
        private Mock<DataAccessLayer.IRole> _mockRoleDataAccess;
        private Mock<IUserToken> _mockUserToken;
        private Mock<ILogger<Role>> _mockLogger;
        private Role _role;

        [SetUp]
        public void Setup()
        {            
            // Initialize the mock objects
            _mockRoleDataAccess = new Mock<DataAccessLayer.IRole>();
            _mockUserToken = new Mock<IUserToken>();
            _mockLogger = new Mock<ILogger<Role>>();

            // Initialize the class under test with mocked dependencies
            _role = new Role(_mockRoleDataAccess.Object, _mockUserToken.Object, _mockLogger.Object);
        }

        [Test]
        public async Task By_User_Id_ShouldReturnExpectedResults_WhenUserTokenIsValid()
        {
            // Arrange
            var user = new Model.User { Id = 100 };
            var expectedRoles = new List<Model.Role>
            {
                new Model.Role { Id = 1, role = "Admin", External_Account = false },
                new Model.Role { Id = 2, role = "User", External_Account = true }
            };

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            _mockRoleDataAccess.Setup(m => m.By_User_Id(user.Id)).ReturnsAsync(expectedRoles);

            // Act
            var result = await _role.By_User_Id();

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(expectedRoles.Count), "Result count should match the expected count");
            Assert.That(result, Is.EquivalentTo(expectedRoles), "Result should match the expected roles list");
        }

        [Test]
        public async Task By_User_Id_ShouldReturnNull_WhenUserTokenIsInvalid()
        {
            // Arrange
            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync((Model.User)null);

            // Act
            var result = await _role.By_User_Id();

            // Assert
            Assert.That(result, Is.Null, "Result should be null when user token is invalid");
        }

        [Test]
        public async Task By_User_Id_ShouldLogError_WhenExceptionOccurs()
        {
            // Arrange
            var user = new Model.User { Id = 100 };
            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            _mockRoleDataAccess.Setup(m => m.By_User_Id(user.Id)).ThrowsAsync(new Exception("Data access error"));

            // Act & Assert
            await _role.By_User_Id();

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
        public async Task Delete_ShouldReturnTrue_WhenDeletionIsSuccessful()
        {
            // Arrange
            int testRoleId = 1;
            int testUserId = 100;
            var user = new Model.User { Id = 100 };
            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            var role = new Model.Role { Id = 1, role = "Admin", External_Account = false };

            _mockRoleDataAccess.Setup(m => m.Delete(testRoleId, testUserId)).ReturnsAsync(true);

            // Act
            var result = await _role.Delete(role);

            // Assert
            Assert.That(result, Is.True, "Deletion should return true for successful deletion");
        }

        [Test]
        public async Task Delete_ShouldReturnFalse_WhenDeletionFails()
        {
            // Arrange
            int testRoleId = 1;
            int testUserId = 100;
            var role = new Model.Role { Id = 1, role = "Admin", External_Account = false };

            _mockRoleDataAccess.Setup(m => m.Delete(testRoleId, testUserId)).ReturnsAsync(false);

            // Act
            var result = await _role.Delete(role);

            // Assert
            Assert.That(result, Is.False, "Deletion should return false when it fails");
        }

        [Test]
        public async Task Delete_ShouldThrowException_WhenDataAccessFails()
        {
            // Arrange
            int testRoleId = 1;
            int testUserId = 100;
            var role = new Model.Role { Id = 1, role = "Admin", External_Account = false };
            var user = new Model.User { Id = 100 };
            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);

            _mockRoleDataAccess.Setup(m => m.Delete(testRoleId, testUserId)).ThrowsAsync(new Exception("Data access error"));

            // Act & Assert
            var result = await _role.Delete(role);

            // Assert
            Assert.That(result, Is.False, "Deletion should return false when it fails");
        }
    }
}
