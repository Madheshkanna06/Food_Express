using FoodExpress.Model;

public interface ICustomerService
{
    Customer? GetCustomerById(int id);

    List<Customer> GetAllCustomers();

    void AddCustomer(Customer customer);

    void UpdateCustomer(Customer customer);

    void DeleteCustomer(int id);

    string GetCustomerFullName(int customerId);

    void PlaceOrder(Customer customer, Order order);
}