using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using NUnit.Framework;
using BusinessObjectLayer;
using Model;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class ProcessorTests
    {
        private Mock<DataAccessLayer.IProcessor> _mockProcessorDataAccess;
        private Processor _processor;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock object
            _mockProcessorDataAccess = new Mock<DataAccessLayer.IProcessor>();

            // Initialize the class under test with mocked dependencies
            _processor = new Processor(_mockProcessorDataAccess.Object);
        }

        [Test]
        public async Task By_Id_ShouldReturnExpectedResult()
        {
            // Arrange
            int testId = 1;
            var expectedProcessor = new Model.Processor
            {
                Id = testId,
                processor = "Test Processor"
            };

            _mockProcessorDataAccess.Setup(m => m.By_Id(testId)).ReturnsAsync(expectedProcessor);

            // Act
            var result = await _processor.By_Id(testId);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Id, Is.EqualTo(expectedProcessor.Id), "Processor ID should match the expected value");
            Assert.That(result.processor, Is.EqualTo(expectedProcessor.processor), "Processor name should match the expected value");
        }

        [Test]
        public async Task By_Id_ShouldReturnNull_WhenProcessorNotFound()
        {
            // Arrange
            int testId = 9999; // Non-existent processor ID
            _mockProcessorDataAccess.Setup(m => m.By_Id(testId)).ReturnsAsync((Model.Processor)null);

            // Act
            var result = await _processor.By_Id(testId);

            // Assert
            Assert.That(result, Is.Null, "Result should be null for a non-existent processor ID");
        }

        [Test]
        public void By_Id_ShouldThrowException_WhenDataAccessFails()
        {
            // Arrange
            int testId = 1;
            _mockProcessorDataAccess.Setup(m => m.By_Id(testId)).ThrowsAsync(new Exception("Data access error"));

            // Act & Assert
            Assert.ThrowsAsync<Exception>(
                async () => await _processor.By_Id(testId),
                "Calling By_Id should throw an exception when the data access layer fails"
            );
        }

        [Test]
        public async Task List_ShouldReturnExpectedResults()
        {
            // Arrange
            var expectedProcessors = new List<Model.Processor>
            {
                new Model.Processor { Id = 1, processor = "Processor A" },
                new Model.Processor { Id = 2,  processor = "Processor B" }
            };

            _mockProcessorDataAccess.Setup(m => m.List()).ReturnsAsync(expectedProcessors);

            // Act
            var result = await _processor.List();

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(expectedProcessors.Count), "Result count should match the expected count");
            Assert.That(result, Is.EquivalentTo(expectedProcessors), "Result list should match the expected list");
        }

        [Test]
        public async Task List_ShouldHandleEmptyResults()
        {
            // Arrange
            _mockProcessorDataAccess.Setup(m => m.List()).ReturnsAsync(new List<Model.Processor>());

            // Act
            var result = await _processor.List();

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(0), "Result list should be empty");
        }

        [Test]
        public void List_ShouldThrowException_WhenDataAccessFails()
        {
            // Arrange
            _mockProcessorDataAccess.Setup(m => m.List()).ThrowsAsync(new Exception("Data access error"));

            // Act & Assert
            Assert.ThrowsAsync<Exception>(
                async () => await _processor.List(),
                "Calling List should throw an exception when the data access layer fails"
            );
        }
    }
}
