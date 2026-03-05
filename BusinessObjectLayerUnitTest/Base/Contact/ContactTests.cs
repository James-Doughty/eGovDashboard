using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BusinessObjectLayer.Tests
{
    [TestFixture]
    public class ContactTests
    {
        private Mock<DataAccessLayer.IContact> _mockDataAccessLayer;
        private Contact _contact;

        [SetUp]
        public void Setup()
        {
            _mockDataAccessLayer = new Mock<DataAccessLayer.IContact>();
            _contact = new Contact(_mockDataAccessLayer.Object);
        }

        [Test]
        public async Task Agency_Admin_ShouldReturnListOfContacts()
        {
            // Arrange
            var expectedContacts = new List<Model.Contact>
            {
                new Model.Contact { Id = 1, First = "Admin", Last = "One", Email = "admin1@example.com" },
                new Model.Contact { Id = 2, First = "Admin", Last = "Two", Email = "admin2@example.com" }
            };
            _mockDataAccessLayer
                .Setup(x => x.Agency_Admin(It.IsAny<int?>()))
                .ReturnsAsync(expectedContacts);

            // Act
            var result = await _contact.Agency_Admin(1);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null.");
            Assert.That(result.Count, Is.EqualTo(expectedContacts.Count), "Number of contacts should match.");
            Assert.That(result[0].Email, Is.EqualTo("admin1@example.com"), "First contact's email should match.");
        }

        [Test]
        public async Task By_Email_ShouldReturnContact()
        {
            // Arrange
            var email = "user@example.com";
            var expectedContact = new Model.Contact
            {
                Id = 1,
                First = "Test",
                Last = "User",
                Email = email,
                Phone = "123-456-7890"
            };
            _mockDataAccessLayer
                .Setup(x => x.By_Email(It.IsAny<string?>()))
                .ReturnsAsync(expectedContact);

            // Act
            var result = await _contact.By_Email(email);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null.");
            Assert.That(result.Email, Is.EqualTo(email), "Email should match.");
            Assert.That(result.Phone, Is.EqualTo("123-456-7890"), "Phone number should match.");
        }

        [Test]
        public async Task By_Id_ShouldReturnContact()
        {
            // Arrange
            var id = 1;
            var expectedContact = new Model.Contact
            {
                Id = id,
                First = "John",
                Last = "Doe",
                Email = "johndoe@example.com"
            };
            _mockDataAccessLayer
                .Setup(x => x.By_Id(It.IsAny<int?>()))
                .ReturnsAsync(expectedContact);

            // Act
            var result = await _contact.By_Id(id);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null.");
            Assert.That(result.Id, Is.EqualTo(id), "ID should match.");
            Assert.That(result.First, Is.EqualTo("John"), "First name should match.");
        }

        [Test]
        public async Task By_User_Id_ShouldReturnContact()
        {
            // Arrange
            var userId = 123;
            var expectedContact = new Model.Contact
            {
                Id = 1,
                User_Id = userId,
                First = "Jane",
                Last = "Smith"
            };
            _mockDataAccessLayer
                .Setup(x => x.By_User_Id(It.IsAny<int?>()))
                .ReturnsAsync(expectedContact);

            // Act
            var result = await _contact.By_User_Id(userId);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null.");
            Assert.That(result.User_Id, Is.EqualTo(userId), "User ID should match.");
            Assert.That(result.Last, Is.EqualTo("Smith"), "Last name should match.");
        }

        [Test]
        public async Task Save_ShouldReturnSavedContact()
        {
            // Arrange
            var contactData = new Model.Contact
            {
                First = "New",
                Last = "User",
                Email = "newuser@example.com",
                Phone = "987-654-3210",
                Address = "123 Main St",
                City = "Metropolis",
                State = "NY",
                Zip = "12345"
            };
            var savedContact = new Model.Contact
            {
                Id = 1,
                First = "New",
                Last = "User",
                Email = "newuser@example.com",
                Phone = "987-654-3210",
                Address = "123 Main St",
                City = "Metropolis",
                State = "NY",
                Zip = "12345"
            };
            _mockDataAccessLayer
                .Setup(x => x.Save(It.IsAny<Model.Contact>()))
                .ReturnsAsync(savedContact);

            // Act
            var result = await _contact.Save(contactData);

            // Assert
            Assert.That(result, Is.Not.Null, "Result should not be null.");
            Assert.That(result.Id, Is.EqualTo(savedContact.Id), "Saved contact ID should match.");
            Assert.That(result.Email, Is.EqualTo("newuser@example.com"), "Saved contact email should match.");
            Assert.That(result.Zip, Is.EqualTo("12345"), "Saved contact ZIP should match.");
        }
    }
}
