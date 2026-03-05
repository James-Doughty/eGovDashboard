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
    public class User_TerminalTests
    {
        private Mock<DataAccessLayer.IUser_Terminal> _mockDataAccess;
        private User_Terminal _userTerminal;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock object
            _mockDataAccess = new Mock<DataAccessLayer.IUser_Terminal>();

            // Initialize the class under test with mocked dependencies
            _userTerminal = new User_Terminal(_mockDataAccess.Object);
        }

        [Test]
        public async Task By_User_ID_ShouldReturnExpectedTerminals()
        {
            // Arrange
            int testUserId = 1;
            var expectedTerminals = new List<Model.User_Terminal>
            {
                new Model.User_Terminal { Terminal_Id = 101, User_Id = testUserId, Time_Stamp = DateTime.UtcNow },
                new Model.User_Terminal { Terminal_Id = 102, User_Id = testUserId, Time_Stamp = DateTime.UtcNow }
            };

            _mockDataAccess
                .Setup(m => m.By_User_ID(testUserId))
                .ReturnsAsync(expectedTerminals);

            // Act
            var result = await _userTerminal.By_User_ID(testUserId);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(2), "The count of terminals should match the expected value");
            Assert.That(result[0].Terminal_Id, Is.EqualTo(101), "The first terminal ID should match");
            Assert.That(result[1].Terminal_Id, Is.EqualTo(102), "The second terminal ID should match");
        }

        [Test]
        public async Task By_User_ID_Merchant_Id_ShouldReturnExpectedTerminals()
        {
            // Arrange
            int testUserId = 1;
            int testMerchantId = 201;
            var expectedTerminals = new List<Model.User_Terminal>
            {
                new Model.User_Terminal { Terminal_Id = 103, User_Id = testUserId, Time_Stamp = DateTime.UtcNow },
                new Model.User_Terminal { Terminal_Id = 104, User_Id = testUserId, Time_Stamp = DateTime.UtcNow }
            };

            _mockDataAccess
                .Setup(m => m.By_User_ID_Merchant_Id(testUserId, testMerchantId))
                .ReturnsAsync(expectedTerminals);

            // Act
            var result = await _userTerminal.By_User_ID_Merchant_Id(testUserId, testMerchantId);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(2), "The count of terminals should match the expected value");
            Assert.That(result[0].Terminal_Id, Is.EqualTo(103), "The first terminal ID should match");
            Assert.That(result[1].Terminal_Id, Is.EqualTo(104), "The second terminal ID should match");
        }

        [Test]
        public async Task Delete_ShouldReturnTrue_WhenDeletionSucceeds()
        {
            // Arrange
            int testTerminalId = 101;
            int testUserId = 1;
            int testUserStampId = 10;

            _mockDataAccess
                .Setup(m => m.Delete(testTerminalId, testUserId, testUserStampId))
                .ReturnsAsync(true);

            // Act
            var result = await _userTerminal.Delete(testTerminalId, testUserId, testUserStampId);

            // Assert
            Assert.That(result, Is.True, "Delete should return true when deletion succeeds");
        }

        [Test]
        public async Task Delete_ShouldReturnFalse_WhenDeletionFails()
        {
            // Arrange
            int testTerminalId = 101;
            int testUserId = 1;
            int testUserStampId = 10;

            _mockDataAccess
                .Setup(m => m.Delete(testTerminalId, testUserId, testUserStampId))
                .ReturnsAsync(false);

            // Act
            var result = await _userTerminal.Delete(testTerminalId, testUserId, testUserStampId);

            // Assert
            Assert.That(result, Is.False, "Delete should return false when deletion fails");
        }

        [Test]
        public async Task Save_ShouldReturnSavedUserTerminal()
        {
            // Arrange
            var userTerminalToSave = new Model.User_Terminal
            {
                Terminal_Id = 105,
                User_Id = 2,
                Time_Stamp = DateTime.UtcNow,
                User_Id_Stamp = 12
            };

            _mockDataAccess
                .Setup(m => m.Save(userTerminalToSave))
                .ReturnsAsync(userTerminalToSave);

            // Act
            var result = await _userTerminal.Save(userTerminalToSave);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Terminal_Id, Is.EqualTo(userTerminalToSave.Terminal_Id), "Terminal ID should match the expected value");
            Assert.That(result.User_Id, Is.EqualTo(userTerminalToSave.User_Id), "User ID should match the expected value");
        }

        [Test]
        public void Save_ShouldThrowException_WhenDataAccessFails()
        {
            // Arrange
            var userTerminalToSave = new Model.User_Terminal
            {
                Terminal_Id = 105,
                User_Id = 2,
                Time_Stamp = DateTime.UtcNow,
                User_Id_Stamp = 12
            };

            _mockDataAccess
                .Setup(m => m.Save(userTerminalToSave))
                .ThrowsAsync(new Exception("Data access error"));

            // Act & Assert
            Assert.ThrowsAsync<Exception>(
                async () => await _userTerminal.Save(userTerminalToSave),
                "Calling Save should throw an exception when the data access layer fails"
            );
        }
    }
}
