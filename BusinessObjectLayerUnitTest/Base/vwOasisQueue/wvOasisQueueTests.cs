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
    public class wvOasisQueueTests
    {
        private Mock<DataAccessLayer.IwvOasis_Queue> _mockWvOasisQueueRef;
        private wvOasis_Queue _wvOasisQueue;

        [SetUp]
        public void Setup()
        {
            _mockWvOasisQueueRef = new Mock<DataAccessLayer.IwvOasis_Queue>();
            _wvOasisQueue = new wvOasis_Queue(_mockWvOasisQueueRef.Object);
        }

        [Test]
        public async Task By_Id_ReturnsExpectedResult()
        {
            // Arrange
            var expectedData = new Model.wvOasis_Queue { Id = 1 };
            _mockWvOasisQueueRef.Setup(x => x.By_Id(1)).ReturnsAsync(expectedData);

            // Act
            var result = await _wvOasisQueue.By_Id(1);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(1));
        }

        [Test]
        public async Task Save_ReturnsSavedData()
        {
            // Arrange
            var inputData = new Model.wvOasis_Queue { Id = 2 };
            _mockWvOasisQueueRef.Setup(x => x.Save(inputData)).ReturnsAsync(inputData);

            // Act
            var result = await _wvOasisQueue.Save(inputData);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(2));
        }

        [Test]
        public async Task Save_By_Transaction_Id_Terminal_Id_ReturnsExpectedList()
        {
            // Arrange
            var expectedList = new List<Model.wvOasis_Queue> { new Model.wvOasis_Queue(), new Model.wvOasis_Queue() };
            _mockWvOasisQueueRef.Setup(x => x.Save_By_Transaction_Id_Terminal_Id(
                It.IsAny<DateTime?>(), It.IsAny<string?>(), It.IsAny<int?>(),
                It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<string?>(),
                It.IsAny<int?>(), It.IsAny<int?>(), It.IsAny<int?>()
            )).ReturnsAsync(expectedList);

            // Act
            var result = await _wvOasisQueue.Save_By_Transaction_Id_Terminal_Id(null, "Template", 123, "FileName", "ReNumber", "CrNumber", 1, 2, 3);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(expectedList.Count));
        }
    }
}
