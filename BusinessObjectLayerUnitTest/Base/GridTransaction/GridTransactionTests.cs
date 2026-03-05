//using System;
//using System.Collections.Generic;
//using System.Threading.Tasks;
//using BusinessObjectLayer;
//using DataAccessLayer;
//using Microsoft.Extensions.Options;
//using Moq;
//using NUnit.Framework;

//namespace BusinessObjectLayer.Tests
//{
//    [TestFixture]
//    public class GridTransactionTests
//    {
//        private Mock<DataAccessLayer.IGridTransaction> mockGridTransaction;
//        private GridTransaction gridTransaction;

//        [SetUp]
//        public void Setup()
//        {
//            // Create a mock for the IGridTransaction interface
//            mockGridTransaction = new Mock<DataAccessLayer.IGridTransaction>();

//            // Inject the mock into the GridTransaction class
//            gridTransaction = new GridTransaction(mockGridTransaction.Object);
//        }

//        [Test]
//        public async Task Search_ShouldCallDataAccessLayerSearch()
//        {
//            // Arrange
//            DateTime captureDateStart = DateTime.Now;
//            DateTime captureDateEnd = DateTime.Now.AddDays(1);
//            string sort = "CaptureDate";
//            int page = 1;
//            int pageSize = 10;
//            int userId = 123;
//            string merchantFilter = "Merchant123";
//            string terminalFilter = "Terminal456";
//            string dataFilter = "DataFilter789";
//            decimal fromAmount = 100;
//            decimal toAmount = 500;
//            string iotpTransactionStatusId = "StatusId123";
//            int iotpTransactionId = 789;

//            // Act
//            await gridTransaction.Search(
//                capture_date_start: captureDateStart,
//                capture_date_end: captureDateEnd,
//                sort: sort,
//                page: page,
//                pagesize: pageSize,
//                user_id: userId,
//                merchant_filter: merchantFilter,
//                terminal_filter: terminalFilter,
//                data_filter: dataFilter,
//                from_amount: fromAmount,
//                to_amount: toAmount,
//                iotp_Transaction_Status_Id: iotpTransactionStatusId,
//                iotp_Transaction_Id: iotpTransactionId
//            );

//            // Assert
//            // Verify that the Search method of IGridTransaction is called with the correct parameters
//            mockGridTransaction.Verify(gt => gt.Search(
//                captureDateStart,
//                captureDateEnd,
//                sort,
//                page,
//                pageSize,
//                userId,
//                merchantFilter,
//                terminalFilter,
//                dataFilter,
//                fromAmount,
//                toAmount,
//                iotpTransactionStatusId,
//                iotpTransactionId
//            ), Times.Once);
//        }
//    }
//}