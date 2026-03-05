using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BusinessObjectLayer;
using BusinessObjectLayer.Security;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using MimeKit;
using Model;
using MailKit;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class EmailSenderTests
    {
        private Mock<DataAccessLayer.IConfiguration> _mockConfiguration;
        private Mock<MailKit.Net.Smtp.ISmtpClient> _mockSmtpClient;
        private Mock<DataAccessLayer.IApplication_Email_Sent> _mockApplicationEmailSent;
        private Mock<IUserToken> _mockUserToken;
        private Mock<ILogger<EmailSender>> _mockLogger;
        private EmailSender _emailSender;

        [SetUp]
        public void SetUp()
        {
            _mockConfiguration = new Mock<DataAccessLayer.IConfiguration>();
            _mockSmtpClient = new Mock<MailKit.Net.Smtp.ISmtpClient>();
            _mockApplicationEmailSent = new Mock<DataAccessLayer.IApplication_Email_Sent>();
            _mockUserToken = new Mock<IUserToken>();
            _mockLogger = new Mock<ILogger<EmailSender>>();
            _mockLogger.Setup(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((@object, @type) => true),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()
            ));

            _emailSender = new EmailSender(
                configuration: _mockConfiguration.Object,
                smtpClient: _mockSmtpClient.Object,
                applicationEmailSent: _mockApplicationEmailSent.Object,
                userToken: _mockUserToken.Object,
                logger: _mockLogger.Object
            );
        }

        [Test]
        public async Task SendEmail_Successful_ReturnsTrue()
        {
            // Arrange
            var emailConfiguration = new Model.EmailConfiguration
            {
                From = "test@example.com",
                SmtpServer = "smtp.example.com",
                Port = 587,
                Test = false
            };
            _mockConfiguration.Setup(c => c.Email())
                .ReturnsAsync(
                new Model.Configuration()
                {
                    Id = 1,
                    Name = "Email Configuration",
                    Value = Newtonsoft.Json.JsonConvert.SerializeObject(emailConfiguration)
                }
                );
            var userId = new Model.User { Id = 1 };
            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);

            var toAddresses = new List<Model.EmailAddress>
            {
                new Model.EmailAddress { Email = "recipient@example.com", Name = "Recipient" }
            };

            var ccAddresses = new List<Model.EmailAddress>
            {
                new Model.EmailAddress { Email = "recipient@example.com", Name = "Recipient" }
            };

            // Act
            var result = await _emailSender.SendEmail(to: toAddresses, subject: "Test Subject", body: "Test Body", cc: ccAddresses);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public async Task SendEmail_SuccessfulInTest_ReturnsTrue()
        {
            // Arrange
            var emailConfiguration = new Model.EmailConfiguration
            {
                From = "test@example.com",
                SmtpServer = "smtp.example.com",
                Port = 587,
                Test = true,
                TestDestination = "james.doughty@wvsto.com"
            };
            _mockConfiguration.Setup(c => c.Email())
                .ReturnsAsync(
                new Model.Configuration()
                {
                    Id = 1,
                    Name = "Email Configuration",
                    Value = Newtonsoft.Json.JsonConvert.SerializeObject(emailConfiguration)
                }
                );
            var userId = new Model.User { Id = 1 };
            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);

            var toAddresses = new List<Model.EmailAddress>
            {
                new Model.EmailAddress { Email = "recipient@example.com", Name = "Recipient" }
            };

            var ccAddresses = new List<Model.EmailAddress>
            {
                new Model.EmailAddress { Email = "recipient@example.com", Name = "Recipient" }
            };

            // Act
            var result = await _emailSender.SendEmail(to: toAddresses, subject: "Test Subject", body: "Test Body", cc: ccAddresses);

            // Assert
            Assert.That(result, Is.True);
        }



        [Test]
        public async Task SendEmail_SuccessfulInTestNoName_ReturnsTrue()
        {
            // Arrange
            var emailConfiguration = new Model.EmailConfiguration
            {
                From = "test@example.com",
                SmtpServer = "smtp.example.com",
                Port = 587,
                Test = true,
                TestDestination = "james.doughty@wvsto.com"
            };
            _mockConfiguration.Setup(c => c.Email())
                .ReturnsAsync(
                new Model.Configuration()
                {
                    Id = 1,
                    Name = "Email Configuration",
                    Value = Newtonsoft.Json.JsonConvert.SerializeObject(emailConfiguration)
                }
                );
            var userId = new Model.User { Id = 1 };
            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);

            var toAddresses = new List<Model.EmailAddress>
            {
                new Model.EmailAddress { Email = "recipient@example.com", Name = null }
            };

            var ccAddresses = new List<Model.EmailAddress>
            {
                new Model.EmailAddress { Email = "recipient@example.com", Name = null }
            };

            // Act
            var result = await _emailSender.SendEmail(to: toAddresses, subject: "Test Subject", body: "Test Body", cc: ccAddresses);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public async Task SendEmail_MissingConfiguration_ThrowsException()
        {
            // Arrange
            _mockConfiguration.Setup(c => c.Email())
                .ReturnsAsync(() => new Model.Configuration() { });

            var toAddresses = new List<Model.EmailAddress>
            {
                new Model.EmailAddress { Email = "recipient@example.com", Name = "Recipient" }
            };

            // Act & Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await _emailSender.SendEmail(to: toAddresses, subject: "Test Subject", body: "Test Body"));

            Assert.That(ex.Message, Is.EqualTo("Email not configured"));
        }

        [Test]
        public async Task SendEmail_EmailNotConfigured_ThrowsException()
        {
            // Arrange
            var emailConfiguration = new Model.EmailConfiguration
            {
                From = null,
                SmtpServer = "smtp.example.com",
                Port = 587,
                Test = false
            };
            _mockConfiguration.Setup(c => c.Email())
                .ReturnsAsync(
                new Model.Configuration()
                {
                    Id = 1,
                    Name = "Email Configuration",
                    Value = Newtonsoft.Json.JsonConvert.SerializeObject(emailConfiguration)
                }
                );

            var toAddresses = new List<Model.EmailAddress>
            {
                new Model.EmailAddress { Email = "recipient@example.com", Name = "Recipient" }
            };

            // Act & Assert
            var ex = Assert.ThrowsAsync<Exception>(async () => await _emailSender.SendEmail(to: toAddresses, subject: "Test Subject", body: "Test Body"));
            Assert.That(ex.Message, Is.EqualTo("Email not configured"));
        }

        [Test]
        public async Task SendEmail_ExceptionDuringSending_LogsErrorAndReturnsFalse()
        {
            // Arrange
            var emailConfiguration = new Model.EmailConfiguration
            {
                From = "test@example.com",
                SmtpServer = "smtp.example.com",
                Port = 587,
                Test = false
            };
            _mockConfiguration.Setup(c => c.Email())
                .ReturnsAsync(
                new Model.Configuration()
                {
                    Id = 1,
                    Name = "Email Configuration",
                    Value = Newtonsoft.Json.JsonConvert.SerializeObject(emailConfiguration)
                }
                );
            var userId = new Model.User { Id = 1 };
            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);
            _mockSmtpClient.Setup(s => s.SendAsync(It.IsAny<MimeMessage>(), It.IsAny<CancellationToken>(), It.IsAny<ITransferProgress>()))
                .ThrowsAsync(new Exception("SMTP error"));

            var toAddresses = new List<Model.EmailAddress>
            {
                new Model.EmailAddress { Email = "recipient@example.com", Name = "Recipient" }
            };

            // Act
            var ex = Assert.ThrowsAsync<Exception>(async () => await _emailSender.SendEmail(to: toAddresses, subject: "Test Subject", body: "Test Body"));

            // Act & Assert
            _mockLogger.Verify(
                logger => logger.Log(
                    It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((@object, @type) => true),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.AtLeastOnce);
        }
    }
}
