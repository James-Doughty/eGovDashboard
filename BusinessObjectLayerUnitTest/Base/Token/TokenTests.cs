using System;
using System.Threading.Tasks;
using Moq;
using NUnit.Framework;
using BusinessObjectLayer;
using Model;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class TokenTests
    {
        private Mock<DataAccessLayer.IToken> _mockTokenDataAccess;
        private Token _token;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock object
            _mockTokenDataAccess = new Mock<DataAccessLayer.IToken>();

            // Initialize the class under test with mocked dependencies
            _token = new Token(_mockTokenDataAccess.Object);
        }

        [Test]
        public async Task Current_ShouldReturnExpectedToken()
        {
            // Arrange
            var expectedToken = new Model.Token
            {
                Id = 1,
                Key = "SampleTokenKey",
                Active = true,
                Time_Stamp = DateTime.UtcNow,
                Deactivated = null,
                Issuer = "SampleIssuer",
                Audience = "SampleAudience",
                Lifetime = 3600
            };

            _mockTokenDataAccess
                .Setup(m => m.Current())
                .ReturnsAsync(expectedToken);

            // Act
            var result = await _token.Current();

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Id, Is.EqualTo(expectedToken.Id), "Token ID should match the expected value");
            Assert.That(result.Key, Is.EqualTo(expectedToken.Key), "Token key should match the expected value");
            Assert.That(result.Active, Is.EqualTo(expectedToken.Active), "Token active status should match the expected value");
            Assert.That(result.Time_Stamp, Is.EqualTo(expectedToken.Time_Stamp), "Token timestamp should match the expected value");
            Assert.That(result.Deactivated, Is.EqualTo(expectedToken.Deactivated), "Token deactivation should match the expected value");
            Assert.That(result.Issuer, Is.EqualTo(expectedToken.Issuer), "Token issuer should match the expected value");
            Assert.That(result.Audience, Is.EqualTo(expectedToken.Audience), "Token audience should match the expected value");
            Assert.That(result.Lifetime, Is.EqualTo(expectedToken.Lifetime), "Token lifetime should match the expected value");
        }

        [Test]
        public async Task Current_ShouldReturnNull_WhenNoTokenExists()
        {
            // Arrange
            _mockTokenDataAccess
                .Setup(m => m.Current())
                .ReturnsAsync((Model.Token)null);

            // Act
            var result = await _token.Current();

            // Assert
            Assert.That(result, Is.Null, "Result should be null when no token exists");
        }

        [Test]
        public void Current_ShouldThrowException_WhenDataAccessFails()
        {
            // Arrange
            _mockTokenDataAccess
                .Setup(m => m.Current())
                .ThrowsAsync(new Exception("Data access error"));

            // Act & Assert
            Assert.ThrowsAsync<Exception>(
                async () => await _token.Current(),
                "Calling Current should throw an exception when the data access layer fails"
            );
        }
    }
}
