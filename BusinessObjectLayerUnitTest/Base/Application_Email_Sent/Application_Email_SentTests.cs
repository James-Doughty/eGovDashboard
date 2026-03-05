using Moq;
using NUnit.Framework;
using System;
using System.Threading.Tasks;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class Application_Email_SentTests
    {
        [Test]
        public async Task Save_ShouldCallUnderlyingSaveMethod_AndReturnSavedData()
        {
            // Arrange
            var mockDataAccessLayer = new Mock<DataAccessLayer.IApplication_Email_Sent>();

            // Input data for testing
            var inputEmailData = new Model.Application_Email_Sent
            {
                Id = null, // New email being sent
                From = "test@example.com",
                To = "recipient@example.com",
                Subject = "Test Subject",
                Message = "This is a test email message.",
                Time_Stamp = DateTime.UtcNow,
                User_Id_Stamp = 123
            };

            // Expected saved data returned by the mocked Save method
            var savedEmailData = new Model.Application_Email_Sent
            {
                Id = 1, // Simulate generated ID from database
                From = "test@example.com",
                To = "recipient@example.com",
                Subject = "Test Subject",
                Message = "This is a test email message.",
                Time_Stamp = inputEmailData.Time_Stamp, // Time_Stamp should remain unchanged
                User_Id_Stamp = 123
            };

            // Mock the Save method
            mockDataAccessLayer
                .Setup(x => x.Save(It.IsAny<Model.Application_Email_Sent>()))
                .ReturnsAsync(savedEmailData);

            var applicationEmailSent = new Application_Email_Sent(mockDataAccessLayer.Object);

            // Act
            var result = await applicationEmailSent.Save(inputEmailData);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null.");
            Assert.That(result.Id, Is.EqualTo(savedEmailData.Id), "The ID should match the saved data.");
            Assert.That(result.From, Is.EqualTo(savedEmailData.From), "The 'From' field should match.");
            Assert.That(result.To, Is.EqualTo(savedEmailData.To), "The 'To' field should match.");
            Assert.That(result.Subject, Is.EqualTo(savedEmailData.Subject), "The 'Subject' field should match.");
            Assert.That(result.Message, Is.EqualTo(savedEmailData.Message), "The 'Message' field should match.");
            Assert.That(result.Time_Stamp, Is.EqualTo(savedEmailData.Time_Stamp), "The 'Time_Stamp' should match.");
            Assert.That(result.User_Id_Stamp, Is.EqualTo(savedEmailData.User_Id_Stamp), "The 'User_Id_Stamp' should match.");

            // Verify the Save method was called with the correct input
            mockDataAccessLayer.Verify(x => x.Save(It.Is<Model.Application_Email_Sent>(
                data => data.From == inputEmailData.From &&
                        data.To == inputEmailData.To &&
                        data.Subject == inputEmailData.Subject &&
                        data.Message == inputEmailData.Message &&
                        data.User_Id_Stamp == inputEmailData.User_Id_Stamp
            )), Times.Once, "The Save method should be called once with the correct data.");
        }
    }
}
