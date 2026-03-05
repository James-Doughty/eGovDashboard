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
    public class Iotp_BrandTests
    {
        private Mock<DataAccessLayer.IIotp_Brand> _mockIotpBrandDataAccess;
        private Mock<IUserToken> _mockUserToken;
        private Mock<ILogger<Merchant>> _mockLogger;
        private Iotp_Brand _iotpBrand;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock objects
            _mockIotpBrandDataAccess = new Mock<DataAccessLayer.IIotp_Brand>();
            _mockUserToken = new Mock<IUserToken>();
            _mockLogger = new Mock<ILogger<Merchant>>();

            // Initialize the class under test with mocked dependencies
            _iotpBrand = new Iotp_Brand(_mockIotpBrandDataAccess.Object);
            _iotpBrand = new Iotp_Brand(_mockIotpBrandDataAccess.Object, _mockUserToken.Object, _mockLogger.Object);
        }

        [Test]
        public async Task Save_ShouldReturnValidActionResult_WhenUserTokenIsValid()
        {
            // Arrange
            var testBrand = new Model.Iotp_Brand
            {
                Id = 1,
                Description = "Test Brand"
            };
            var user = new Model.User { Id = 100 };

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            _mockIotpBrandDataAccess.Setup(m => m.Save(testBrand)).ReturnsAsync(testBrand);

            // Act
            var result = await _iotpBrand.Save(testBrand);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Valid, Is.True, "Result should be valid");
            Assert.That(result.Object, Is.EqualTo(testBrand), "Result object should match the input brand");
        }

        [Test]
        public async Task Save_ShouldReturnInvalidActionResult_WhenUserTokenIsNull()
        {
            // Arrange
            var testBrand = new Model.Iotp_Brand { Id = 1, Description = "Test Brand" };

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync((Model.User)null);

            // Act
            var result = await _iotpBrand.Save(testBrand);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Valid, Is.False, "Result should be invalid");
            Assert.That(result.Exception, Is.EqualTo("User token is null."), "Exception message should indicate null user token");
        }

        [Test]
        public async Task Save_ShouldLogError_WhenExceptionOccurs()
        {
            // Arrange
            var testBrand = new Model.Iotp_Brand { Id = 1, Description = "Test Brand" };
            var user = new Model.User { Id = 100 };

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);

            _mockIotpBrandDataAccess.Setup(m => m.Save(testBrand)).ThrowsAsync(new Exception("Test Exception"));

            // Act & Assert
            await _iotpBrand.Save(testBrand);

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
        public async Task By_Id_ShouldReturnExpectedResult()
        {
            // Arrange
            int testId = 1;
            var expectedBrand = new Model.Iotp_Brand { Id = testId, Description = "Test Brand" };

            _mockIotpBrandDataAccess.Setup(m => m.By_Id(testId)).ReturnsAsync(expectedBrand);

            // Act
            var result = await _iotpBrand.By_Id(testId);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result, Is.EqualTo(expectedBrand), "Result should match the expected brand");
        }

        [Test]
        public async Task Delete_ShouldReturnTrue_WhenDeletionIsSuccessful()
        {
            // Arrange
            int testId = 1;
            int testUserId = 100;

            _mockIotpBrandDataAccess.Setup(m => m.Delete(testId, testUserId)).ReturnsAsync(true);

            // Act
            var result = await _iotpBrand.Delete(testId, testUserId);

            // Assert
            Assert.That(result, Is.True, "Deletion should return true for successful deletion");
        }

        [Test]
        public async Task List_ShouldReturnExpectedResults()
        {
            // Arrange
            var expectedBrands = new List<Model.Iotp_Brand>
            {
                new Model.Iotp_Brand { Id = 1, Description = "Brand A" },
                new Model.Iotp_Brand { Id = 2, Description = "Brand B" }
            };

            _mockIotpBrandDataAccess.Setup(m => m.List()).ReturnsAsync(expectedBrands);

            // Act
            var result = await _iotpBrand.List();

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(expectedBrands.Count), "Result count should match expected count");
            Assert.That(result, Is.EquivalentTo(expectedBrands), "Returned result should match the expected result");
        }
    }
}
