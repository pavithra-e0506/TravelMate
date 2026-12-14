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
            if (string.IsNullOrWhiteSpace(customer.FirstName) || string.IsNullOrWhiteSpace(customer.Email))
                throw new ArgumentException("First name and email are required.");
            _dao.Add(customer);
        }

        public void UpdateCustomer(Customer customer)
        {
            if (customer == null) throw new ArgumentException("Customer cannot be null.");
            if (string.IsNullOrWhiteSpace(customer.FirstName) || string.IsNullOrWhiteSpace(customer.Email))
                throw new ArgumentException("First name and email are required.");
            _dao.Update(customer);
        }

        public void DeleteCustomer(int id) => _dao.Delete(id);

        public void ValidateForInternationalTravel(Customer customer)
        {
            if (customer == null || string.IsNullOrWhiteSpace(customer.PassportNumber) ||
                !Regex.IsMatch(customer.PassportNumber.Trim(), @"^[A-Z0-9]{6,12}$"))
                throw new PassportValidationException("Passport must contain 6–12 uppercase letters or digits.");
        }
    }
}
