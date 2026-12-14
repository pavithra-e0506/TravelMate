using Moq;
using NUnit.Framework;
using TravelMate.App.Dao;
using TravelMate.App.Entity;
using TravelMate.App.Exceptions;
using TravelMate.App.Services;

namespace TravelMate.Tests;

[TestFixture]
public class CustomerServiceTests
{
    private Mock<ICustomerDao> dao = null!;
    private CustomerServiceImpl service = null!;

    [SetUp]
    public void SetUp()
    {
        dao = new Mock<ICustomerDao>();
        service = new CustomerServiceImpl(dao.Object);
    }

    [Test]
    public void AddCustomer_ValidCustomer_DaoAssignsId()
    {
        var customer = new Customer(0, "Aarav", "Sharma", "aarav@example.com", "A123456");
        dao.Setup(d => d.Add(It.IsAny<Customer>())).Callback<Customer>(c => c.CustomerID = 101);
        service.AddCustomer(customer);
        Assert.That(customer.CustomerID, Is.EqualTo(101));
        dao.Verify(d => d.Add(customer), Times.Once);
    }

    [TestCase("A123456")]
    [TestCase("123456")]
    [TestCase("ABCDEF123456")]
    public void ValidatePassport_ValidFormat_DoesNotThrow(string passport)
    {
        var customer = new Customer(1, "A", "B", "a@b.com", passport);
        Assert.DoesNotThrow(() => service.ValidateForInternationalTravel(customer));
        dao.VerifyNoOtherCalls();
    }

    [TestCase("")]
    [TestCase("ABC")]
    [TestCase("ABC@123")]
    [TestCase("abcdefghijklmn")]
    [TestCase("ABC 123")]
    public void ValidatePassport_InvalidFormat_ThrowsAndSkipsDao(string passport)
    {
        var customer = new Customer(1, "A", "B", "a@b.com", passport);
        Assert.Throws<PassportValidationException>(() => service.ValidateForInternationalTravel(customer));
        dao.Verify(d => d.Add(It.IsAny<Customer>()), Times.Never);
    }

    [TestCase("", "Sharma", "a@b.com")]
    [TestCase("Aarav", "", "a@b.com")]
    [TestCase("Aarav", "Sharma", "")]
    [TestCase("Aarav", "Sharma", "invalid-email")]
    public void AddCustomer_MissingOrInvalidFields_ThrowsArgumentException(string first, string last, string email)
    {
        var customer = new Customer(0, first, last, email, null);
        Assert.Throws<ArgumentException>(() => service.AddCustomer(customer));
        dao.Verify(d => d.Add(It.IsAny<Customer>()), Times.Never);
    }

    [Test]
    public void GetCustomerById_Found_ReturnsMockedCustomer()
    {
        var customer = new Customer(7, "A", "B", "a@b.com", "A123456");
        dao.Setup(d => d.GetById(7)).Returns(customer);
        Assert.That(service.GetCustomerById(7), Is.SameAs(customer));
    }

    [Test]
    public void GetCustomerById_NotFound_PropagatesKeyNotFound()
    {
        dao.Setup(d => d.GetById(99)).Throws(new KeyNotFoundException("missing"));
        Assert.Throws<KeyNotFoundException>(() => service.GetCustomerById(99));
    }

    [Test]
    public void GetAllCustomers_ReturnsDaoList()
    {
        dao.Setup(d => d.GetAll()).Returns(new List<Customer> { new(1, "A", "B", "a@b.com", null) });
        Assert.That(service.GetAllCustomers().Count, Is.EqualTo(1));
    }

    [Test]
    public void UpdateAndDeleteCustomer_DelegateToDao()
    {
        var customer = new Customer(7, "A", "B", "a@b.com", "A123456");
        service.UpdateCustomer(customer);
        service.DeleteCustomer(7);
        dao.Verify(d => d.Update(customer), Times.Once);
        dao.Verify(d => d.Delete(7), Times.Once);
    }
}
