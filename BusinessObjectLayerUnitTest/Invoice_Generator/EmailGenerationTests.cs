using BusinessObjectLayer.Invoice_Generator;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Model;
using Moq;
using NSubstitute;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Threading.Tasks;

namespace BusinessObjectLayerUnitTest.Invoice_Generator
{
    [TestFixture]
    public class EmailGenerationTests
    {
        private Mock<DataAccessLayer.IInvoice> _mockInvoice;
        private Mock<IReport> _mockReport;
        private Mock<IOptions<Model.Invoice_Generator.AppSettings>> _mockAppSettings;
        private Mock<BusinessObjectLayer.ISmtpClient> _mockSmtpClient;
        private Mock<DataAccessLayer.IConfiguration> _mockConfiguration;
        private Mock<DataAccessLayer.IInvoice_Email_Pending> _mockInvoiceEmailPending;
        private Mock<DataAccessLayer.IInvoice_Group> _mockInvoiceGroup;
        private Mock<ILogger<EmailGeneration>> _mockLogger;
        private EmailGeneration _sut;

        [SetUp]
        public void SetUp()
        {
            _mockInvoice = new Mock<DataAccessLayer.IInvoice>();
            _mockReport = new Mock<IReport>();
            _mockAppSettings = new Mock<IOptions<Model.Invoice_Generator.AppSettings>>();
            _mockSmtpClient = new Mock<BusinessObjectLayer.ISmtpClient>();
            _mockConfiguration = new Mock<DataAccessLayer.IConfiguration>();
            _mockInvoiceEmailPending = new Mock<DataAccessLayer.IInvoice_Email_Pending>();
            _mockInvoiceGroup = new Mock<DataAccessLayer.IInvoice_Group>();
            _mockLogger = new Mock<ILogger<EmailGeneration>>();

            var appSettings = new Model.Invoice_Generator.AppSettings
            {
                Test_Mode = false,
                Test_Email_Destination = null
            };
            _mockAppSettings.Setup(x => x.Value).Returns(appSettings);

            _sut = new EmailGeneration(
                _mockInvoice.Object,
                _mockReport.Object,
                _mockAppSettings.Object,
                _mockSmtpClient.Object,
                _mockConfiguration.Object,
                _mockInvoiceEmailPending.Object,
                _mockInvoiceGroup.Object,
                _mockLogger.Object
            );
        }

        [Test]
        public async Task Email_Invoices_SendsEmail_ForValidPendingInvoice()
        {
            // Arrange
            var pendingList = new List<Model.Invoice_Email_Pending>
            {
                new Model.Invoice_Email_Pending
                {
                    Id = 1,
                    Invoice_Id = 100,
                    Subject = "Test Subject",
                    Message = "Test Body"
                }
            };
            var invoice = new Model.Invoice
            {
                Id = 100,
                Invoice_Number = "INV-001",
                Invoice_Group_Id = 10
            };
            var invoiceGroup = new Model.Invoice_Group
            {
                Id = 10,
                Email_Address = "recipient@example.com"
            };
            var pdfBytes = new byte[] { 1, 2, 3 };

            _mockInvoiceEmailPending.Setup(x => x.Pending()).ReturnsAsync(pendingList);
            _mockConfiguration.Setup(x => x.Service_Account()).ReturnsAsync(new Model.Configuration { Value = "42" });
            _mockConfiguration.Setup(x => x.Invoicing_From_Email_Address()).ReturnsAsync(new Model.Configuration { Value = "sender@example.com" });
            _mockConfiguration.Setup(x => x.Smtp_Server()).ReturnsAsync(new Model.Configuration { Value = "smtp.example.com" });
            _mockInvoice.Setup(x => x.By_Id(100)).ReturnsAsync(invoice);
            _mockInvoiceGroup.Setup(x => x.By_Id(10)).ReturnsAsync(invoiceGroup);
            _mockReport.Setup(x => x.Generate("INV-001")).ReturnsAsync(pdfBytes);
            _mockSmtpClient.Setup(x => x.SendMailAsync(It.IsAny<MailMessage>())).Returns(Task.CompletedTask);
            _mockInvoiceEmailPending.Setup(repo => repo.Save(It.IsAny<Model.Invoice_Email_Pending>())).Verifiable();

            // Act
            await _sut.Email_Invoices();

            // Assert
            _mockSmtpClient.Verify(x => x.SendMailAsync(It.IsAny<MailMessage>()), Times.Once);
            _mockInvoiceEmailPending.Verify(x => x.Save(It.Is<Model.Invoice_Email_Pending>(i => (bool)i.Sent)), Times.Once);
        }

        [Test]
        public async Task Email_Invoices_DoesNotSendEmail_WhenInvoiceNotFound()
        {
            // Arrange
            var pendingList = new List<Model.Invoice_Email_Pending>
            {
                new Model.Invoice_Email_Pending { Id = 1, Invoice_Id = 100, Subject = "Test", Message = "Test" }
            };
            _mockInvoiceEmailPending.Setup(x => x.Pending()).ReturnsAsync(pendingList);
            _mockConfiguration.Setup(x => x.Service_Account()).ReturnsAsync(new Model.Configuration { Value = "42" });
            _mockConfiguration.Setup(x => x.Invoicing_From_Email_Address()).ReturnsAsync(new Model.Configuration { Value = "sender@example.com" });
            _mockConfiguration.Setup(x => x.Smtp_Server()).ReturnsAsync(new Model.Configuration { Value = "smtp.example.com" });
            _mockInvoice.Setup(x => x.By_Id(100)).ReturnsAsync((Model.Invoice)null);
            _mockInvoiceEmailPending.Setup(repo => repo.Save(It.IsAny<Model.Invoice_Email_Pending>())).Verifiable();

            // Act
            await _sut.Email_Invoices();

            // Assert
            _mockSmtpClient.Verify(x => x.SendMailAsync(It.IsAny<MailMessage>()), Times.Never);
            _mockInvoiceEmailPending.Verify(x => x.Save(It.Is<Model.Invoice_Email_Pending>(i => !(bool)i.Sent)), Times.Once);
        }

        [Test]
        public async Task Email_Invoices_DoesNotSendEmail_WhenInvoiceGroupNotFound()
        {
            // Arrange
            var pendingList = new List<Model.Invoice_Email_Pending>
            {
                new Model.Invoice_Email_Pending { Id = 1, Invoice_Id = 100, Subject = "Test", Message = "Test" }
            };
            var invoice = new Model.Invoice
            {
                Id = 100,
                Invoice_Number = "INV-001",
                Invoice_Group_Id = 10
            };
            _mockInvoiceEmailPending.Setup(x => x.Pending()).ReturnsAsync(pendingList);
            _mockConfiguration.Setup(x => x.Service_Account()).ReturnsAsync(new Model.Configuration { Value = "42" });
            _mockConfiguration.Setup(x => x.Invoicing_From_Email_Address()).ReturnsAsync(new Model.Configuration { Value = "sender@example.com" });
            _mockConfiguration.Setup(x => x.Smtp_Server()).ReturnsAsync(new Model.Configuration { Value = "smtp.example.com" });
            _mockInvoice.Setup(x => x.By_Id(100)).ReturnsAsync(invoice);
            _mockInvoiceGroup.Setup(x => x.By_Id(10)).ReturnsAsync((Model.Invoice_Group)null);
            _mockInvoiceEmailPending.Setup(repo => repo.Save(It.IsAny<Model.Invoice_Email_Pending>())).Verifiable();

            // Act
            await _sut.Email_Invoices();

            // Assert
            _mockSmtpClient.Verify(x => x.SendMailAsync(It.IsAny<MailMessage>()), Times.Never);
            _mockInvoiceEmailPending.Verify(x => x.Save(It.Is<Model.Invoice_Email_Pending>(i => !(bool)i.Sent)), Times.Once);
        }

        [Test]
        public async Task Email_Invoices_DoesNotSendEmail_WhenMissingEmailAddress()
        {
            // Arrange
            var pendingList = new List<Model.Invoice_Email_Pending>
            {
                new Model.Invoice_Email_Pending { Id = 1, Invoice_Id = 100, Subject = "Test", Message = "Test" }
            };
            var invoice = new Model.Invoice
            {
                Id = 100,
                Invoice_Number = "INV-001",
                Invoice_Group_Id = 10
            };
            var invoiceGroup = new Model.Invoice_Group
            {
                Id = 10,
                Email_Address = null // Missing email address
            };
            _mockInvoiceEmailPending.Setup(x => x.Pending()).ReturnsAsync(pendingList);
            _mockConfiguration.Setup(x => x.Service_Account()).ReturnsAsync(new Model.Configuration { Value = "42" });
            _mockConfiguration.Setup(x => x.Invoicing_From_Email_Address()).ReturnsAsync(new Model.Configuration { Value = "sender@example.com" });
            _mockConfiguration.Setup(x => x.Smtp_Server()).ReturnsAsync(new Model.Configuration { Value = "smtp.example.com" });
            _mockInvoice.Setup(x => x.By_Id(100)).ReturnsAsync(invoice);
            _mockInvoiceGroup.Setup(x => x.By_Id(10)).ReturnsAsync(invoiceGroup);
            _mockInvoiceEmailPending.Setup(repo => repo.Save(It.IsAny<Model.Invoice_Email_Pending>())).Verifiable();

            // Act
            await _sut.Email_Invoices();

            // Assert
            _mockSmtpClient.Verify(x => x.SendMailAsync(It.IsAny<MailMessage>()), Times.Never);
            _mockInvoiceEmailPending.Verify(x => x.Save(It.Is<Model.Invoice_Email_Pending>(i => !(bool)i.Sent)), Times.Once);
        }

        [Test]
        public async Task Email_Invoices_DoesNotSendEmail_WhenPdfGenerationFails()
        {
            // Arrange
            var pendingList = new List<Model.Invoice_Email_Pending>
            {
                new Model.Invoice_Email_Pending { Id = 1, Invoice_Id = 100, Subject = "Test", Message = "Test" }
            };
            var invoice = new Model.Invoice
            {
                Id = 100,
                Invoice_Number = "INV-001",
                Invoice_Group_Id = 10
            };
            var invoiceGroup = new Model.Invoice_Group
            {
                Id = 10,
                Email_Address = "recipient@example.com"
            };
            _mockInvoiceEmailPending.Setup(x => x.Pending()).ReturnsAsync(pendingList);
            _mockConfiguration.Setup(x => x.Service_Account()).ReturnsAsync(new Model.Configuration { Value = "42" });
            _mockConfiguration.Setup(x => x.Invoicing_From_Email_Address()).ReturnsAsync(new Model.Configuration { Value = "sender@example.com" });
            _mockConfiguration.Setup(x => x.Smtp_Server()).ReturnsAsync(new Model.Configuration { Value = "smtp.example.com" });
            _mockInvoice.Setup(x => x.By_Id(100)).ReturnsAsync(invoice);
            _mockInvoiceGroup.Setup(x => x.By_Id(10)).ReturnsAsync(invoiceGroup);
            _mockReport.Setup(x => x.Generate("INV-001")).ReturnsAsync((byte[]?)null);
            _mockInvoiceEmailPending.Setup(repo => repo.Save(It.IsAny<Model.Invoice_Email_Pending>())).Verifiable();

            // Act
            await _sut.Email_Invoices();

            // Assert
            _mockSmtpClient.Verify(x => x.SendMailAsync(It.IsAny<MailMessage>()), Times.Never);
            _mockInvoiceEmailPending.Verify(x => x.Save(It.Is<Model.Invoice_Email_Pending>(i => !(bool)i.Sent)), Times.Once);
        }

        [Test]
        public async Task Email_Invoices_UsesTestModeEmail_WhenTestModeIsEnabled()
        {
            // Arrange
            var pendingList = new List<Model.Invoice_Email_Pending>
            {
                new Model.Invoice_Email_Pending
                {
                    Id = 1,
                    Invoice_Id = 100,
                    Subject = "Test Subject",
                    Message = "Test Body"
                }
            };
            var invoice = new Model.Invoice
            {
                Id = 100,
                Invoice_Number = "INV-001",
                Invoice_Group_Id = 10
            };
            var invoiceGroup = new Model.Invoice_Group
            {
                Id = 10,
                Email_Address = "recipient@example.com"
            };
            var pdfBytes = new byte[] { 1, 2, 3 };

            var appSettings = new Model.Invoice_Generator.AppSettings
            {
                Test_Mode = true,
                Test_Email_Destination = "test@example.com"
            };
            _mockAppSettings.Setup(x => x.Value).Returns(appSettings);

            _mockInvoiceEmailPending.Setup(x => x.Pending()).ReturnsAsync(pendingList);
            _mockConfiguration.Setup(x => x.Service_Account()).ReturnsAsync(new Model.Configuration { Value = "42" });
            _mockConfiguration.Setup(x => x.Invoicing_From_Email_Address()).ReturnsAsync(new Model.Configuration { Value = "sender@example.com" });
            _mockConfiguration.Setup(x => x.Smtp_Server()).ReturnsAsync(new Model.Configuration { Value = "smtp.example.com" });
            _mockInvoice.Setup(x => x.By_Id(100)).ReturnsAsync(invoice);
            _mockInvoiceGroup.Setup(x => x.By_Id(10)).ReturnsAsync(invoiceGroup);
            _mockReport.Setup(x => x.Generate("INV-001")).ReturnsAsync(pdfBytes);
            _mockSmtpClient.Setup(x => x.SendMailAsync(It.IsAny<MailMessage>())).Returns(Task.CompletedTask);
            _mockInvoiceEmailPending.Setup(repo => repo.Save(It.IsAny<Model.Invoice_Email_Pending>())).Verifiable();

            // Act
            await _sut.Email_Invoices();

            // Assert
            _mockSmtpClient.Verify(x => x.SendMailAsync(It.Is<MailMessage>(m => m.To[0].Address == "test@example.com")), Times.Once);
        }
    }
}


/*

using BusinessObjectLayer.Invoice_Generator;
using DataAccessLayer;
using Microsoft.Extensions.Options;
using Model.Invoice_Generator;
using Moq;
using NSubstitute;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Threading.Tasks;

[TestFixture]
public class EmailGenerationTests
{
    private Mock<IInvoice> _invoiceMock;
    private Mock<BusinessObjectLayer.Invoice_Generator.IReport> _reportMock;
    private Mock<IInvoice_Email_Pending> _invoiceEmailPendingMock;
    private Mock<IInvoice_Group> _invoiceGroupMock;
    private Mock<IConfiguration> _configurationMock;
    private Mock<IOptions<AppSettings>> _appSettingsMock;
    private Mock<BusinessObjectLayer.ISmtpClient> _smtpClientMock;

    private EmailGeneration _emailGeneration;

    [SetUp]
    public void Setup()
    {
        _invoiceMock = new Mock<IInvoice>();
        _reportMock = new Mock<BusinessObjectLayer.Invoice_Generator.IReport>();
        _invoiceEmailPendingMock = new Mock<IInvoice_Email_Pending>();
        _invoiceGroupMock = new Mock<IInvoice_Group>();
        _configurationMock = new Mock<IConfiguration>();
        _smtpClientMock = new Mock<BusinessObjectLayer.ISmtpClient>();
        _appSettingsMock = new Mock<IOptions<AppSettings>>();

        var appSettings = new AppSettings { Test_Mode = true, Test_Email_Destination = "test@example.com" };
        _appSettingsMock.Setup(ap => ap.Value).Returns(appSettings);

        _emailGeneration = new EmailGeneration(
            _invoiceMock.Object,
            _reportMock.Object,
            _appSettingsMock.Object,
            _smtpClientMock.Object,
            _configurationMock.Object,
            _invoiceEmailPendingMock.Object,
            _invoiceGroupMock.Object
        );
    }

    [Test]
    public async Task Email_Invoices_ShouldSendEmailsForPendingInvoices()
    {
        // Arrange
        var pendingInvoices = new List<Model.Invoice_Email_Pending>
        {
            new Model.Invoice_Email_Pending { Invoice_Id = 1, Subject = "Test Subject", Message = "Test Message" }
        };

        var invoice = new Model.Invoice { Id = 1, Invoice_Number = "INV123", Invoice_Group_Id = 2 };
        var invoiceGroup = new Model.Invoice_Group { Email_Address = "customer@example.com" };
        var pdfData = new byte[] { 1, 2, 3 };

        _invoiceEmailPendingMock.Setup(repo => repo.Pending()).ReturnsAsync(pendingInvoices);
        _invoiceMock.Setup(repo => repo.By_Id(1)).ReturnsAsync(invoice);
        _invoiceGroupMock.Setup(repo => repo.By_Id(2)).ReturnsAsync(invoiceGroup);
        _reportMock.Setup(repo => repo.Generate("INV123")).ReturnsAsync(pdfData);
        _configurationMock.Setup(repo => repo.Service_Account()).ReturnsAsync(new Model.Configuration() { Id=1, Value="50" });
        _configurationMock.Setup(repo => repo.Invoicing_From_Email_Address()).ReturnsAsync(new Model.Configuration() { Id = 1, Value = "no-reply@wvsto.com" });
        _configurationMock.Setup(repo => repo.Smtp_Server()).ReturnsAsync(new Model.Configuration() { Id = 1, Value = "smtp.wvsto.com" });
        _invoiceEmailPendingMock.Setup(repo => repo.Save(It.IsAny<Model.Invoice_Email_Pending>())).Verifiable();
        _smtpClientMock.Setup(repo => repo.SendMailAsync(It.IsAny<System.Net.Mail.MailMessage>())).Verifiable();
        // Act
        await _emailGeneration.Email_Invoices();

        // Assert
        _invoiceEmailPendingMock.Verify(repo => repo.Save(It.IsAny<Model.Invoice_Email_Pending>()), Times.Once);
        _invoiceMock.Verify(repo => repo.By_Id(1), Times.Once);
        Assert.That(pendingInvoices[0].Sent, Is.True);
    }

    [Test]
    public async Task Email_Invoices_ShouldSendEmailsForPendingInvoicesNoFromAddress()
    {
        // Arrange
        var pendingInvoices = new List<Model.Invoice_Email_Pending>
        {
            new Model.Invoice_Email_Pending { Invoice_Id = 1, Subject = "Test Subject", Message = "Test Message" }
        };

        var invoice = new Model.Invoice { Id = 1, Invoice_Number = "INV123", Invoice_Group_Id = 2 };
        var invoiceGroup = new Model.Invoice_Group { Email_Address = "customer@example.com" };
        var pdfData = new byte[] { 1, 2, 3 };

        _invoiceEmailPendingMock.Setup(repo => repo.Pending()).ReturnsAsync(pendingInvoices);
        _invoiceMock.Setup(repo => repo.By_Id(1)).ReturnsAsync(invoice);
        _invoiceGroupMock.Setup(repo => repo.By_Id(2)).ReturnsAsync(invoiceGroup);
        _reportMock.Setup(repo => repo.Generate("INV123")).ReturnsAsync(pdfData);
        _configurationMock.Setup(repo => repo.Service_Account()).ReturnsAsync(new Model.Configuration() { Id = 1, Value = "50" });
        _configurationMock.Setup(repo => repo.Invoicing_From_Email_Address()).ReturnsAsync(new Model.Configuration() { Id = 1, Value = "no-reply@wvsto.com" });
        _configurationMock.Setup(repo => repo.Smtp_Server()).ReturnsAsync(new Model.Configuration() { Id = 1, Value = "smtp.wvsto.com" });
        _invoiceEmailPendingMock.Setup(repo => repo.Save(It.IsAny<Model.Invoice_Email_Pending>())).Verifiable();
        _smtpClientMock.Setup(repo => repo.SendMailAsync(It.IsAny<System.Net.Mail.MailMessage>())).Verifiable();
        // Act
        await _emailGeneration.Email_Invoices();

        // Assert
        _invoiceEmailPendingMock.Verify(repo => repo.Save(It.IsAny<Model.Invoice_Email_Pending>()), Times.Once);
        _invoiceMock.Verify(repo => repo.By_Id(1), Times.Once);
        Assert.That(pendingInvoices[0].Sent, Is.False);
    }
}


*/