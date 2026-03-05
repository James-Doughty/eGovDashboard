using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using NUnit.Framework;
using BusinessObjectLayer;
using Model;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class Notification_TypeTests
    {
        private Mock<DataAccessLayer.INotification_Type> _mockNotificationTypeDataAccess;
        private Notification_Type _notificationType;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock object
            _mockNotificationTypeDataAccess = new Mock<DataAccessLayer.INotification_Type>();

            // Initialize the class under test with mocked dependencies
            _notificationType = new Notification_Type(_mockNotificationTypeDataAccess.Object);
        }

        [Test]
        public async Task List_ShouldReturnExpectedResults()
        {
            // Arrange
            var expectedNotificationTypes = new List<Model.Notification_Type>
            {
                new Model.Notification_Type { Id = 1, Type = "Email Notification" },
                new Model.Notification_Type { Id = 2, Type = "SMS Notification" }
            };

            _mockNotificationTypeDataAccess
                .Setup(m => m.List())
                .ReturnsAsync(expectedNotificationTypes);

            // Act
            var result = await _notificationType.List();

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(expectedNotificationTypes.Count), "Result count should match expected count");
            Assert.That(result, Is.EquivalentTo(expectedNotificationTypes), "Result should match the expected list");
        }

        [Test]
        public async Task List_ShouldHandleEmptyResults()
        {
            // Arrange
            _mockNotificationTypeDataAccess
                .Setup(m => m.List())
                .ReturnsAsync(new List<Model.Notification_Type>());

            // Act
            var result = await _notificationType.List();

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(0), "Result list should be empty");
        }

        [Test]
        public void List_ShouldThrowException_WhenDataAccessFails()
        {
            // Arrange
            _mockNotificationTypeDataAccess
                .Setup(m => m.List())
                .ThrowsAsync(new System.Exception("Data access error"));

            // Act & Assert
            Assert.ThrowsAsync<System.Exception>(
                async () => await _notificationType.List(),
                "Calling List should throw an exception when the data access layer fails"
            );
        }
    }
}
