using System;
using System.Threading.Tasks;
using Moq;
using NUnit.Framework;
using BusinessObjectLayer;
using Model;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class Password_ExpirationTests
    {
        private Mock<DataAccessLayer.IPassword_Expiration> _mockPasswordExpirationDataAccess;
        private Password_Expiration _passwordExpiration;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock object
            _mockPasswordExpirationDataAccess = new Mock<DataAccessLayer.IPassword_Expiration>();

            // Initialize the class under test with mocked dependencies
            _passwordExpiration = new Password_Expiration(_mockPasswordExpirationDataAccess.Object);
        }

        [Test]
        public async Task Generate_ShouldReturnExpectedResult()
        {
            // Arrange
            var expectedExpirationDate = DateTime.UtcNow.AddDays(30);
            var expectedPasswordExpiration = new Model.Password_Expiration
            {
                Expiration = expectedExpirationDate
            };

            _mockPasswordExpirationDataAccess
                .Setup(m => m.Generate())
                .ReturnsAsync(expectedPasswordExpiration);

            // Act
            var result = await _passwordExpiration.Generate();

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Expiration, Is.EqualTo(expectedExpirationDate).Within(TimeSpan.FromSeconds(1)),
                "Result expiration date should match the expected expiration date");
        }

        [Test]
        public void Generate_ShouldThrowException_WhenDataAccessFails()
        {
            // Arrange
            _mockPasswordExpirationDataAccess
                .Setup(m => m.Generate())
                .ThrowsAsync(new Exception("Data access error"));

            // Act & Assert
            Assert.ThrowsAsync<Exception>(
                async () => await _passwordExpiration.Generate(),
                "Calling Generate should throw an exception when the data access layer fails"
            );
        }
    }
}
