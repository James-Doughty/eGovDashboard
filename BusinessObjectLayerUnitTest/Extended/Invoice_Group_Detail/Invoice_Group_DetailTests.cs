using NUnit.Framework;
using Moq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using BusinessObjectLayer;
using BusinessObjectLayer.Security;
using DataAccessLayer;
using System.Collections.Generic;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class Invoice_Group_DetailTests
    {
        private Mock<DataAccessLayer.IInvoice_Group_Detail> mockDataAccessLayer;
        private Mock<IUserToken> mockUserToken;
        private Mock<IInvoice_Group> mockInvoiceGroup;
        private Mock<IInvoice_Group_Terminal> mockInvoiceGroupTerminal;
        private Mock<ILogger<Invoice_Group_Detail>> mockLogger;
        private Invoice_Group_Detail invoiceGroupDetail;
        private Model.Invoice_Group_Detail testInvoiceGroupDetail;
        private Model.Invoice_Group testInvoiceGroup;
        private Model.Action_Result actionResult;

        [SetUp]
        public void Setup()
        {
            // Initialize mocks
            mockDataAccessLayer = new Mock<DataAccessLayer.IInvoice_Group_Detail>();
            mockUserToken = new Mock<IUserToken>();
            mockInvoiceGroup = new Mock<IInvoice_Group>();
            mockInvoiceGroupTerminal = new Mock<IInvoice_Group_Terminal>();
            mockLogger = new Mock<ILogger<Invoice_Group_Detail>>();

            // Initialize Invoice_Group_Detail with mocks
            invoiceGroupDetail = new Invoice_Group_Detail(mockDataAccessLayer.Object);
            invoiceGroupDetail = new Invoice_Group_Detail(mockDataAccessLayer.Object, mockUserToken.Object, mockInvoiceGroup.Object, mockInvoiceGroupTerminal.Object, mockLogger.Object);

            // Set up test data
            testInvoiceGroupDetail = new Model.Invoice_Group_Detail
            {
                Id = 1,
                Email_Address = "test@example.com",
                Group_Name = "Test Group",
                Terminals = new List<Model.Invoice_Group_Detail_Terminal>
                {
                    new Model.Invoice_Group_Detail_Terminal { Terminal_Id = 1 },
                    new Model.Invoice_Group_Detail_Terminal { Terminal_Id = 2 }
                }
            };

            testInvoiceGroup = new Model.Invoice_Group
            {
                Id = 1,
                Email_Address = "test@example.com",
                Group_Name = "Test Group"
            };

            actionResult = new Model.Action_Result
            {
                Object = testInvoiceGroupDetail,
                Valid = true
            };

            mockLogger.Setup(logger => logger.Log(
                It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((@object, @type) => true),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception?, string>>()
            ));

        }

        [Test]
        public async Task Save_WithValidData_ReturnsActionResult()
        {
            // Arrange
            var userId = new Model.User { Id = 1 };
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);
            mockInvoiceGroup.Setup(x => x.Save(It.IsAny<Model.Invoice_Group>())).ReturnsAsync(testInvoiceGroup);
            mockDataAccessLayer.Setup(x => x.By_Group_Id(It.IsAny<int?>())).ReturnsAsync(testInvoiceGroupDetail);
            mockInvoiceGroupTerminal.Setup(x => x.By_Invoice_Group_Id(It.IsAny<int?>())).ReturnsAsync(
                () => new List<Model.Invoice_Group_Terminal>
                {
                    new Model.Invoice_Group_Terminal { Terminal_Id = 1 },
                    new Model.Invoice_Group_Terminal { Terminal_Id = 10 }
                });
                
            // Act
            var result = await invoiceGroupDetail.Save(testInvoiceGroupDetail);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Object, Is.EqualTo(testInvoiceGroupDetail));
        }

        [Test]
        public async Task Save_WithNullUserToken_ReturnsInvalidActionResult()
        {
            // Arrange
            var invoiceGroupDetailWithoutToken = new Invoice_Group_Detail(mockDataAccessLayer.Object, null, mockInvoiceGroup.Object, mockInvoiceGroupTerminal.Object, mockLogger.Object);

            // Act
            var result = await invoiceGroupDetailWithoutToken.Save(testInvoiceGroupDetail);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Exception, Is.EqualTo("Missing Data or User"));
        }

        [Test]
        public async Task Save_WithInvalidUser_ReturnsInvalidActionResult()
        {
            // Arrange
            mockUserToken.Setup(x => x.GetUser()).ReturnsAsync((Model.User)null);

            // Act
            var result = await invoiceGroupDetail.Save(testInvoiceGroupDetail);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Exception, Is.EqualTo("Missing Data or User"));
        }

        [Test]
        public async Task Save_WithException_LogsErrorAndReturnsInvalidActionResult()
        {
            // Arrange
            mockUserToken.Setup(x => x.GetUser()).ThrowsAsync(new System.Exception("Test exception"));

            // Act
            var result = await invoiceGroupDetail.Save(testInvoiceGroupDetail);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Exception, Is.EqualTo("Test exception"));
            mockLogger.Verify(
                logger => logger.Log(
                    It.Is<LogLevel>(logLevel => logLevel == LogLevel.Error),
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((@object, @type) => true),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.AtLeastOnce);
        }

        [Test]
        public async Task By_Group_Id_WithValidId_ReturnsInvoiceGroupDetail()
        {
            // Arrange
            mockDataAccessLayer.Setup(x => x.By_Group_Id(It.IsAny<int?>())).ReturnsAsync(testInvoiceGroupDetail);

            // Act
            var result = await invoiceGroupDetail.By_Group_Id(1);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(1));
        }

        [Test]
        public async Task By_Group_Id_WithInvalidId_ReturnsNull()
        {
            // Arrange
            mockDataAccessLayer.Setup(x => x.By_Group_Id(It.IsAny<int?>())).ReturnsAsync((Model.Invoice_Group_Detail)null);

            // Act
            var result = await invoiceGroupDetail.By_Group_Id(99);

            // Assert
            Assert.That(result, Is.Null);
        }


        [Test]
        public async Task Save_WithTerminalException_LogsErrorAndReturnsInvalidActionResult()
        {
            // Arrange
            var userId = new Model.User { Id = 1 };
            mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);
            mockInvoiceGroup.Setup(x => x.Save(It.IsAny<Model.Invoice_Group>())).ReturnsAsync(testInvoiceGroup);
            mockDataAccessLayer.Setup(x => x.By_Group_Id(It.IsAny<int?>())).ReturnsAsync(testInvoiceGroupDetail);
            mockInvoiceGroupTerminal.Setup(x => x.By_Invoice_Group_Id(It.IsAny<int?>())).ThrowsAsync(new Exception());

            // Act
            var result = await invoiceGroupDetail.Save(testInvoiceGroupDetail);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.False);
            mockLogger.Verify(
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
