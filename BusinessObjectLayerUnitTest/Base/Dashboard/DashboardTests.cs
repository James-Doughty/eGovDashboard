using NUnit.Framework;
using Moq;
using System.Threading.Tasks;
using BusinessObjectLayer;
using Model;
using DataAccessLayer;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using BusinessObjectLayer.Security;

namespace BusinessObjectLayerUnitTest.DashboardTest
{
    [TestFixture]
    public partial class DashboardTests
    {
        private Mock<DataAccessLayer.IDashboard> _mockDashboardRef;
        private BusinessObjectLayer.Dashboard _dashboard;
        private Mock<BusinessObjectLayer.Security.IUserToken> _mockUserToken;

        [SetUp]
        public void Setup()
        {
            _mockDashboardRef = new Mock<DataAccessLayer.IDashboard>();
            _mockUserToken = new Mock<BusinessObjectLayer.Security.IUserToken>();
            _dashboard = new BusinessObjectLayer.Dashboard(_mockDashboardRef.Object, _mockUserToken.Object);
        }

        [Test]
        public async Task User_ShouldReturnDashboardData()
        {
            // Arrange
            var userId = 123;
            var expectedDashboard = new Model.Dashboard
            {
                Fiscal_Year = 2023,
                Month = 11,
                Todayjson = "[{\"BrandName\":\"Brand A\",\"Sales\":500.00}]",
                Today_Refunds = 5,
                Today_Voids = 2,
                Previous_Day_Settlementjson = "[{\"BrandName\":\"Brand B\",\"Sales\":300.00}]"
            };
            _mockDashboardRef
                .Setup(x => x.User(It.IsAny<int?>()))
                .ReturnsAsync(expectedDashboard);

            // Act
            var result = await _dashboard.User();

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null.");
            Assert.That(result.Fiscal_Year, Is.EqualTo(2023), "Fiscal year should match.");
            Assert.That(result.Month, Is.EqualTo(11), "Month should match.");
            Assert.That(result.Today_Refunds, Is.EqualTo(5), "Today refunds should match.");
            Assert.That(result.Today_Voids, Is.EqualTo(2), "Today voids should match.");

            // Deserialize and validate Today property
            Assert.That(result.Today, Is.Not.Null, "Today should not be null.");
            Assert.That(result.Today.Count, Is.EqualTo(1), "Today should contain one item.");
            //Assert.That(result.Today[0].BrandName, Is.EqualTo("Brand A"), "Brand name in Today should match.");
            //Assert.That(result.Today[0].Sales, Is.EqualTo(500.00), "Sales in Today should match.");

            // Deserialize and validate Previous_Day_Settlement property
            Assert.That(result.Previous_Day_Settlement, Is.Not.Null, "Previous_Day_Settlement should not be null.");
            Assert.That(result.Previous_Day_Settlement.Count, Is.EqualTo(1), "Previous_Day_Settlement should contain one item.");
            //Assert.That(result.Previous_Day_Settlement[0].BrandName, Is.EqualTo("Brand B"), "Brand name in Previous_Day_Settlement should match.");
            //Assert.That(result.Previous_Day_Settlement[0].Sales, Is.EqualTo(300.00), "Sales in Previous_Day_Settlement should match.");

            // Verify User method was called once
            _mockDashboardRef.Verify(x => x.User(It.Is<int?>(id => id == userId)), Times.Once, "User method should be called once with correct user ID.");
        }
    }
}
