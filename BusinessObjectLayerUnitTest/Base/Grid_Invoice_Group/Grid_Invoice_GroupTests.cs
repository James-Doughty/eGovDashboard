using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using NUnit.Framework;
using Model;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class Grid_Invoice_GroupTests
    {
        private Mock<DataAccessLayer.IGrid_Invoice_Group> _mockGridInvoiceGroupDataAccess;
        private Grid_Invoice_Group _gridInvoiceGroup;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock object
            _mockGridInvoiceGroupDataAccess = new Mock<DataAccessLayer.IGrid_Invoice_Group>();

            // Initialize the class under test with the mocked dependency
            _gridInvoiceGroup = new Grid_Invoice_Group(_mockGridInvoiceGroupDataAccess.Object);
        }

        [Test]
        public async Task Grid_Invoice_Group_ShouldReturnExpectedResults()
        {
            // Arrange
            string? testName = "Test Group";
            int? testInvoiceGroupId = 123;

            var expectedResult = new List<Model.Grid_Invoice_Group>
            {
                new Model.Grid_Invoice_Group { Id = 1, Group_Name = "Group A", Email_Address = "groupa@example.com" },
                new Model.Grid_Invoice_Group { Id = 2, Group_Name = "Group B", Email_Address = "groupb@example.com" }
            };

            _mockGridInvoiceGroupDataAccess
                .Setup(m => m.grid_Invoice_Group(It.IsAny<string?>(), It.IsAny<int?>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _gridInvoiceGroup.grid_Invoice_Group(testName, testInvoiceGroupId);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(expectedResult.Count), "Result count should match expected count");
            Assert.That(result, Is.EquivalentTo(expectedResult).Using(new GridInvoiceGroupComparer()), "Returned result should match the expected result");
        }

        [Test]
        public async Task Grid_Invoice_Group_ShouldHandleEmptyResults()
        {
            // Arrange
            string? testName = "Non-Existent Group";
            int? testInvoiceGroupId = 999;

            _mockGridInvoiceGroupDataAccess
                .Setup(m => m.grid_Invoice_Group(testName, testInvoiceGroupId))
                .ReturnsAsync(new List<Model.Grid_Invoice_Group>());

            // Act
            var result = await _gridInvoiceGroup.grid_Invoice_Group(testName, testInvoiceGroupId);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(0), "Result should be an empty list");
        }

        [Test]
        public void Grid_Invoice_Group_ShouldThrowException_WhenParametersAreInvalid()
        {
            // Arrange
            string? invalidName = null;
            int? invalidInvoiceGroupId = null;

            _mockGridInvoiceGroupDataAccess
                .Setup(m => m.grid_Invoice_Group(invalidName, invalidInvoiceGroupId))
                .ThrowsAsync(new ArgumentException("Invalid parameters"));

            // Act & Assert
            Assert.ThrowsAsync<ArgumentException>(
                async () => await _gridInvoiceGroup.grid_Invoice_Group(invalidName, invalidInvoiceGroupId),
                "Calling grid_Invoice_Group with invalid parameters should throw an exception"
            );
        }
    }

    // Custom equality comparer for Model.Grid_Invoice_Group
    public class GridInvoiceGroupComparer : IEqualityComparer<Model.Grid_Invoice_Group>
    {
        public bool Equals(Model.Grid_Invoice_Group x, Model.Grid_Invoice_Group y)
        {
            if (x == null || y == null) return false;

            return x.Id == y.Id &&
                   x.Group_Name == y.Group_Name &&
                   x.Email_Address == y.Email_Address;
        }

        public int GetHashCode(Model.Grid_Invoice_Group obj)
        {
            return obj.Id.GetHashCode();
        }
    }
}
