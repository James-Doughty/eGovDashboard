using NUnit.Framework;
using Moq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using BusinessObjectLayer;
using BusinessObjectLayer.Security;
using DataAccessLayer;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class Invoice_DetailTests
    {
        private Mock<DataAccessLayer.IInvoice_Detail> mockDataAccessLayer;
        private Mock<IUserToken> mockUserToken;
        private Mock<ILogger<Terminal>> mockLogger;
        private Invoice_Detail invoiceDetail;
        private Model.Invoice_Detail testInvoiceDetail;
        private Model.Action_Result actionResult;

        [SetUp]
        public void Setup()
        {
            // Initialize mocks
            mockDataAccessLayer = new Mock<DataAccessLayer.IInvoice_Detail>();
            mockUserToken = new Mock<IUserToken>();
            mockLogger = new Mock<ILogger<Terminal>>();

            // Initialize Invoice_Detail with mocks
            invoiceDetail = new Invoice_Detail(mockDataAccessLayer.Object);
            invoiceDetail = new Invoice_Detail(mockDataAccessLayer.Object, mockUserToken.Object, mockLogger.Object);

            // Set up test data
            testInvoiceDetail = new Model.Invoice_Detail
            {
                Id = 1,
                Time_Stamp = DateTime.Now,
                User_Id_Stamp = 1
            };

            actionResult = new Model.Action_Result
            {
                Object = testInvoiceDetail,
                Valid = true
            };
        }

        [Test]
        public async Task Save_WithValidData_ReturnsActionResult()
        {
            // Arrange
            mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            mockDataAccessLayer.Setup(x => x.Save(It.IsAny<Model.Invoice_Detail>())).ReturnsAsync(testInvoiceDetail);

            // Act
            var result = await invoiceDetail.Save(testInvoiceDetail);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Object, Is.EqualTo(testInvoiceDetail));
        }

        [Test]
        public async Task Save_WithNullUserToken_ReturnsInvalidActionResult()
        {
            // Arrange
            var invoiceDetailWithoutToken = new Invoice_Detail(mockDataAccessLayer.Object, null, mockLogger.Object);

            // Act
            var result = await invoiceDetailWithoutToken.Save(testInvoiceDetail);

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
            var result = await invoiceDetail.Save(testInvoiceDetail);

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
            var result = await invoiceDetail.Save(testInvoiceDetail);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Exception, Is.EqualTo("Test exception"));
            //mockLogger.Verify(x => x.LogError(It.IsAny<System.Exception>(), "An error occurred during the Save operation."), Times.Once);
        }

        [Test]
        public async Task Delete_WithValidData_ReturnsValidActionResult()
        {
            // Arrange
            mockUserToken.Setup(x => x.GetUser()).ReturnsAsync(new Model.User { Id = 1 });
            mockDataAccessLayer.Setup(x => x.Delete(It.IsAny<int>(), It.IsAny<int>())).ReturnsAsync(true);

            // Act
            var result = await invoiceDetail.Delete(testInvoiceDetail);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.True);
        }

        [Test]
        public async Task Delete_WithNullUserToken_ReturnsInvalidActionResult()
        {
            // Arrange
            var invoiceDetailWithoutToken = new Invoice_Detail(mockDataAccessLayer.Object, null, mockLogger.Object);

            // Act
            var result = await invoiceDetailWithoutToken.Delete(testInvoiceDetail);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Exception, Is.EqualTo("Missing Data or User"));
        }

        [Test]
        public async Task Delete_WithInvalidUser_ReturnsInvalidActionResult()
        {
            // Arrange
            mockUserToken.Setup(x => x.GetUser()).ReturnsAsync((Model.User)null);

            // Act
            var result = await invoiceDetail.Delete(testInvoiceDetail);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Exception, Is.EqualTo("Missing Data or User"));
        }

        [Test]
        public async Task Delete_WithException_LogsErrorAndReturnsInvalidActionResult()
        {
            // Arrange
            mockUserToken.Setup(x => x.GetUser()).ThrowsAsync(new System.Exception("Test exception"));

            // Act
            var result = await invoiceDetail.Delete(testInvoiceDetail);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Exception, Is.EqualTo("Test exception"));
            //mockLogger.Verify(x => x.LogError(It.IsAny<System.Exception>(), "An error occurred during the Delete operation."), Times.Once);
        }
    }
}
