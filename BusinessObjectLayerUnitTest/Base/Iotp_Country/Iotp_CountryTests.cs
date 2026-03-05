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
    public class Iotp_CountryTests
    {
        private Mock<DataAccessLayer.IIotp_Country> _mockIotpCountryDataAccess;
        private Iotp_Country _iotpCountry;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock object
            _mockIotpCountryDataAccess = new Mock<DataAccessLayer.IIotp_Country>();

            // Initialize the class under test with mocked dependencies
            _iotpCountry = new Iotp_Country(_mockIotpCountryDataAccess.Object);
        }

        [Test]
        public async Task By_Id_ShouldReturnExpectedResult()
        {
            // Arrange
            int testId = 1;
            var expectedCountry = new Model.Iotp_Country
            {
                Id = testId,
                Name = "United States",
                Alpha2code = "US",
                Alpha3code = "USA"
            };

            _mockIotpCountryDataAccess.Setup(m => m.By_Id(testId)).ReturnsAsync(expectedCountry);

            // Act
            var result = await _iotpCountry.By_Id(testId);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Id, Is.EqualTo(expectedCountry.Id), "Country ID should match the expected value");
            Assert.That(result.Name, Is.EqualTo(expectedCountry.Name), "Country name should match the expected value");
            Assert.That(result.Alpha2code, Is.EqualTo(expectedCountry.Alpha2code), "Alpha2Code should match the expected value");
            Assert.That(result.Alpha3code, Is.EqualTo(expectedCountry.Alpha3code), "Alpha3Code should match the expected value");
        }

        [Test]
        public async Task By_Id_ShouldReturnNull_WhenIdNotFound()
        {
            // Arrange
            int testId = 99; // Non-existent ID
            _mockIotpCountryDataAccess.Setup(m => m.By_Id(testId)).ReturnsAsync((Model.Iotp_Country)null);

            // Act
            var result = await _iotpCountry.By_Id(testId);

            // Assert
            Assert.That(result, Is.Null, "Result should be null for a non-existent ID");
        }

        [Test]
        public async Task List_ShouldReturnExpectedResults()
        {
            // Arrange
            var expectedCountries = new List<Model.Iotp_Country>
            {
                new Model.Iotp_Country { Id = 1, Name = "United States", Alpha2code = "US", Alpha3code = "USA" },
                new Model.Iotp_Country { Id = 2, Name = "Canada", Alpha2code = "CA", Alpha3code = "CAN" }
            };

            _mockIotpCountryDataAccess.Setup(m => m.List()).ReturnsAsync(expectedCountries);

            // Act
            var result = await _iotpCountry.List();

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(expectedCountries.Count), "Result count should match the expected count");
            Assert.That(result, Is.EquivalentTo(expectedCountries), "Result list should match the expected list");
        }

        [Test]
        public async Task List_ShouldHandleEmptyResults()
        {
            // Arrange
            _mockIotpCountryDataAccess.Setup(m => m.List()).ReturnsAsync(new List<Model.Iotp_Country>());

            // Act
            var result = await _iotpCountry.List();

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(0), "Result list should be empty");
        }
    }
}
