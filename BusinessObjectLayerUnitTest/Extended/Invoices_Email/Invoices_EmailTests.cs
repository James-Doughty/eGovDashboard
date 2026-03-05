using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Moq;
using NUnit.Framework;
using Microsoft.Extensions.Logging;
using BusinessObjectLayer;
using BusinessObjectLayer.Security;
using Model;
using DataAccessLayer;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class Invoices_EmailTests
    {
        private Mock<DataAccessLayer.IInvoices_Email> _mockInvoicesEmailDataAccess;
        private Mock<IUserToken> _mockUserToken;
        private Mock<ILogger<Invoices_Email>> _mockLogger;
        private Mock<IInvoice_Email_Pending> _mockInvoiceEmailPending;
        private Invoices_Email _invoicesEmail;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock objects
            _mockInvoicesEmailDataAccess = new Mock<DataAccessLayer.IInvoices_Email>();
            _mockUserToken = new Mock<IUserToken>();
            _mockLogger = new Mock<ILogger<Invoices_Email>>();
            _mockInvoiceEmailPending = new Mock<IInvoice_Email_Pending>();

            // Initialize the class under test with mocked dependencies
            _invoicesEmail = new Invoices_Email(
                _mockInvoicesEmailDataAccess.Object
            );
            _invoicesEmail = new Invoices_Email(
                _mockInvoicesEmailDataAccess.Object,
                _mockUserToken.Object,
                _mockLogger.Object,
                _mockInvoiceEmailPending.Object
            );
        }

        [Test]
        public async Task Save_ShouldUpdateInvoicesEmails_AndCallInvoiceEmailPendingSave()
        {
            // Arrange
            var user = new Model.User { Id = 1 };
            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);

            var invoicesEmails = new List<Model.Invoices_Email>
            {
                new Model.Invoices_Email { Id = 1, Send = true, Message = "Test Message 1", Subject = "Test Subject 1" },
                new Model.Invoices_Email { Id = 2, Send = false, Message = "Test Message 2", Subject = "Test Subject 2" }
            };

            // Act
            var result = await _invoicesEmail.Save(invoicesEmails);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result[0].Send, Is.False, "First invoice should have Send set to false after saving");
            Assert.That(result[1].Send, Is.False, "Second invoice should retain its initial Send value");

            _mockInvoiceEmailPending.Verify(
                i => i.Save(It.IsAny<Model.Invoice_Email_Pending>()),
                Times.Once,
                "Invoice_Email_Pending.Save should be called once for invoices with Send = true"
            );
        }

        [Test]
        public async Task Save_ShouldLogError_WhenExceptionOccurs()
        {
            // Arrange
            var user = new Model.User { Id = 1 };
            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
            var invoicesEmails = new List<Model.Invoices_Email>
            {
                new Model.Invoices_Email { Id = 1, Send = true, Message = "Test Message", Subject = "Test Subject" }
            };

            _mockInvoiceEmailPending
                .Setup(i => i.Save(It.IsAny<Model.Invoice_Email_Pending>()))
                .ThrowsAsync(new Exception("Test Exception"));

            // Act & Assert
            Assert.ThrowsAsync<Exception>(
                async () => await _invoicesEmail.Save(invoicesEmails),
                "An exception should be thrown when Invoice_Email_Pending.Save fails"
            );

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
        public async Task By_Year_Month_ShouldReturnExpectedResults()
        {
            // Arrange
            int? testYear = 2023;
            int? testMonth = 10;

            var expectedResult = new List<Model.Invoices_Email>
            {
                new Model.Invoices_Email { Id = 1, Invoice_Number = "INV123", Name = "John Doe" },
                new Model.Invoices_Email { Id = 2, Invoice_Number = "INV124", Name = "Jane Smith" }
            };

            _mockInvoicesEmailDataAccess
                .Setup(m => m.By_Year_Month(It.IsAny<int?>(), It.IsAny<int?>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _invoicesEmail.By_Year_Month(testYear, testMonth);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(expectedResult.Count), "Result count should match expected count");
            Assert.That(result, Is.EquivalentTo(expectedResult).Using(new InvoicesEmailComparer()), "Returned result should match the expected result");
        }
    }

    // Custom equality comparer for Model.Invoices_Email
    public class InvoicesEmailComparer : IEqualityComparer<Model.Invoices_Email>
    {
        public bool Equals(Model.Invoices_Email x, Model.Invoices_Email y)
        {
            if (x == null || y == null) return false;

            return x.Id == y.Id &&
                   x.Invoice_Number == y.Invoice_Number &&
                   x.Name == y.Name &&
                   x.Subject == y.Subject &&
                   x.Message == y.Message &&
                   x.Email_Address == y.Email_Address &&
                   x.Send == y.Send;
        }

        public int GetHashCode(Model.Invoices_Email obj)
        {
            return obj.Id.GetHashCode();
        }
    }
}
