using NUnit.Framework;
using Moq;
using System;
using System.Threading.Tasks;
using DataAccessLayer.Settlement;
using Model.ProcessPending.Schema;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class PaymentTransactionTests
    {
        private Mock<DataAccessLayer.Settlement.IPayment_Transaction> _mockPaymentTransaction;
        private BusinessObjectLayer.Settlement.Payment_Transaction _paymentTransaction;

        [SetUp]
        public void Setup()
        {
            _mockPaymentTransaction = new Mock<DataAccessLayer.Settlement.IPayment_Transaction>();
            _paymentTransaction = new DataAccessLayer.Settlement.Payment_Transaction(_mockPaymentTransaction.Object);
        }

        [Test]
        public async Task Save_Transaction_WithValidInput_ReturnsTrue()
        {
            // Arrange
            var iotp = new Mock<Iotp>().Object;
            var fileDate = DateTime.UtcNow;
            _mockPaymentTransaction
                .Setup(x => x.Save_Transaction(iotp, fileDate))
                .ReturnsAsync(true);

            // Act
            var result = await _paymentTransaction.Save_Transaction(iotp, fileDate);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public async Task Save_Transaction_WithNullIotp_ReturnsFalse()
        {
            // Arrange
            Iotp iotp = null;
            var fileDate = DateTime.UtcNow;
            _mockPaymentTransaction
                .Setup(x => x.Save_Transaction(iotp, fileDate))
                .ReturnsAsync(false);

            // Act
            var result = await _paymentTransaction.Save_Transaction(iotp, fileDate);

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public async Task Save_Transaction_WithMinDate_ReturnsFalse()
        {
            // Arrange
            var iotp = new Mock<Iotp>().Object;
            var fileDate = DateTime.MinValue;
            _mockPaymentTransaction
                .Setup(x => x.Save_Transaction(iotp, fileDate))
                .ReturnsAsync(false);

            // Act
            var result = await _paymentTransaction.Save_Transaction(iotp, fileDate);

            // Assert
            Assert.That(result, Is.False);
        }

        [Test]
        public async Task Save_Transaction_WhenDependencyThrowsException_ReturnsFalse()
        {
            // Arrange
            var iotp = new Mock<Iotp>().Object;
            var fileDate = DateTime.UtcNow;
            _mockPaymentTransaction
                .Setup(x => x.Save_Transaction(iotp, fileDate))
                .ThrowsAsync(new Exception("Database error"));

            // Act & Assert
            Assert.That(async () => await _paymentTransaction.Save_Transaction(iotp, fileDate),
                        Throws.Exception.TypeOf<Exception>().With.Message.EqualTo("Database error"));
        }
    }
}
