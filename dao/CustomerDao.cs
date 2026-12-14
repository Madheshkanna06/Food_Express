
namespace FoodExpress.Dao;
using FoodExpress.Model;
using FoodExpress.Util;
using Microsoft.Data.SqlClient;

public class CustomerDao : ICustomerDao
{
    private SqlConnection con = DBConnection.GetConnection();
    
    public Customer? GetCustomerById(int id)
    {
        string query = "SELECT CustomerID, FirstName, LastName, Phone, Address FROM Customer WHERE CustomerID = @id";

        using SqlCommand cmd = new SqlCommand(query, con);

        cmd.Parameters.AddWithValue("@id", id);

        using SqlDataReader reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            return new Customer(
                reader["FirstName"].ToString()!,
                reader["LastName"].ToString()!,
                reader["Phone"].ToString()!,
                Convert.ToInt32(reader["CustomerID"]),
                reader["Address"].ToString()!
            );
        }

        return null;
    }
    public List<Customer> GetAllCustomers()
    {
        string query = "SELECT CustomerID, FirstName, LastName, Phone, Address FROM Customer";

        using SqlCommand cmd = new SqlCommand(query, con);
        using SqlDataReader reader = cmd.ExecuteReader();
        List<Customer> customers=new();
        Customer customer;
        while (reader.Read())
        {
            customer=new Customer(
                reader["FirstName"].ToString()!,
                reader["LastName"].ToString()!,
                reader["Phone"].ToString()!,
                Convert.ToInt32(reader["CustomerID"]),
                reader["Address"].ToString()!
            );
            customers.Add(customer);
        }
        return customers;
    }
    public bool AddCustomer(Customer customer)
    {
        string query = "INSERT INTO Customer (FirstName, LastName, Phone, Address) VALUES (@firstName, @lastName, @phone, @address)";

        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@firstName",customer.FirstName);
        cmd.Parameters.AddWithValue("@lastName",customer.LastName);
        cmd.Parameters.AddWithValue("@phone",customer.Phone);
        cmd.Parameters.AddWithValue("@address",customer.Address);

        int rows=cmd.ExecuteNonQuery();

        return rows==1;
    }
    public bool UpdateCustomer(Customer customer)
    {
       string query = "UPDATE Customer SET FirstName = @firstName, LastName = @lastName, Phone = @phone, Address = @address WHERE CustomerID = @id;";

        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@firstName",customer.FirstName);
        cmd.Parameters.AddWithValue("@lastName",customer.LastName);
        cmd.Parameters.AddWithValue("@phone",customer.Phone);
        cmd.Parameters.AddWithValue("@address",customer.Address);
        cmd.Parameters.AddWithValue("@id",customer.CustomerID);

        int rows=cmd.ExecuteNonQuery();

        return rows==1; 
    }
    public bool DeleteCustomer(int id)
    {
        string query = "DELETE FROM Customer WHERE CustomerID = @id;";

        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@id",id);
        

        int rows=cmd.ExecuteNonQuery();

        return rows==1; 
    }
}