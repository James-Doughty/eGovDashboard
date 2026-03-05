using BusinessObjectLayer;
using DataAccessLayer;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using NUnit.Framework;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class wvOasisTests
    {
        private Mock<DataAccessLayer.IwvOasis> _mockWvOasisRef;
        private wvOasis _wvOasis;

        [SetUp]
        public void Setup()
        {
            _mockWvOasisRef = new Mock<DataAccessLayer.IwvOasis>();
            _wvOasis = new wvOasis(_mockWvOasisRef.Object);
        }

        [Test]
        public async Task Pending_ReturnsExpectedList()
        {
            // Arrange
            var expectedList = new List<Model.wvOasis> { new Model.wvOasis(), new Model.wvOasis() };
            _mockWvOasisRef.Setup(x => x.Pending()).ReturnsAsync(expectedList);

            // Act
            var result = await _wvOasis.Pending();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(expectedList.Count, Is.EqualTo(result.Count));
        }

        [Test]
        public async Task Populate_Queue_CallsUnderlyingMethodWithCorrectParameters()
        {
            // Arrange
            DateTime? testDate = DateTime.Now;

            // Act
            await _wvOasis.Populate_Queue(testDate);

            // Assert
            _mockWvOasisRef.Verify(x => x.Populate_Queue(testDate), Times.Once);
        }

        [Test]
        public async Task Populate_Queue_WithNullDate_CallsUnderlyingMethod()
        {
            // Act
            await _wvOasis.Populate_Queue(null);

            // Assert
            _mockWvOasisRef.Verify(x => x.Populate_Queue(null), Times.Once);
        }
    }
}
