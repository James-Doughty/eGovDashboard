using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using NUnit.Framework;
using Model;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class Invoice_Charge_TypeTests
    {
        private Mock<DataAccessLayer.IInvoice_Charge_Type> _mockInvoiceChargeTypeDataAccess;
        private Invoice_Charge_Type _invoiceChargeType;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock object
            _mockInvoiceChargeTypeDataAccess = new Mock<DataAccessLayer.IInvoice_Charge_Type>();

            // Initialize the class under test with the mocked dependency
            _invoiceChargeType = new Invoice_Charge_Type(_mockInvoiceChargeTypeDataAccess.Object);
        }

        [Test]
        public async Task List_ShouldReturnExpectedResults()
        {
            // Arrange
            var expectedResult = new List<Model.Invoice_Charge_Type>
            {
                new Model.Invoice_Charge_Type { Id = 1, Description = "Flat Rate" },
                new Model.Invoice_Charge_Type { Id = 2, Description = "Percentage" }
            };

            _mockInvoiceChargeTypeDataAccess
                .Setup(m => m.List())
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _invoiceChargeType.List();

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(expectedResult.Count), "Result count should match expected count");
            Assert.That(result, Is.EquivalentTo(expectedResult).Using(new InvoiceChargeTypeComparer()), "Returned result should match the expected result");
        }

        [Test]
        public async Task List_ShouldHandleEmptyResults()
        {
            // Arrange
            _mockInvoiceChargeTypeDataAccess
                .Setup(m => m.List())
                .ReturnsAsync(new List<Model.Invoice_Charge_Type>());

            // Act
            var result = await _invoiceChargeType.List();

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(0), "Result should be an empty list");
        }

        [Test]
        public void List_ShouldThrowException_WhenDataAccessFails()
        {
            // Arrange
            _mockInvoiceChargeTypeDataAccess
                .Setup(m => m.List())
                .ThrowsAsync(new System.Exception("Data access error"));

            // Act & Assert
            Assert.ThrowsAsync<System.Exception>(
                async () => await _invoiceChargeType.List(),
                "Calling List should throw an exception when the data access layer fails"
            );
        }
    }

    // Custom equality comparer for Model.Invoice_Charge_Type
    public class InvoiceChargeTypeComparer : IEqualityComparer<Model.Invoice_Charge_Type>
    {
        public bool Equals(Model.Invoice_Charge_Type x, Model.Invoice_Charge_Type y)
        {
            if (x == null || y == null) return false;

            return x.Id == y.Id && x.Description == y.Description;
        }

        public int GetHashCode(Model.Invoice_Charge_Type obj)
        {
            return obj.Id.GetHashCode();
        }
    }
}
