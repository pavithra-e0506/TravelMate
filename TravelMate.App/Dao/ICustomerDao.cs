using TravelMate.App.Entity;

namespace TravelMate.App.Dao
{
    public interface ICustomerDao
    {
        Customer GetById(int customerId);
        List<Customer> GetAll();
        void Add(Customer customer);
        void Update(Customer customer);
        void Delete(int customerId);
    }
}
