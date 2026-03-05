using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using NUnit.Framework;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class InvoicesTests
    {
        private Mock<DataAccessLayer.IInvoices> _mockInvoicesDataAccess;
        private Invoices _invoices;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock object
            _mockInvoicesDataAccess = new Mock<DataAccessLayer.IInvoices>();

            // Initialize the class under test with the mocked dependency
            _invoices = new Invoices(_mockInvoicesDataAccess.Object);
        }

        [Test]
        public async Task By_Year_Month_ShouldReturnExpectedResults()
        {
            // Arrange
            int? testYear = 2023;
            int? testMonth = 10;

            var expectedResult = new List<Model.Invoices>
            {
                new Model.Invoices { Id = 1, Invoice_Number = "INV123", Name = "John Doe" },
                new Model.Invoices { Id = 2, Invoice_Number = "INV124", Name = "Jane Smith" }
            };

            _mockInvoicesDataAccess
                .Setup(m => m.By_Year_Month(It.IsAny<int?>(), It.IsAny<int?>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _invoices.By_Year_Month(testYear, testMonth);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(expectedResult.Count), "Result count should match expected count");
            Assert.That(result, Is.EquivalentTo(expectedResult).Using(new InvoicesComparer()), "Returned result should match the expected result");
        }

        [Test]
        public async Task By_Year_Month_ShouldHandleEmptyResults()
        {
            // Arrange
            int? testYear = 2023;
            int? testMonth = 12;

            _mockInvoicesDataAccess
                .Setup(m => m.By_Year_Month(testYear, testMonth))
                .ReturnsAsync(new List<Model.Invoices>());

            // Act
            var result = await _invoices.By_Year_Month(testYear, testMonth);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(0), "Result should be an empty list");
        }

        [Test]
        public void By_Year_Month_ShouldThrowException_WhenParametersAreInvalid()
        {
            // Arrange
            int? invalidYear = null;
            int? invalidMonth = null;

            _mockInvoicesDataAccess
                .Setup(m => m.By_Year_Month(invalidYear, invalidMonth))
                .ThrowsAsync(new ArgumentException("Invalid year or month"));

            // Act & Assert
            Assert.ThrowsAsync<ArgumentException>(
                async () => await _invoices.By_Year_Month(invalidYear, invalidMonth),
                "Calling By_Year_Month with invalid parameters should throw an exception"
            );
        }
    }

    // Custom equality comparer for Model.Invoices
    public class InvoicesComparer : IEqualityComparer<Model.Invoices>
    {
        public bool Equals(Model.Invoices x, Model.Invoices y)
        {
            if (x == null || y == null) return false;

            return x.Id == y.Id &&
                   x.Invoice_Number == y.Invoice_Number &&
                   x.Name == y.Name;
        }

        public int GetHashCode(Model.Invoices obj)
        {
            return obj.Id.GetHashCode();
        }
    }
}
