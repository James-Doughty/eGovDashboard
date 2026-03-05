using NUnit.Framework;
using Moq;
using System.Threading.Tasks;
using BusinessObjectLayer;
using BusinessObjectLayer.Security;
using DataAccessLayer;
using Model;
using ePayServiceReference;
using System.Xml.Linq;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Extensions.Logging;


namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class Account_TypeTests
    {
        private Mock<DataAccessLayer.IAccount_Type> _mockAccountTypeRef;
        private Mock<IUserToken> _mockUserToken;
        private Mock<ILogger<Account_Type>> _mockLogger;
        private Account_Type _accountType;

        [SetUp]
        public void SetUp()
        {
            _mockAccountTypeRef = new Mock<DataAccessLayer.IAccount_Type>();
            _mockUserToken = new Mock<IUserToken>();
            _mockLogger = new Mock<ILogger<Account_Type>>();
            _accountType = new Account_Type(_mockAccountTypeRef.Object);
            _accountType = new Account_Type(_mockAccountTypeRef.Object, _mockUserToken.Object, _mockLogger.Object);
        }

        [Test]
        public async Task Save_WhenUserIsNull_ThrowsArgumentException()
        {
            // Arrange
            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(() => null);

            var accountTypeData = new Model.Account_Type();

            // Act & Assert
            var result = await _accountType.Save(accountTypeData);
            Assert.That(result.Valid,Is.False);
            Assert.That(result.Exception, Is.EqualTo("Missing User"));
        }

        [Test]
        public async Task Save_WhenSaveIsSuccessful_ReturnsValidActionResult()
        {
            // Arrange
            var accountTypeData = new Model.Account_Type() { Id = 1 };
            var saveResult = new Action_Result { Object = new object(), Valid = true };

            var userId = new Model.User { Id = 1 };

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);

            _mockAccountTypeRef.Setup(at => at.Save(It.IsAny<Model.Account_Type>())).ReturnsAsync(accountTypeData);

            // Act
            var result = await _accountType.Save(accountTypeData);

            // Assert
            Assert.That(result.Valid, Is.True);
            Assert.That(result.Object, Is.EqualTo(accountTypeData));
        }

        [Test]
        public async Task Save_WhenExceptionIsThrown_ReturnsInvalidActionResult()
        {
            // Arrange
            var accountTypeData = new Model.Account_Type();
            var exceptionMessage = "An error occurred";

            var userId = new Model.User { Id = 1 };

            _mockUserToken.Setup(ut => ut.GetUser()).ReturnsAsync(userId);
            _mockAccountTypeRef.Setup(at => at.Save(It.IsAny<Model.Account_Type>())).ThrowsAsync(new System.Exception(exceptionMessage));

            // Act
            var result = await _accountType.Save(accountTypeData);

            // Assert
            Assert.That(result.Valid, Is.False);
            Assert.That(result.Exception, Is.EqualTo(exceptionMessage));
        }

        [Test]
        public async Task By_Id_WhenIdIsProvided_ReturnsCorrectAccountType()
        {
            // Arrange
            var accountId = 1;
            var expectedAccountType = new Model.Account_Type { Id = accountId, Name = "Test Account" };

            _mockAccountTypeRef.Setup(at => at.By_Id(It.IsAny<int?>()))
                               .ReturnsAsync(expectedAccountType);

            // Act
            var result = await _accountType.By_Id(accountId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Id, Is.EqualTo(accountId));
            Assert.That(result.Name, Is.EqualTo("Test Account"));
        }

        [Test]
        public async Task List_WhenOnlyActiveIsTrue_ReturnsActiveAccountTypes()
        {
            // Arrange
            var expectedAccountTypes = new List<Model.Account_Type>
            {
                new Model.Account_Type() { Id = 1, Name = "Active Account 1", Configuration = "", Processor_Id = 1, Time_Stamp = DateTime.Now, User_Id_Stamp = 0 },
                new Model.Account_Type { Id = 2, Name = "Active Account 2", Configuration = "", Processor_Id = 1, Time_Stamp = DateTime.Now, User_Id_Stamp = 0 }
            };

            _mockAccountTypeRef.Setup(at => at.List(It.IsAny<bool?>()))
                               .ReturnsAsync(expectedAccountTypes);

            // Act
            var result = await _accountType.List(true);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result, Is.EquivalentTo(expectedAccountTypes));
        }

        [Test]
        public async Task List_WhenOnlyActiveIsFalse_ReturnsAllAccountTypes()
        {
            // Arrange
            var expectedAccountTypes = new List<Model.Account_Type>
            {
                new Model.Account_Type() { Id = 1, Name = "Active Account 1", Configuration = "", Processor_Id = 1, Time_Stamp = DateTime.Now, User_Id_Stamp = 0 },
                new Model.Account_Type { Id = 2, Name = "Active Account 2", Configuration = "", Processor_Id = 1, Time_Stamp = DateTime.Now, User_Id_Stamp = 0 }
            };

            _mockAccountTypeRef.Setup(at => at.List(It.IsAny<bool?>()))
                               .ReturnsAsync(expectedAccountTypes);

            // Act
            var result = await _accountType.List(false);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result, Is.EquivalentTo(expectedAccountTypes));
        }
    }
}