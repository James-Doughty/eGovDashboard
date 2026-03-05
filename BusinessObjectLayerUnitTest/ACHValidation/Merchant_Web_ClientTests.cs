using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessObjectLayer.ACHValidation;
using NUnit.Framework;
using System.Security.Cryptography.X509Certificates;

namespace BusinessObjectLayerUnitTest.ACHValidation
{
    [TestFixture]
    public class Merchant_Web_ClientTests
    {
        [Test]
        public void GetCertificate_ReturnsNull_WhenThumbprintNotFound()
        {
            // Arrange
            var sut = new Merchant_Web_Client();
            var nonExistentThumbprint = "0000000000000000000000000000000000000000";

            // Act
            var cert = sut.GetCertificate(nonExistentThumbprint);

            // Assert
            Assert.That(cert, Is.Null);
        }

        //Optional: If you have a test certificate with a known thumbprint and extension, you can add:
         [Test]
        public void GetCertificate_ReturnsCertificate_WhenThumbprintExists()
        {
            var sut = new Merchant_Web_Client();
            var thumbprint = "6BF61CE9FEE884296FE436DB860D549D2AA90D16";
            var cert = sut.GetCertificate(thumbprint);
            Assert.That(cert, Is.Not.Null);
        }
    }
}