using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class Contact_TypeTests
    {
        private Mock<DataAccessLayer.IContact_Type> _mockDataAccessLayer;
        private Contact_Type _contactType;

        [SetUp]
        public void Setup()
        {
            _mockDataAccessLayer = new Mock<DataAccessLayer.IContact_Type>();
            _contactType = new Contact_Type(_mockDataAccessLayer.Object);
        }

        [Test]
        public async Task List_ShouldReturnListOfContactTypes()
        {
            // Arrange
            var expectedContactTypes = new List<Model.Contact_Type>
            {
                new Model.Contact_Type { Id = 1, Contact_Description = "Personal" },
                new Model.Contact_Type { Id = 2, Contact_Description = "Business" }
            };
            _mockDataAccessLayer
                .Setup(x => x.List())
                .ReturnsAsync(expectedContactTypes);

            // Act
            var result = await _contactType.List();

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null.");
            Assert.That(result.Count, Is.EqualTo(expectedContactTypes.Count), "Count of contact types should match.");
            Assert.That(result[0].Contact_Description, Is.EqualTo("Personal"), "First contact type description should match.");
            Assert.That(result[1].Contact_Description, Is.EqualTo("Business"), "Second contact type description should match.");

            // Verify the List method was called exactly once
            _mockDataAccessLayer.Verify(x => x.List(), Times.Once, "The List method should be called once.");
        }
    }
}
