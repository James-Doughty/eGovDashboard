using BusinessObjectLayer.Invoice_Generator;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Model.Invoice_Generator;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjectLayer.Tests
{
    [ExcludeFromCodeCoverage]
    [TestFixture]
    public class EmailGenerationTests
    {
        private Mock<DataAccessLayer.IInvoice> _invoiceMock;
        private Mock<IReport> _reportMock;
        private Mock<IOptions<AppSettings>> _appSettingsMock;
        private Mock<ISmtpClient> _smtpClientMock;
        private Mock<DataAccessLayer.IConfiguration> _configMock;
        private Mock<DataAccessLayer.IInvoice_Email_Pending> _pendingMock;
        private Mock<DataAccessLayer.IInvoice_Group> _groupMock;
        private Mock<ILogger<EmailGeneration>> _loggerMock;

        private EmailGeneration _emailGeneration;

        [SetUp]
        public void Setup()
        {
            _invoiceMock = new Mock<DataAccessLayer.IInvoice>();
            _reportMock = new Mock<IReport>();
            _appSettingsMock = new Mock<IOptions<AppSettings>>();
            _smtpClientMock = new Mock<ISmtpClient>();
            _configMock = new Mock<DataAccessLayer.IConfiguration>();
            _pendingMock = new Mock<DataAccessLayer.IInvoice_Email_Pending>();
            _groupMock = new Mock<DataAccessLayer.IInvoice_Group>();
            _loggerMock = new Mock<ILogger<EmailGeneration>>();

            _appSettingsMock.Setup(x => x.Value).Returns(new AppSettings
            {
                Test_Mode = false,
                Test_Email_Destination = null
            });

            _emailGeneration = new EmailGeneration(
                _invoiceMock.Object,
                _reportMock.Object,
                _appSettingsMock.Object,
                _smtpClientMock.Object,
                _configMock.Object,
                _pendingMock.Object,
                _groupMock.Object,
                _loggerMock.Object
            );
        }

        [Test]
        public async Task EmailInvoices_WithValidData_SendsEmail()
        {
            // Arrange
            var invoiceId = 1;
            var invoiceNumber = "INV-001";
            var groupId = 10;
            var email = "test@example.com";

            var pendingItem = new Model.Invoice_Email_Pending
            {
                Id = 1,
                Invoice_Id = invoiceId,
                Subject = "Invoice Subject",
                Message = "Invoice Body"
            };

            _pendingMock.Setup(p => p.Pending()).ReturnsAsync(new List<Model.Invoice_Email_Pending> { pendingItem });
            _configMock.Setup(c => c.Service_Account()).ReturnsAsync(new Model.Configuration { Value = "123" });
            _configMock.Setup(c => c.Invoicing_From_Email_Address()).ReturnsAsync(new Model.Configuration { Value = "sender@example.com" });
            _configMock.Setup(c => c.Smtp_Server()).ReturnsAsync(new Model.Configuration { Value = "smtp.example.com" });

            _invoiceMock.Setup(i => i.By_Id(invoiceId)).ReturnsAsync(new Model.Invoice
            {
                Id = invoiceId,
                Invoice_Number = invoiceNumber,
                Invoice_Group_Id = groupId
            });

            _groupMock.Setup(g => g.By_Id(groupId)).ReturnsAsync(new Model.Invoice_Group
            {
                Id = groupId,
                Email_Address = email
            });

            _reportMock.Setup(r => r.Generate(invoiceNumber)).ReturnsAsync(Encoding.UTF8.GetBytes("PDF content"));

            _smtpClientMock.Setup(s => s.SendMailAsync(It.IsAny<MailMessage>())).Returns(Task.CompletedTask);

            // Act
            await _emailGeneration.Email_Invoices();

            // Assert
            _pendingMock.Verify(p => p.Save(It.Is<Model.Invoice_Email_Pending>(i => i.Sent == true)), Times.Once);
        }

        [Test]
        public async Task EmailInvoices_WithNullInvoice_DoesNotSend()
        {
            var pendingItem = new Model.Invoice_Email_Pending
            {
                Id = 2,
                Invoice_Id = 999,
                Subject = "Subject",
                Message = "Body"
            };

            _pendingMock.Setup(p => p.Pending()).ReturnsAsync(new List<Model.Invoice_Email_Pending> { pendingItem });
            _configMock.Setup(c => c.Service_Account()).ReturnsAsync(new Model.Configuration { Value = "123" });
            _configMock.Setup(c => c.Invoicing_From_Email_Address()).ReturnsAsync(new Model.Configuration { Value = "sender@example.com" });
            _configMock.Setup(c => c.Smtp_Server()).ReturnsAsync(new Model.Configuration { Value = "smtp.example.com" });

            _invoiceMock.Setup(i => i.By_Id(999)).ReturnsAsync((Model.Invoice)null);

            // Act
            await _emailGeneration.Email_Invoices();

            // Assert
            _pendingMock.Verify(p => p.Save(It.Is<Model.Invoice_Email_Pending>(i => i.Sent == false)), Times.Once);
        }

        [Test]
        public async Task SendEmailWithAttachment_InvalidEmail_ReturnsFalse()
        {
            var result = await _emailGeneration.SendTestEmail(
                recipientEmail: "invalid-email",
                subject: "Test",
                body: "Body",
                attachmentData: Encoding.UTF8.GetBytes("PDF"),
                attachmentFileName: "test.pdf",
                senderEmail: "sender@example.com",
                smtpServer: "smtp.example.com"
            );

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task SendEmailWithAttachment_EmptyAttachment_ReturnsFalse()
        {
            var result = await _emailGeneration.SendTestEmail(
                recipientEmail: "valid@example.com",
                subject: "Test",
                body: "Body",
                attachmentData: Array.Empty<byte>(),
                attachmentFileName: "test.pdf",
                senderEmail: "sender@example.com",
                smtpServer: "smtp.example.com"
            );

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task SendEmailWithAttachment_ValidInput_ReturnsTrue()
        {
            _smtpClientMock.Setup(s => s.SendMailAsync(It.IsAny<MailMessage>())).Returns(Task.CompletedTask);

            var result = await _emailGeneration.SendTestEmail(
                recipientEmail: "valid@example.com",
                subject: "Test",
                body: "Body",
                attachmentData: Encoding.UTF8.GetBytes("PDF"),
                attachmentFileName: "test.pdf",
                senderEmail: "sender@example.com",
                smtpServer: "smtp.example.com"
            );

            Assert.That(result, Is.True);
        }

        //[Test]
        //public async Task ProcessInvoiceAsync_WhenExceptionThrown_LogsError()
        //{
        //    // Arrange
        //    var invoiceId = 999;
        //    var pendingItem = new Model.Invoice_Email_Pending
        //    {
        //        Id = 42,
        //        Invoice_Id = invoiceId,
        //        Subject = "Test Subject",
        //        Message = "Test Message"
        //    };
        //    _pendingMock.Setup(p => p.Pending()).ReturnsAsync(new List<Model.Invoice_Email_Pending> { pendingItem });

        //    _invoiceMock
        //        .Setup(i => i.By_Id(invoiceId))
        //        .ThrowsAsync(new Exception("Simulated failure"));

        //    _configMock.Setup(c => c.Service_Account()).ReturnsAsync(new Model.Configuration { Value = "123" });
        //    _configMock.Setup(c => c.Invoicing_From_Email_Address()).ReturnsAsync(new Model.Configuration { Value = "sender@example.com" });
        //    _configMock.Setup(c => c.Smtp_Server()).ReturnsAsync(new Model.Configuration { Value = "smtp.example.com" });

        //    // Act
        //    await _emailGeneration.Email_Invoices();

        //    // Assert
        //    _loggerMock.Verify(
        //        x => x.Log(
        //            LogLevel.Error,
        //            It.IsAny<EventId>(),
        //            It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Error processing Invoice_Email_Pending ID")),
        //            It.Is<Exception>(ex => ex.Message == "Simulated failure"),
        //            It.IsAny<Func<It.IsAnyType, Exception, string>>()),
        //        Times.Once);
        //}

        [Test]
        public async Task SendEmailWithAttachment_WhenSendFails_LogsErrorAndReturnsFalse()
        {
            // Arrange
            var recipient = "valid@example.com";
            var sender = "sender@example.com";
            var subject = "Test Subject";
            var body = "Test Body";
            var attachment = Encoding.UTF8.GetBytes("PDF content");
            var fileName = "invoice.pdf";
            var smtpServer = "smtp.example.com";

            _smtpClientMock
                .Setup(s => s.SendMailAsync(It.IsAny<MailMessage>()))
                .ThrowsAsync(new SmtpException("Simulated SMTP failure"));

            // Act
            var result = await _emailGeneration.SendTestEmail(
                recipient, subject, body, attachment, fileName, sender, smtpServer
            );

            // Assert
            Assert.That(result, Is.False);

            _loggerMock.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Failed to send email")),
                    It.Is<Exception>(ex => ex.Message == "Simulated SMTP failure"),
                    It.IsAny<Func<It.IsAnyType, Exception, string>>()),
                Times.Once);
        }

    }

    // Extension method to expose private method for testing
    public static class EmailGenerationTestExtensions
    {
        public static Task<bool> SendTestEmail(this EmailGeneration instance,
            string recipientEmail, string subject, string body,
            byte[] attachmentData, string attachmentFileName,
            string senderEmail, string smtpServer)
        {
            return instance.GetType()
                .GetMethod("SendEmailWithAttachment", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                .Invoke(instance, new object[] { recipientEmail, subject, body, attachmentData, attachmentFileName, senderEmail, smtpServer }) as Task<bool>;
        }
    }

}
