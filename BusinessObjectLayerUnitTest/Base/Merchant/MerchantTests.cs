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
    public class MerchantTests
    {
        private Mock<DataAccessLayer.IMerchant> _mockMerchantDataAccess;
        private Mock<IUserToken> _mockUserToken;
        private Mock<ILogger<Merchant>> _mockLogger;
        private Merchant _merchant;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock objects
            _mockMerchantDataAccess = new Mock<DataAccessLayer.IMerchant>();
            _mockUserToken = new Mock<IUserToken>();
            _mockLogger = new Mock<ILogger<Merchant>>();

            // Initialize the class under test with mocked dependencies
            _merchant = new Merchant(_mockMerchantDataAccess.Object);
            _merchant = new Merchant(_mockMerchantDataAccess.Object, _mockUserToken.Object, _mockLogger.Object);
        }

        [Test]
        public async Task Save_ShouldReturnValidActionResult_WhenUserTokenIsValid()
        {
            // Arrange
            var testMerchant = new Model.Merchant
            {
                Id = 1,
                Mid = "MID123",
                Merchant_Name = "Test Merchant"
            };
            var user = new Model.User { Id = 100 };

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            _mockMerchantDataAccess.Setup(m => m.Save(testMerchant)).ReturnsAsync(testMerchant);

            // Act
            var result = await _merchant.Save(testMerchant);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Valid, Is.True, "Result should be valid");
            Assert.That(result.Object, Is.EqualTo(testMerchant), "Result object should match the input merchant");
        }

        [Test]
        public async Task Save_ShouldReturnInValidActionResult_WhenSaveFails()
        {
            // Arrange
            var testMerchant = new Model.Merchant
            {
                Id = 1,
                Mid = "MID123",
                Merchant_Name = "Test Merchant"
            };
            var user = new Model.User { Id = 100 };

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            _mockMerchantDataAccess.Setup(m => m.Save(testMerchant)).ThrowsAsync(new Exception());

            // Act
            var result = await _merchant.Save(testMerchant);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Valid, Is.False, "Result should be valid");
        }

        [Test]
        public async Task Save_ShouldReturnInvalidActionResult_WhenUserTokenIsNull()
        {
            // Arrange
            var testMerchant = new Model.Merchant { Id = 1, Mid = "MID123", Merchant_Name = "Test Merchant" };

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync((Model.User)null);

            // Act
            var result = await _merchant.Save(testMerchant);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Valid, Is.False, "Result should be invalid");
            Assert.That(result.Exception, Is.EqualTo("User token is null."), "Exception message should indicate null user token");
        }

        [Test]
        public async Task By_User_Id_ShouldReturnExpectedResult_WhenUserTokenIsValid()
        {
            // Arrange
            var user = new Model.User { Id = 100 };
            var expectedMerchants = new List<Model.Merchant>
            {
                new Model.Merchant { Id = 1, Merchant_Name = "Merchant A" },
                new Model.Merchant { Id = 2, Merchant_Name = "Merchant B" }
            };

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            _mockMerchantDataAccess.Setup(m => m.By_User_Id(user.Id)).ReturnsAsync(expectedMerchants);

            // Act
            var result = await _merchant.By_User_Id();

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(expectedMerchants.Count), "Result count should match expected count");
            Assert.That(result, Is.EquivalentTo(expectedMerchants), "Result should match the expected list");
        }

        [Test]
        public async Task By_User_Id_ShouldReturnNull_WhenUserTokenIsNull()
        {
            // Arrange
            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync((Model.User)null);

            // Act
            var result = await _merchant.By_User_Id();

            // Assert
            Assert.That(result, Is.Null, "Result should be null when user token is invalid");
        }

        [Test]
        public async Task By_User_Id_ShouldReturnNull_WhenExceptionIsThrown()
        {
            // Arrange
            _mockUserToken.Setup(ut => ut.GetUser()).ThrowsAsync(new Exception());

            // Act
            var result = await _merchant.By_User_Id();

            // Assert
            Assert.That(result, Is.Null, "Result should be null when user token is invalid");
        }

        [Test]
        public async Task By_Id_ShouldReturnExpectedResult()
        {
            // Arrange
            int testId = 1;
            var expectedMerchant = new Model.Merchant { Id = testId, Merchant_Name = "Test Merchant" };

            _mockMerchantDataAccess.Setup(m => m.By_Id(testId)).ReturnsAsync(expectedMerchant);

            // Act
            var result = await _merchant.By_Id(testId);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result, Is.EqualTo(expectedMerchant), "Result should match the expected merchant");
        }

        [Test]
        public async Task By_MID_ShouldReturnExpectedResult()
        {
            // Arrange
            string testMid = "MID123";
            var expectedMerchant = new Model.Merchant { Id = 1, Mid = testMid, Merchant_Name = "Merchant A" };

            _mockMerchantDataAccess.Setup(m => m.By_MID(testMid)).ReturnsAsync(expectedMerchant);

            // Act
            var result = await _merchant.By_MID(testMid);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result, Is.EqualTo(expectedMerchant), "Result should match the expected list");
        }

        [Test]
        public async Task Delete_ShouldReturnTrue_WhenDeletionIsSuccessful()
        {
            // Arrange
            var user = new Model.User { Id = 100 };
            var expectedRoles = new List<Model.Role>
            {
                new Model.Role { Id = 1, role = "Admin", External_Account = false },
                new Model.Role { Id = 2, role = "User", External_Account = true }
            };

            _mockMerchantDataAccess.Setup(ut => ut.Delete(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(()=> true);
            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);

            string testMid = "MID123";
            var expectedMerchant = new Model.Merchant { Id = 1, Mid = testMid, Merchant_Name = "Merchant A" };

            // Act
            var result = await _merchant.Delete(expectedMerchant);

            // Assert
            Assert.That(result, Is.True, "Deletion should return true for successful deletion");
        }

        [Test]
        public async Task List_ShouldReturnExpectedResults()
        {
            // Arrange
            var expectedMerchants = new List<Model.Merchant>
            {
                new Model.Merchant { Id = 1, Merchant_Name = "Merchant A" },
                new Model.Merchant { Id = 2, Merchant_Name = "Merchant B" }
            };

            _mockMerchantDataAccess.Setup(m => m.List()).ReturnsAsync(expectedMerchants);

            // Act
            var result = await _merchant.List();

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(expectedMerchants.Count), "Result count should match expected count");
            Assert.That(result, Is.EquivalentTo(expectedMerchants), "Result should match the expected list");
        }
    }
}