using System.Threading.Tasks;
using Moq;
using NUnit.Framework;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class ImportTests
    {
        private Mock<DataAccessLayer.IImport> _mockImportDataAccess;
        private Import _import;

        [SetUp]
        public void Setup()
        {
            // Initialize the mock object
            _mockImportDataAccess = new Mock<DataAccessLayer.IImport>();

            // Initialize the class under test with the mocked dependency
            _import = new Import(_mockImportDataAccess.Object);
        }

        [Test]
        public async Task By_Iotptrans_Id_ShouldCallDataAccessMethod()
        {
            // Arrange
            var testIotptransId = "Test123";

            // Act
            await _import.By_Iotptrans_Id(testIotptransId);

            // Assert
            _mockImportDataAccess.Verify(
                m => m.By_Iotptrans_Id(It.Is<string>(id => id == testIotptransId)),
                Times.Once,
                "The By_Iotptrans_Id method should be called exactly once with the correct parameter"
            );
        }
    }
}
