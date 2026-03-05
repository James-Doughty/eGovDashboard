//using System.Threading.Tasks;
//using BusinessObjectLayer;
//using DataAccessLayer;
//using Microsoft.Extensions.Options;
//using Moq;
//using NUnit.Framework;

//namespace BusinessObjectLayer.Tests
//{
//    [TestFixture]
//    public class Iotp_Trans_Id_GenerationTests
//    {
//        private Mock<DataAccessLayer.IIotp_Trans_Id_Generation> mockIotpTransIdGeneration;
//        private Iotp_Trans_Id_Generation iotpTransIdGeneration;

//        [SetUp]
//        public void Setup()
//        {
//            // Create a mock for the IIotp_Trans_Id_Generation interface
//            mockIotpTransIdGeneration = new Mock<DataAccessLayer.IIotp_Trans_Id_Generation>();

//            // Inject the mock into the Iotp_Trans_Id_Generation class
//            iotpTransIdGeneration = new Iotp_Trans_Id_Generation(mockIotpTransIdGeneration.Object);
//        }

//        [Test]
//        public async Task Refund_ShouldCallDataAccessLayerRefund()
//        {
//            // Arrange
//            string iotpTransId = "123456789";

//            // Act
//            await iotpTransIdGeneration.Refund(iotptrans_Id: iotpTransId);

//            // Assert
//            // Verify that the Refund method of IIotp_Trans_Id_Generation is called with the correct parameters
//            mockIotpTransIdGeneration.Verify(gt => gt.Refund(iotpTransId), Times.Once);
//        }
//    }
//}