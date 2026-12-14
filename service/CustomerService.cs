using FoodExpress.Model;
using FoodExpress.Dao;

internal class CustomerService: ICustomerService
{
    private readonly ICustomerDao dao;

    public CustomerService()
    {
        dao = new CustomerDao();
    }

    public CustomerService(ICustomerDao customerDao)
    {
        dao = customerDao ?? throw new ArgumentNullException(nameof(customerDao));
    }
    public Customer? GetCustomerById(int id)
    {
        Customer? customer=dao.GetCustomerById(id);
        if(customer is null)
        {
            throw new NullReferenceException("Customer is Not Found");
        }
        return customer;
    }
    public List<Customer> GetAllCustomers()
    {
        List<Customer> customers=dao.GetAllCustomers();
        if(customers is null)
        {
            throw new NullReferenceException("No Customer in the DB");
        }
        return customers;
    }
    public void AddCustomer(Customer customer)
    {
        if (dao.AddCustomer(customer))
        {
            Console.WriteLine("Customer Added Successfully");
        }
        else
        {
            Console.Write("Internal Error");
        }
    }
    public void UpdateCustomer(Customer customer)
    {
        if (dao.UpdateCustomer(customer))
        {
            Console.WriteLine("Customer Updated Successfully");
        }
        else
        {
            Console.Write("Internal Error");
        }
    }
    public void DeleteCustomer(int id)
    {
        if (dao.DeleteCustomer(id))
        {
            Console.WriteLine("Customer Deleted Successfully");
        }
        else
        {
            Console.Write("Internal Error");
        }
    }

    public string GetCustomerFullName(int customerId)
    {
        Customer customer = GetCustomerById(customerId)!;
        return customer.GetFullName();
    }

    public void PlaceOrder(Customer customer, Order order)
    {
        ArgumentNullException.ThrowIfNull(customer);
        ArgumentNullException.ThrowIfNull(order);
        customer.PlaceOrder(order);
    }
}