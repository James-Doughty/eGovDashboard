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
    public class User_MerchantTests
    {
        private Mock<DataAccessLayer.IUser_Merchant> _mockDataAccess;
        private User_Merchant _userMerchant;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock object
            _mockDataAccess = new Mock<DataAccessLayer.IUser_Merchant>();

            // Initialize the class under test with mocked dependencies
            _userMerchant = new User_Merchant(_mockDataAccess.Object);
        }

        [Test]
        public async Task By_User_ID_ShouldReturnExpectedMerchants()
        {
            // Arrange
            int testUserId = 1;
            var expectedMerchants = new List<Model.User_Merchant>
            {
                new Model.User_Merchant { Merchant_Id = 101, User_Id = testUserId, Time_Stamp = DateTime.UtcNow },
                new Model.User_Merchant { Merchant_Id = 102, User_Id = testUserId, Time_Stamp = DateTime.UtcNow }
            };

            _mockDataAccess
                .Setup(m => m.By_User_ID(testUserId))
                .ReturnsAsync(expectedMerchants);

            // Act
            var result = await _userMerchant.By_User_ID(testUserId);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(2), "The count of merchants should match the expected value");
            Assert.That(result[0].Merchant_Id, Is.EqualTo(101), "The first merchant ID should match");
            Assert.That(result[1].Merchant_Id, Is.EqualTo(102), "The second merchant ID should match");
        }

        [Test]
        public async Task Delete_ShouldReturnTrue_WhenDeletionSucceeds()
        {
            // Arrange
            int testMerchantId = 101;
            int testUserId = 1;
            int testUserStampId = 10;

            _mockDataAccess
                .Setup(m => m.Delete(testMerchantId, testUserId, testUserStampId))
                .ReturnsAsync(true);

            // Act
            var result = await _userMerchant.Delete(testMerchantId, testUserId, testUserStampId);

            // Assert
            Assert.That(result, Is.True, "Delete should return true when deletion succeeds");
        }

        [Test]
        public async Task Delete_ShouldReturnFalse_WhenDeletionFails()
        {
            // Arrange
            int testMerchantId = 101;
            int testUserId = 1;
            int testUserStampId = 10;

            _mockDataAccess
                .Setup(m => m.Delete(testMerchantId, testUserId, testUserStampId))
                .ReturnsAsync(false);

            // Act
            var result = await _userMerchant.Delete(testMerchantId, testUserId, testUserStampId);

            // Assert
            Assert.That(result, Is.False, "Delete should return false when deletion fails");
        }

        [Test]
        public async Task Save_ShouldReturnSavedUserMerchant()
        {
            // Arrange
            var userMerchantToSave = new Model.User_Merchant
            {
                Merchant_Id = 101,
                User_Id = 1,
                Time_Stamp = DateTime.UtcNow,
                User_Id_Stamp = 10
            };

            _mockDataAccess
                .Setup(m => m.Save(userMerchantToSave))
                .ReturnsAsync(userMerchantToSave);

            // Act
            var result = await _userMerchant.Save(userMerchantToSave);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Merchant_Id, Is.EqualTo(userMerchantToSave.Merchant_Id), "Merchant ID should match the expected value");
            Assert.That(result.User_Id, Is.EqualTo(userMerchantToSave.User_Id), "User ID should match the expected value");
        }

        [Test]
        public void Save_ShouldThrowException_WhenDataAccessFails()
        {
            // Arrange
            var userMerchantToSave = new Model.User_Merchant
            {
                Merchant_Id = 101,
                User_Id = 1,
                Time_Stamp = DateTime.UtcNow,
                User_Id_Stamp = 10
            };

            _mockDataAccess
                .Setup(m => m.Save(userMerchantToSave))
                .ThrowsAsync(new Exception("Data access error"));

            // Act & Assert
            Assert.ThrowsAsync<Exception>(
                async () => await _userMerchant.Save(userMerchantToSave),
                "Calling Save should throw an exception when the data access layer fails"
            );
        }
    }
}
