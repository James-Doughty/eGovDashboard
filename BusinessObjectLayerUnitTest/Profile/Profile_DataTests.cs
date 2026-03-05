using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using NUnit.Framework;
using BusinessObjectLayer;
using Model;
using DataAccessLayer;
using Microsoft.Identity.Client;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class ProfileDataTests
    {
        private Mock<DataAccessLayer.IIotp_Customer> _mockCustomer;
        private Mock<DataAccessLayer.IIotp_Country> _mockCountry;
        private Mock<DataAccessLayer.IIotp_Trans_Id_Generation> _mockTransIdGen;
        private Mock<DataAccessLayer.IIotp_Transaction_Detail_Card> _mockCard;
        private Mock<DataAccessLayer.IMerchant> _mockMerchant;
        private Mock<DataAccessLayer.IIotp_Profile> _mockProfile;
        private Mock<DataAccessLayer.IProfile_Details> _mockProfileDetails;
        private Mock<DataAccessLayer.IIotp_Transaction_Detail> _mockTransactionDetail;
        private Mock<DataAccessLayer.IIotp_Transaction> _mockTransaction;
        private Mock<IConfiguration> _mockConfiguration;
        private Profile_Data _profileData;

        [SetUp]
        public void Setup()
        {
            _mockCustomer = new Mock<DataAccessLayer.IIotp_Customer>();
            _mockCountry = new Mock<DataAccessLayer.IIotp_Country>();
            _mockTransIdGen = new Mock<DataAccessLayer.IIotp_Trans_Id_Generation>();
            _mockCard = new Mock<DataAccessLayer.IIotp_Transaction_Detail_Card>();
            _mockMerchant = new Mock<DataAccessLayer.IMerchant>();
            _mockProfile = new Mock<DataAccessLayer.IIotp_Profile>();
            _mockProfileDetails = new Mock<DataAccessLayer.IProfile_Details>();
            _mockTransactionDetail = new Mock<DataAccessLayer.IIotp_Transaction_Detail>();
            _mockTransaction = new Mock<DataAccessLayer.IIotp_Transaction>();
            _mockConfiguration = new Mock<IConfiguration>();

            _profileData = new Profile_Data(
                _mockCustomer.Object,
                _mockCountry.Object,
                _mockCard.Object,
                _mockMerchant.Object,
                _mockProfile.Object,
                _mockProfileDetails.Object,
                _mockTransactionDetail.Object,
                _mockTransaction.Object,
                _mockConfiguration.Object,
                _mockTransIdGen.Object
            );
        }

        [Test]
        public async Task Get_Customer_ShouldReturnCustomerByProfileAccountId()
        {
            // Arrange
            var profileId = "test-trans-id";
            var accountId = 1;
            var expectedCustomer = new Model.Iotp_Customer { Id = 1, First_Name = "John", Iotp_Country_Id = 100 };
            var expectedCountry = new Model.Iotp_Country { Alpha2code = "US" };

            _mockCustomer.Setup(c => c.By_Profile_Id_Account_Id(profileId, accountId)).ReturnsAsync(expectedCustomer);
            _mockCountry.Setup(c => c.By_Id(100)).ReturnsAsync(expectedCountry);
            // Act
            var result = await _profileData.Get_Customer(null, profileId, accountId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.First_Name, Is.EqualTo("John"));
            Assert.That(result.Country, Is.EqualTo("US"));
        }

        [Test]
        public async Task Get_Customer_ShouldReturnCustomerWithCountryCode()
        {
            // Arrange
            var transId = "test-trans-id";
            var expectedCustomer = new Model.Iotp_Customer { Id = 1, First_Name = "John", Iotp_Country_Id = 100 };
            var expectedCountry = new Model.Iotp_Country { Alpha2code = "US" };

            _mockCustomer.Setup(c => c.By_Iotp_Trans_Id(transId)).ReturnsAsync(expectedCustomer);
            _mockCountry.Setup(c => c.By_Id(100)).ReturnsAsync(expectedCountry);

            // Act
            var result = await _profileData.Get_Customer(transId, null, null);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.First_Name, Is.EqualTo("John"));
            Assert.That(result.Country, Is.EqualTo("US"));
        }

        [Test]
        public async Task Get_Customer_ShouldReturnDefaultCountryIfEmpty()
        {
            // Arrange
            var transId = "test-trans-id";
            var expectedCustomer = new Model.Iotp_Customer { Id = 1, First_Name = "John", Country = "" };

            _mockCustomer.Setup(c => c.By_Iotp_Trans_Id(transId)).ReturnsAsync(expectedCustomer);

            // Act
            var result = await _profileData.Get_Customer(transId, null, null);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Country, Is.EqualTo("US"));
        }

        [Test]
        public async Task CreateProfileIotpTransId_ShouldReturnGeneratedId()
        {
            // Arrange
            var transId = "test-trans-id";
            var profileId = "profile-id";
            var userId = 1;
            var expectedTransId = "new-trans-id";

            _mockTransIdGen.Setup(t => t.Profile(transId, profileId, userId))
                           .ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = expectedTransId });

            // Act
            var result = await _profileData.CreateProfileIotpTransId(transId, profileId, userId);

            // Assert
            Assert.That(result, Is.EqualTo(expectedTransId));
        }

        [Test]
        public async Task CreateProfilePaymentIotpTransId_ShouldReturnGeneratedId()
        {
            // Arrange
            var transId = "test-trans-id";
            var profileId = "profile-id";
            var userId = 1;
            var expectedTransId = "new-trans-id";

            _mockTransIdGen.Setup(t => t.Payment(transId, profileId, userId))
                           .ReturnsAsync(new Model.Iotp_Trans_Id_Generation { Iotptrans_Id = expectedTransId });

            // Act
            var result = await _profileData.CreateProfilePaymentIotpTransId(transId, profileId, userId);

            // Assert
            Assert.That(result, Is.EqualTo(expectedTransId));
        }

        [Test]
        public async Task Get_Card_ShouldReturnCardDetails()
        {
            // Arrange
            var transId = "test-trans-id";
            var expectedCard = new Model.Iotp_Transaction_Detail_Card { Id = 1, Number = "1234" };

            _mockCard.Setup(c => c.By_Iotp_Trans_Id(transId)).ReturnsAsync(expectedCard);

            // Act
            var result = await _profileData.Get_Card(transId, null, null);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Number, Is.EqualTo("1234"));
        }

        [Test]
        public async Task Get_Card_ShouldReturnCardDetailsNull()
        {
            // Arrange
            var transId = "test-trans-id";
            var expectedCard = new Model.Iotp_Transaction_Detail_Card { Id = 1, Number = "1234" };

            // Act
            var result = await _profileData.Get_Card(null, null, null);

            // Assert
            Assert.That(result, Is.Null);
        }


        [Test]
        public async Task Get_Card_ShouldReturnCardDetailsByProfileAccountId()
        {
            // Arrange
            var profileId = "test-trans-id";
            var accountId = 1;
            var expectedCard = new Model.Iotp_Transaction_Detail_Card { Id = 1, Number = "1234" };

            _mockCard.Setup(c => c.By_Profile_Id_Account_Id(profileId,accountId)).ReturnsAsync(expectedCard);

            // Act
            var result = await _profileData.Get_Card(null, profileId,accountId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Number, Is.EqualTo("1234"));
        }

        [Test]
        public async Task Get_Merchants_ShouldReturnMerchantList()
        {
            // Arrange
            var transId = "test-trans-id";
            var expectedMerchants = new List<Model.Merchant>
            {
                new Model.Merchant { Id = 1, Merchant_Name = "Merchant A" },
                new Model.Merchant { Id = 2, Merchant_Name = "Merchant B" }
            };

            _mockMerchant.Setup(m => m.By_Iotp_Trans_Id(transId, false)).ReturnsAsync(expectedMerchants);

            // Act
            var result = await _profileData.Get_Merchants(transId, null);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result[0].Merchant_Name, Is.EqualTo("Merchant A"));
        }

        [Test]
        public async Task Get_Merchants_ShouldReturnMerchantListProfileId()
        {
            // Arrange
            var profileId = "test-profile-id";
            var expectedMerchants = new List<Model.Merchant>
            {
                new Model.Merchant { Id = 1, Merchant_Name = "Merchant A" },
                new Model.Merchant { Id = 2, Merchant_Name = "Merchant B" }
            };

            _mockMerchant.Setup(m => m.By_Profile_Id(profileId)).ReturnsAsync(expectedMerchants);

            // Act
            var result = await _profileData.Get_Merchants(null, profileId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result[0].Merchant_Name, Is.EqualTo("Merchant A"));
        }

        [Test]
        public async Task Get_Merchants_ShouldReturnMerchantListNull()
        {
            // Arrange
            var profileId = "test-profile-id";
            var expectedMerchants = new List<Model.Merchant>
            {
                new Model.Merchant { Id = 1, Merchant_Name = "Merchant A" },
                new Model.Merchant { Id = 2, Merchant_Name = "Merchant B" }
            };

            // Act
            var result = await _profileData.Get_Merchants(null, null);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task Delete_By_Profile_Id_Account_Id_ShouldDeleteSuccessfully()
        {
            // Arrange
            var profileId = "profile-id";
            var accountId = 1;
            var userIdStamp = 1;

            _mockProfile.Setup(p => p.Delete_By_Profile_Id_Account_Id(profileId, accountId, userIdStamp, It.IsAny<ITransaction?>())).ReturnsAsync(true);

            // Act
            var result = await _profileData.Delete_By_Profile_Id_Account_Id(profileId, accountId, userIdStamp);

            // Assert
            Assert.That(result, Is.True);
        }

        [Test]
        public async Task By_Profile_IdSuccessfully()
        {
            // Arrange
            var profileId = "profile-id";

            _mockProfileDetails.Setup(p => p.By_Profile_Id(profileId)).ReturnsAsync(new List<Model.Profile_Details>() {
             new Model.Profile_Details { Id = 1 }
            });

            // Act
            var result = await _profileData.By_Profile_Id(profileId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(1));
        }

        [Test]
        public async Task Transaction_By_Iotptrans_IdSuccessfully()
        {
            // Arrange

            _mockTransaction.Setup(p => p.By_Iotptrans_Id(It.IsAny<string>())).ReturnsAsync(new List<Model.Iotp_Transaction>() {
             new Model.Iotp_Transaction { Id = 1 }            
            });

            // Act
            var result = await _profileData.Transaction_By_Iotptrans_Id("2020202");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(1));
        }

        [Test]
        public async Task Default_Service_Fee_ShouldReturnServiceFee()
        {
            // Arrange
            var expectedServiceFee = new Default_Service_Fee { Charge = 10.5m, MID = "123", TID = "456" };

            _mockConfiguration.Setup(c => c.Default_Service_Fee()).ReturnsAsync(expectedServiceFee);

            // Act
            var result = await _profileData.Default_Service_Fee();

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Charge, Is.EqualTo(10.5m));
        }

        [Test]
        public async Task Transaction_Detail_By_Iotptrans_Id_ReturnsTransactionDetail_WhenDataExists()
        {
            // Arrange
            var expectedTransactionDetail = new Model.Iotp_Transaction_Detail
            {
                Id = 1,
                Iotp_Transaction = "Sample Transaction",
                Iotp_Transaction_Detail_Card = "Card Detail"
            };

            _mockTransactionDetail
                .Setup(x => x.By_IotpTrans_Id(It.IsAny<int?>(), It.IsAny<string?>()))
                .ReturnsAsync(expectedTransactionDetail);

            // Act
            var result = await _profileData.Transaction_Detail_By_Iotptrans_Id(1, "12345");

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(expectedTransactionDetail.Id));
            Assert.That(result.Iotp_Transaction, Is.EqualTo(expectedTransactionDetail.Iotp_Transaction));
            Assert.That(result.Iotp_Transaction_Detail_Card, Is.EqualTo(expectedTransactionDetail.Iotp_Transaction_Detail_Card));

            _mockTransactionDetail.Verify(x => x.By_IotpTrans_Id(1, "12345"), Times.Once);
        }

        [Test]
        public async Task Transaction_Detail_By_Iotptrans_Id_ReturnsNull_WhenNoDataExists()
        {
            // Arrange
            _mockTransactionDetail
                .Setup(x => x.By_IotpTrans_Id(It.IsAny<int?>(), It.IsAny<string?>()))
                .ReturnsAsync((Model.Iotp_Transaction_Detail)null);

            // Act
            var result = await _profileData.Transaction_Detail_By_Iotptrans_Id(1, "12345");

            // Assert
            Assert.That(result, Is.Null);
            _mockTransactionDetail.Verify(x => x.By_IotpTrans_Id(1, "12345"), Times.Once);
        }

        [Test]
        public async Task Transaction_Detail_By_Iotptrans_Id_HandlesNullParametersGracefully()
        {
            // Arrange
            _mockTransactionDetail
                .Setup(x => x.By_IotpTrans_Id(null, null))
                .ReturnsAsync((Model.Iotp_Transaction_Detail)null);

            // Act
            var result = await _profileData.Transaction_Detail_By_Iotptrans_Id(null, null);

            // Assert
            Assert.That(result, Is.Null);
            _mockTransactionDetail.Verify(x => x.By_IotpTrans_Id(null, null), Times.Once);
        }


        [Test]
        public async Task Transaction_Detail_By_Iotptrans_Id_ReturnsExpectedTransactionDetail()
        {
            // Arrange
            var userId = 123;
            var iotpTransId = "TRANS123";
            var expectedDetail = new Model.Iotp_Transaction_Detail
            {
                Id = 1,
                Iotp_Transaction = "SampleTransaction",
                Comments = "Test comment"
            };

            _mockTransactionDetail
                .Setup(x => x.By_IotpTrans_Id(userId, iotpTransId))
                .ReturnsAsync(expectedDetail);

            // Act
            var result = await _profileData.Transaction_Detail_By_Iotptrans_Id(userId, iotpTransId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(expectedDetail.Id));
            Assert.That(result.Iotp_Transaction, Is.EqualTo(expectedDetail.Iotp_Transaction));
            Assert.That(result.Comments, Is.EqualTo(expectedDetail.Comments));
            _mockTransactionDetail.Verify(x => x.By_IotpTrans_Id(userId, iotpTransId), Times.Once);
        }

        [Test]
        public async Task Transaction_Detail_By_Iotptrans_Id_ReturnsNull_WhenNoTransactionDetailFound()
        {
            // Arrange
            var userId = 123;
            var iotpTransId = "TRANS123";

            _mockTransactionDetail
                .Setup(x => x.By_IotpTrans_Id(userId, iotpTransId))
                .ReturnsAsync((Model.Iotp_Transaction_Detail)null);

            // Act
            var result = await _profileData.Transaction_Detail_By_Iotptrans_Id(userId, iotpTransId);

            // Assert
            Assert.That(result, Is.Null);
            _mockTransactionDetail.Verify(x => x.By_IotpTrans_Id(userId, iotpTransId), Times.Once);
        }

        [Test]
        public async Task Transaction_Detail_By_Iotptrans_Id_HandlesNullParameters()
        {
            // Arrange
            int? userId = null;
            string? iotpTransId = null;

            _mockTransactionDetail
                .Setup(x => x.By_IotpTrans_Id(userId, iotpTransId))
                .ReturnsAsync((Model.Iotp_Transaction_Detail)null);

            // Act
            var result = await _profileData.Transaction_Detail_By_Iotptrans_Id(userId, iotpTransId);

            // Assert
            Assert.That(result, Is.Null);
            _mockTransactionDetail.Verify(x => x.By_IotpTrans_Id(userId, iotpTransId), Times.Once);
        }
    }
}
