using BusinessObjectLayer;
using Microsoft.Extensions.Options;
using Moq;
using NUnit.Framework;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class EmailSenderTests
    {
        private Mock<IOptions<Model.EmailConfiguration>> mockEmailConfiguration;
        private Mock<BusinessObjectLayer.ISmtpClient> mockSmtpClient;
        private EmailSender emailSender;

        [SetUp]
        public void Setup()
        {
            // Create mocks for IOptions<Model.EmailConfiguration> and ISmtpClient
            mockEmailConfiguration = new Mock<IOptions<Model.EmailConfiguration>>();
            mockSmtpClient = new Mock<BusinessObjectLayer.ISmtpClient>();

            // Inject the mocks into the EmailSender class
            //emailSender = new EmailSender(mockEmailConfiguration.Object, mockSmtpClient.Object, null);
        }

        [Test]
        public async Task SendEmail_ShouldReturnTrue_WhenEmailSentSuccessfully()
        {
            // Arrange
            string to = "recipient@example.com";
            string subject = "Test Subject";
            string body = "<p>This is a test email.</p>";

            // Setup the email configuration options for the mock
            var emailConfig = new Model.EmailConfiguration
            {
                SmtpServer = "smtp.example.com",
                Port = 587,
                UserName = "user@example.com",
                Password = "password",
                From = "user@example.com"
            };
            mockEmailConfiguration.Setup(m => m.Value).Returns(emailConfig);

            // Act
            var result = await emailSender.SendEmail(to, subject, body);

            // Assert
            Assert.IsTrue(result);
            mockSmtpClient.Verify(smtp => smtp.SendMailAsync(It.IsAny<MailMessage>()), Times.Once);
        }

        [Test]
        public async Task SendEmail_ShouldReturnFalse_WhenEmailSendingFails()
        {
            // Arrange
            string to = "recipient@example.com";
            string subject = "Test Subject";
            string body = "<p>This is a test email.</p>";

            // Setup the email configuration options for the mock
            var emailConfig = new Model.EmailConfiguration
            {
                SmtpServer = "smtp.example.com",
                Port = 587,
                UserName = "user@example.com",
                Password = "incorrect_password", // Set incorrect password to simulate sending failure
                From = "user@example.com"
            };
            mockEmailConfiguration.Setup(m => m.Value).Returns(emailConfig);

            // Set up the mockSmtpClient to throw an exception when SendMailAsync is called
            mockSmtpClient.Setup(smtp => smtp.SendMailAsync(It.IsAny<MailMessage>())).ThrowsAsync(new Exception());

            // Act
            var result = await emailSender.SendEmail(to, subject, body);

            // Assert
            Assert.IsFalse(result);
            mockSmtpClient.Verify(smtp => smtp.SendMailAsync(It.IsAny<MailMessage>()), Times.Once);
        }
    }
}
