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
    public class Profile_DetailsTests
    {
        private Mock<DataAccessLayer.IProfile_Details> _mockProfileDetailsDataAccess;
        private Profile_Details _profileDetails;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock object
            _mockProfileDetailsDataAccess = new Mock<DataAccessLayer.IProfile_Details>();

            // Initialize the class under test with mocked dependencies
            _profileDetails = new Profile_Details(_mockProfileDetailsDataAccess.Object);
        }

        [Test]
        public async Task By_Profile_Id_ShouldReturnExpectedResults()
        {
            // Arrange
            string testProfileId = "PROF123";
            var expectedProfileDetails = new List<Model.Profile_Details>
            {
                new Model.Profile_Details
                {
                    Id = 1,
                    Profileid = testProfileId,
                    Default_Account = true,
                    Customer = new Model.Iotp_Customer { Id = 100, First_Name = "John", Last_Name = "Doe", Country = "USA" },
                    Card = new Model.Iotp_Transaction_Detail_Card { Id = 200, Number = "4111111111111111", Expiration = DateTime.UtcNow.AddYears(1) },
                    Merchant_Access = new List<Profile_Details_Merchant>
                    {
                        new Profile_Details_Merchant { Id = 1, Merchant_Name = "Merchant A", MID = "MID123" },
                        new Profile_Details_Merchant { Id = 2, Merchant_Name = "Merchant B", MID = "MID456" }
                    }
                },
                new Model.Profile_Details
                {
                    Id = 2,
                    Profileid = testProfileId,
                    Default_Account = false,
                    Customer = new Model.Iotp_Customer { Id = 101, First_Name = "Jane", Last_Name = "Smith", Country = "Canada" },
                    Card = new Model.Iotp_Transaction_Detail_Card { Id = 201, Number = "4222222222222222", Expiration = DateTime.UtcNow.AddYears(2) },
                    Merchant_Access = new List<Profile_Details_Merchant>
                    {
                        new Profile_Details_Merchant { Id = 3, Merchant_Name = "Merchant C", MID = "MID789" }
                    }
                }
            };

            _mockProfileDetailsDataAccess
                .Setup(m => m.By_Profile_Id(testProfileId))
                .ReturnsAsync(expectedProfileDetails);

            // Act
            var result = await _profileDetails.By_Profile_Id(testProfileId);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(expectedProfileDetails.Count), "Result count should match the expected count");
            Assert.That(result, Is.EquivalentTo(expectedProfileDetails), "Result should match the expected list");

            // Verify nested properties
            Assert.That(result[0].Customer?.First_Name, Is.EqualTo("John"), "Customer first name should match");
            Assert.That(result[0].Card?.Number, Is.EqualTo("4111111111111111"), "Card number should match");
            Assert.That(result[0].Merchant_Access?.Count, Is.EqualTo(2), "Merchant access count should match");
        }

        [Test]
        public async Task By_Profile_Id_ShouldReturnEmptyList_WhenNoDetailsFound()
        {
            // Arrange
            string testProfileId = "PROF999"; // Profile ID with no details
            _mockProfileDetailsDataAccess
                .Setup(m => m.By_Profile_Id(testProfileId))
                .ReturnsAsync(new List<Model.Profile_Details>());

            // Act
            var result = await _profileDetails.By_Profile_Id(testProfileId);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(0), "Result list should be empty");
        }

        [Test]
        public void By_Profile_Id_ShouldThrowException_WhenDataAccessFails()
        {
            // Arrange
            string testProfileId = "PROF123";
            _mockProfileDetailsDataAccess
                .Setup(m => m.By_Profile_Id(testProfileId))
                .ThrowsAsync(new Exception("Data access error"));

            // Act & Assert
            Assert.ThrowsAsync<Exception>(
                async () => await _profileDetails.By_Profile_Id(testProfileId),
                "Calling By_Profile_Id should throw an exception when the data access layer fails"
            );
        }
    }
}
