using Moq;
using Newtonsoft.Json;
using NUnit.Framework;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;

namespace BusinessObjectLayer.Tests
{
    [ExcludeFromCodeCoverage]
    [TestFixture]
    public class Grid_ProfileTests
    {
        private Mock<DataAccessLayer.IGrid_Profile> _mockGridProfileDataAccess;
        private Grid_Profile _gridProfile;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock object
            _mockGridProfileDataAccess = new Mock<DataAccessLayer.IGrid_Profile>();

            // Initialize the class under test with the mocked dependency
            _gridProfile = new Grid_Profile(_mockGridProfileDataAccess.Object);
        }

        [Test]
        public async Task Search_ShouldReturnExpectedResults()
        {
            // Arrange
            var expectedResult = new List<Model.Grid_Profile>
            {
                new Model.Grid_Profile
                {
                    Number = "12345",
                    Profileid = "Profile1",
                    Default_Account = true,
                    Customerjson = JsonConvert.SerializeObject(new Model.Iotp_Transaction_Detail_Result_Iotp_Customer
                    {
                        First_Name = "John",
                        Last_Name = "Doe",
                        Email = "john.doe@example.com"
                    })
                },
                new Model.Grid_Profile
                {
                    Number = "67890",
                    Profileid = "Profile2",
                    Default_Account = false,
                    Customerjson = JsonConvert.SerializeObject(new Model.Iotp_Transaction_Detail_Result_Iotp_Customer
                    {
                        First_Name = "Jane",
                        Last_Name = "Smith",
                        Email = "jane.smith@example.com"
                    })
                }
            };

            _mockGridProfileDataAccess
                .Setup(m => m.Search(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _gridProfile.Search("John", "Doe", "Profile1", 1);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Count, Is.EqualTo(expectedResult.Count), "Result count should match expected count");
            Assert.That(result, Is.EquivalentTo(expectedResult).Using(new GridProfileComparer()), "Returned result should match the expected result");
        }

        [Test]
        public void Customer_ShouldDeserializeCorrectly_FromCustomerJson()
        {
            // Arrange
            var customerJson = @"
            {
                ""company"": ""ABC Corp"",
                ""first_Name"": ""John"",
                ""last_Name"": ""Doe"",
                ""email"": ""john.doe@example.com"",
                ""phone"": ""123-456-7890"",
                ""city"": ""New York""
            }";

            var gridProfile = new Model.Grid_Profile
            {
                Customerjson = customerJson
            };

            // Act
            var customer = gridProfile.Customer;

            // Assert
            Assert.That(customer, Is.Not.Null, "Customer should not be null");
            Assert.That(customer.Company, Is.EqualTo("ABC Corp"));
            Assert.That(customer.First_Name, Is.EqualTo("John"));
            Assert.That(customer.Last_Name, Is.EqualTo("Doe"));
            Assert.That(customer.Email, Is.EqualTo("john.doe@example.com"));
            Assert.That(customer.Phone, Is.EqualTo("123-456-7890"));
            Assert.That(customer.City, Is.EqualTo("New York"));
        }

        [Test]
        public void Customer_ShouldReturnNull_WhenCustomerJsonIsInvalidOrNull()
        {
            // Arrange
            var gridProfile = new Model.Grid_Profile
            {
                Customerjson = null
            };

            // Act
            var customer = gridProfile.Customer;

            // Assert
            Assert.That(customer, Is.Null, "Customer should be null when Customerjson is null");
        }
    }

    // Custom equality comparer for Model.Grid_Profile
    public class GridProfileComparer : IEqualityComparer<Model.Grid_Profile>
    {
        public bool Equals(Model.Grid_Profile x, Model.Grid_Profile y)
        {
            if (x == null || y == null) return false;

            return x.Number == y.Number &&
                   x.Profileid == y.Profileid &&
                   x.Default_Account == y.Default_Account &&
                   JsonConvert.SerializeObject(x.Customer) == JsonConvert.SerializeObject(y.Customer);
        }

        public int GetHashCode(Model.Grid_Profile obj)
        {
            return obj.Profileid.GetHashCode();
        }
    }
}
