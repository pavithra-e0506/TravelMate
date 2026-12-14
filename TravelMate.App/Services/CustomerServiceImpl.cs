using System.Text.RegularExpressions;
using TravelMate.App.Dao;
using TravelMate.App.Entity;
using TravelMate.App.Exceptions;

namespace TravelMate.App.Services
{
    public class CustomerServiceImpl : ICustomerService
    {
        private readonly ICustomerDao _dao;
        public CustomerServiceImpl(ICustomerDao dao) => _dao = dao;

        public Customer GetCustomerById(int id) => _dao.GetById(id);
        public List<Customer> GetAllCustomers() => _dao.GetAll();

        public void AddCustomer(Customer customer)
        {
            if (customer == null) throw new ArgumentException("Customer cannot be null.");
            ValidateCustomerFields(customer);
            _dao.Add(customer);
        }

        public void UpdateCustomer(Customer customer)
        {
            if (customer == null) throw new ArgumentException("Customer cannot be null.");
            ValidateCustomerFields(customer);
            _dao.Update(customer);
        }

        public void DeleteCustomer(int id) => _dao.Delete(id);

        public void ValidateForInternationalTravel(Customer customer)
        {
            if (customer == null || string.IsNullOrWhiteSpace(customer.PassportNumber) ||
                !Regex.IsMatch(customer.PassportNumber.Trim(), @"^[A-Z0-9]{6,12}$"))
                throw new PassportValidationException("Passport must contain 6–12 uppercase letters or digits.");
        }

        private static void ValidateCustomerFields(Customer customer)
        {
            if (string.IsNullOrWhiteSpace(customer.FirstName) || string.IsNullOrWhiteSpace(customer.LastName))
                throw new ArgumentException("Customer name fields are required.");
            if (string.IsNullOrWhiteSpace(customer.Email) ||
                !Regex.IsMatch(customer.Email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ArgumentException("A valid email address is required.");
        }
    }
}
