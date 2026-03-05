using System;
using System.Threading.Tasks;
using Moq;
using NUnit.Framework;
using BusinessObjectLayer;
using Model;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class UserTests
    {
        private Mock<DataAccessLayer.IUser> _mockUserDataAccess;
        private User _user;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock object
            _mockUserDataAccess = new Mock<DataAccessLayer.IUser>();

            // Initialize the class under test with mocked dependencies
            _user = new User(_mockUserDataAccess.Object);
        }

        [Test]
        public async Task By_Email_ShouldReturnExpectedUser()
        {
            // Arrange
            string testEmail = "test@example.com";
            var expectedUser = new Model.User
            {
                Id = 1,
                Account_Configuration = "{\"account\":{\"failedAttempts\":3}}",
                Role_Id = 2,
                User_Status_Id = 1,
                Time_Stamp = DateTime.UtcNow
            };

            _mockUserDataAccess
                .Setup(m => m.By_Email(testEmail))
                .ReturnsAsync(expectedUser);

            // Act
            var result = await _user.By_Email(testEmail);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Id, Is.EqualTo(expectedUser.Id), "User ID should match the expected value");
            Assert.That(result.Role_Id, Is.EqualTo(expectedUser.Role_Id), "Role ID should match the expected value");
            Assert.That(result.ConfigurationSettings, Is.Not.Null, "ConfigurationSettings should be deserialized");
            Assert.That(result.ConfigurationSettings?.Account?.FailedAttempts, Is.EqualTo(3), "FailedAttempts should match the expected value");
        }

        [Test]
        public async Task By_Id_ShouldReturnExpectedUser()
        {
            // Arrange
            int testId = 1;
            var expectedUser = new Model.User
            {
                Id = testId,
                Account_Configuration = "{\"account\":{\"google\":{\"email\":\"google@example.com\"}}}"
            };

            _mockUserDataAccess
                .Setup(m => m.By_Id(testId))
                .ReturnsAsync(expectedUser);

            // Act
            var result = await _user.By_Id(testId);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Id, Is.EqualTo(expectedUser.Id), "User ID should match the expected value");
            Assert.That(result.ConfigurationSettings?.Account?.Google?.Email, Is.EqualTo("google@example.com"), "Google email should match the expected value");
        }

        [Test]
        public async Task Save_ShouldSerializeConfigurationSettingsAndReturnSavedUser()
        {
            // Arrange
            var userToSave = new Model.User
            {
                Id = 1,
                ConfigurationSettings = new Model.UserInstance.Configuration
                {
                    Account = new Model.UserInstance.Account
                    {
                        FailedAttempts = 5,
                        Google = new Model.UserInstance.Google { Email = "test@gmail.com" }
                    }
                }
            };

            _mockUserDataAccess
                .Setup(m => m.Save(userToSave))
                .ReturnsAsync(userToSave);

            // Act
            userToSave.Serialize(); // Ensure Account_Configuration is updated
            var result = await _user.Save(userToSave);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Account_Configuration, Is.Not.Null.And.Contains("failedAttempts"), "Account_Configuration should be serialized with failedAttempts");
            Assert.That(result.Account_Configuration, Contains.Substring("test@gmail.com"), "Account_Configuration should include the Google email");
        }

        [Test]
        public async Task Save_ShouldReturnUpdatedUser()
        {
            // Arrange
            var userToSave = new Model.User
            {
                Id = 1,
                Account_Configuration = "{\"account\":{\"failedAttempts\":3}}"
            };

            _mockUserDataAccess
                .Setup(m => m.Save(userToSave))
                .ReturnsAsync(userToSave);

            // Act
            var result = await _user.Save(userToSave);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Id, Is.EqualTo(userToSave.Id), "User ID should match the expected value");
        }

        [Test]
        public async Task Delete_ShouldReturnTrue_WhenDeletionSucceeds()
        {
            // Arrange
            int testUserId = 1;
            int testUserStampId = 10;

            _mockUserDataAccess
                .Setup(m => m.Delete(testUserId, testUserStampId))
                .ReturnsAsync(true);

            // Act
            var result = await _user.Delete(testUserId, testUserStampId);

            // Assert
            Assert.That(result, Is.True, "Delete should return true when deletion succeeds");
        }

        [Test]
        public void Save_ShouldThrowException_WhenDataAccessFails()
        {
            // Arrange
            var userToSave = new Model.User { Id = 1, Account_Configuration = "{}" };

            _mockUserDataAccess
                .Setup(m => m.Save(userToSave))
                .ThrowsAsync(new Exception("Data access error"));

            // Act & Assert
            Assert.ThrowsAsync<Exception>(
                async () => await _user.Save(userToSave),
                "Calling Save should throw an exception when the data access layer fails"
            );
        }
    }
}
