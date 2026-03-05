using BusinessObjectLayer.Security;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;

namespace BusinessObjectLayer.Tests
{
    [ExcludeFromCodeCoverage]
    [TestFixture]
    public class Grid_DevicesTests
    {
        private Mock<DataAccessLayer.IGrid_Devices> _mockGridDevicesDataAccess;
        private Grid_Devices _gridDevices;
        private Mock<BusinessObjectLayer.Security.IUserToken> _mockUserToken;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock object
            _mockGridDevicesDataAccess = new Mock<DataAccessLayer.IGrid_Devices>();

            _mockUserToken = new Mock<IUserToken>();
            // Initialize the class under test with the mocked dependency
            _gridDevices = new Grid_Devices(_mockGridDevicesDataAccess.Object, _mockUserToken.Object);

            var user = new Model.User { Id = 100 };

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(user);
        }

        [Test]
        public async Task Grid_Devices_ShouldReturnExpectedResults()
        {
            // Arrange
            var expectedResult = new List<Model.Grid_Devices>
            {
                new Model.Grid_Devices
                {
                    Id = 1,
                    Name = "Snap Pay",
                    Hsn = "12345",
                    Reference_Name = "Device_A"
                },
                new Model.Grid_Devices
                {
                    Id = 2,
                    Name = "Card Connect",
                    Hsn = "67890",
                    Reference_Name = "Device_B"
                }
            };

            _mockGridDevicesDataAccess
                .Setup(m => m.grid_Devices(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<int?>()))
                .ReturnsAsync(expectedResult);

            // Act
            var result = await _gridDevices.grid_Devices("testHSN", "testReferenceName",1);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null");
            Assert.That(result.Any(), Is.True, "Result list should not be empty");
            Assert.That(result.Count, Is.EqualTo(expectedResult.Count), "Result count should match expected count");
            Assert.That(result, Is.EquivalentTo(expectedResult).Using(new GridDevicesComparer()), "Returned result should match the expected result");
        }
    }

    // Custom equality comparer for Model.Grid_Devices
    public class GridDevicesComparer : IEqualityComparer<Model.Grid_Devices>
    {
        public bool Equals(Model.Grid_Devices x, Model.Grid_Devices y)
        {
            if (x == null || y == null) return false;

            return x.Id == y.Id &&
                   x.Name == y.Name &&
                   x.Hsn == y.Hsn &&
                   x.Reference_Name == y.Reference_Name;
        }

        public int GetHashCode(Model.Grid_Devices obj)
        {
            return obj.Id.GetHashCode();
        }
    }
}
