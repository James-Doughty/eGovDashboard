using NUnit.Framework;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
//using BusinessObjectLayer;
//using DataAccessLayer;
using Model;
using System;

namespace BusinessObjectLayerUnitTest.Base.Grid_Invoice_Unassigned
{
    [TestFixture]
    public class Grid_Invoice_UnassignedTests
    {
        private Mock<DataAccessLayer.IGrid_Invoice_Unassigned> _mockDal;
        private BusinessObjectLayer.Grid_Invoice_Unassigned _businessLayer;

        [SetUp]
        public void Setup()
        {
            _mockDal = new Mock<DataAccessLayer.IGrid_Invoice_Unassigned>();
            _businessLayer = new BusinessObjectLayer.Grid_Invoice_Unassigned(_mockDal.Object);
        }

        [Test]
        public async Task Grid_Invoice_Unassigned_ReturnsExpectedList()
        {
            // Arrange
            var expectedList = new List<Model.Grid_Invoice_Unassigned>
            {
                new Model.Grid_Invoice_Unassigned(),
                new Model.Grid_Invoice_Unassigned()
            };
            _mockDal.Setup(d => d.grid_Invoice_Unassigned())
                    .ReturnsAsync(expectedList);

            // Act
            var result = await _businessLayer.grid_Invoice_Unassigned();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(expectedList.Count));
            Assert.That(result, Is.EqualTo(expectedList));
        }

        [Test]
        public async Task Grid_Invoice_Unassigned_EmptyList_ReturnsEmpty()
        {
            // Arrange
            _mockDal.Setup(d => d.grid_Invoice_Unassigned())
                    .ReturnsAsync(new List<Model.Grid_Invoice_Unassigned>());

            // Act
            var result = await _businessLayer.grid_Invoice_Unassigned();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(0));
        }

        [Test]
        public void Grid_Invoice_Unassigned_DalThrowsException_ThrowsException()
        {
            // Arrange
            _mockDal.Setup(d => d.grid_Invoice_Unassigned())
                    .ThrowsAsync(new InvalidOperationException("DAL error"));

            // Act & Assert
            Assert.That(async () => await _businessLayer.grid_Invoice_Unassigned(),
                        Throws.TypeOf<InvalidOperationException>()
                              .With.Message.EqualTo("DAL error"));
        }

        [Test]
        public void Grid_Invoice_Unassigned_NullDal_ThrowsException()
        {
            // Arrange & Act & Assert
            Assert.That(() => new BusinessObjectLayer.Grid_Invoice_Unassigned(null),
                        Throws.TypeOf<ArgumentNullException>());
        }

        [Test]
        public async Task Grid_Invoice_Unassigned_EdgeCase_SingleItem()
        {
            // Arrange
            var singleItemList = new List<Model.Grid_Invoice_Unassigned>
            {
                new Model.Grid_Invoice_Unassigned()
            };
            _mockDal.Setup(d => d.grid_Invoice_Unassigned())
                    .ReturnsAsync(singleItemList);

            // Act
            var result = await _businessLayer.grid_Invoice_Unassigned();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0], Is.EqualTo(singleItemList[0]));
        }
    }
}
