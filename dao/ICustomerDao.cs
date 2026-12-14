
namespace FoodExpress.Dao;
using FoodExpress.Model;

public interface ICustomerDao
{
    Customer? GetCustomerById(int id);

    List<Customer> GetAllCustomers();

    bool AddCustomer(Customer customer);

    bool UpdateCustomer(Customer customer);

    bool DeleteCustomer(int id);
}