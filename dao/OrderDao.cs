namespace FoodExpress.Dao;
using FoodExpress.Exceptions;
using FoodExpress.Model;
using FoodExpress.Util;
using Microsoft.Data.SqlClient;

public class OrderDao : IOrderDao
{
    private SqlConnection con = DBConnection.GetConnection();

    private const string BaseOrderSelect = @"
        SELECT o.OrderID, o.OrderDate, o.Status AS OrderStatus, o.TotalAmount,
               c.CustomerID, c.FirstName AS CustomerFirstName, c.LastName AS CustomerLastName,
               c.Phone AS CustomerPhone, c.Address AS CustomerAddress,
               res.RestaurantID, res.Name AS RestaurantName, res.Cuisine AS RestaurantCuisine,
               res.City AS RestaurantCity, res.CapacityPerHour AS RestaurantCapacity,
               r.RiderID, r.FirstName AS RiderFirstName, r.LastName AS RiderLastName,
               r.VehicleType AS RiderVehicleType, r.Status AS RiderStatus
        FROM [Order] o
        INNER JOIN Customer c ON o.CustomerID = c.CustomerID
        INNER JOIN Restaurant res ON o.RestaurantID = res.RestaurantID
        LEFT JOIN Rider r ON o.RiderID = r.RiderID";

    public Order? GetOrderById(int orderId)
    {
        string query = $"{BaseOrderSelect} WHERE o.OrderID = @id";

        (int OrderID, Customer Customer, Restaurant Restaurant, Rider? Rider, DateTime OrderDate, string Status, decimal TotalAmount)? row = null;

        using (SqlCommand cmd = new SqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@id", orderId);

            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                row = ReadOrderHeader(reader);
            }
        }

        if (row == null)
        {
            throw new OrderNotFoundException($"Order with ID {orderId} was not found.");
        }

        List<OrderItem> items = GetOrderItemsByOrderId(row.Value.OrderID);

        return Order.FromDatabase(
            row.Value.OrderID,
            row.Value.Customer,
            row.Value.Restaurant,
            items,
            row.Value.Rider,
            row.Value.OrderDate,
            row.Value.Status,
            row.Value.TotalAmount
        );
    }

    public List<Order> GetAllOrders()
    {
        var headers = new List<(int OrderID, Customer Customer, Restaurant Restaurant, Rider? Rider, DateTime OrderDate, string Status, decimal TotalAmount)>();

        using (SqlCommand cmd = new SqlCommand(BaseOrderSelect, con))
        using (SqlDataReader reader = cmd.ExecuteReader())
        {
            while (reader.Read())
            {
                headers.Add(ReadOrderHeader(reader));
            }
        }

        Dictionary<int, List<OrderItem>> itemsByOrder = GetAllOrderItemsGrouped();
        List<Order> orders = new();

        foreach (var header in headers)
        {
            List<OrderItem> items = itemsByOrder.TryGetValue(header.OrderID, out var list)
                ? list
                : new List<OrderItem>();

            orders.Add(Order.FromDatabase(
                header.OrderID,
                header.Customer,
                header.Restaurant,
                items,
                header.Rider,
                header.OrderDate,
                header.Status,
                header.TotalAmount
            ));
        }

        return orders;
    }

    public bool AddOrder(Order orderData)
    {
        using SqlTransaction transaction = con.BeginTransaction();
        try
        {
            string insertOrderQuery = @"
                INSERT INTO [Order] (CustomerID, RestaurantID, RiderID, OrderDate, Status, TotalAmount)
                OUTPUT INSERTED.OrderID
                VALUES (@customerId, @restaurantId, @riderId, @orderDate, @status, @totalAmount);";

            int newOrderId;
            using (SqlCommand cmd = new SqlCommand(insertOrderQuery, con, transaction))
            {
                cmd.Parameters.AddWithValue("@customerId", orderData.Customer.CustomerID);
                cmd.Parameters.AddWithValue("@restaurantId", orderData.Restaurant.RestaurantID);
                cmd.Parameters.AddWithValue("@riderId", (object?)orderData.Rider?.RiderID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@orderDate", orderData.OrderDate);
                cmd.Parameters.AddWithValue("@status", orderData.Status);
                cmd.Parameters.AddWithValue("@totalAmount", orderData.CalculateTotal());

                object? result = cmd.ExecuteScalar();
                newOrderId = Convert.ToInt32(result);
            }

            orderData.OrderID = newOrderId;

            if (orderData.Items != null)
            {
                string insertItemQuery = "INSERT INTO OrderItem (OrderID, ItemID, Quantity) VALUES (@orderId, @itemId, @quantity);";

                foreach (OrderItem item in orderData.Items)
                {
                    item.OrderID = newOrderId;

                    using SqlCommand itemCmd = new SqlCommand(insertItemQuery, con, transaction);
                    itemCmd.Parameters.AddWithValue("@orderId", newOrderId);
                    itemCmd.Parameters.AddWithValue("@itemId", item.MenuItem.MenuItemID);
                    itemCmd.Parameters.AddWithValue("@quantity", item.Quantity);
                    itemCmd.ExecuteNonQuery();
                }
            }

            transaction.Commit();
            return newOrderId > 0;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public bool UpdateOrder(Order orderData)
    {
        string query = @"
            UPDATE [Order]
            SET CustomerID = @customerId,
                RestaurantID = @restaurantId,
                RiderID = @riderId,
                OrderDate = @orderDate,
                Status = @status,
                TotalAmount = @totalAmount
            WHERE OrderID = @id;";

        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@customerId", orderData.Customer.CustomerID);
        cmd.Parameters.AddWithValue("@restaurantId", orderData.Restaurant.RestaurantID);
        cmd.Parameters.AddWithValue("@riderId", (object?)orderData.Rider?.RiderID ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@orderDate", orderData.OrderDate);
        cmd.Parameters.AddWithValue("@status", orderData.Status);
        cmd.Parameters.AddWithValue("@totalAmount", orderData.CalculateTotal());
        cmd.Parameters.AddWithValue("@id", orderData.OrderID);

        int rows = cmd.ExecuteNonQuery();

        return rows == 1;
    }

    public bool DeleteOrder(int orderId)
    {
        using SqlTransaction transaction = con.BeginTransaction();
        try
        {
            string deleteItemsQuery = "DELETE FROM OrderItem WHERE OrderID = @id;";
            using (SqlCommand itemCmd = new SqlCommand(deleteItemsQuery, con, transaction))
            {
                itemCmd.Parameters.AddWithValue("@id", orderId);
                itemCmd.ExecuteNonQuery();
            }

            string deleteOrderQuery = "DELETE FROM [Order] WHERE OrderID = @id;";
            int rows;
            using (SqlCommand orderCmd = new SqlCommand(deleteOrderQuery, con, transaction))
            {
                orderCmd.Parameters.AddWithValue("@id", orderId);
                rows = orderCmd.ExecuteNonQuery();
            }

            transaction.Commit();
            return rows == 1;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    private static (int OrderID, Customer Customer, Restaurant Restaurant, Rider? Rider, DateTime OrderDate, string Status, decimal TotalAmount) ReadOrderHeader(SqlDataReader reader)
    {
        int orderId = Convert.ToInt32(reader["OrderID"]);

        Customer customer = new Customer(
            reader["CustomerFirstName"].ToString()!,
            reader["CustomerLastName"].ToString()!,
            reader["CustomerPhone"].ToString()!,
            Convert.ToInt32(reader["CustomerID"]),
            reader["CustomerAddress"].ToString()!
        );

        Restaurant restaurant = new Restaurant(
            Convert.ToInt32(reader["RestaurantID"]),
            reader["RestaurantName"].ToString()!,
            reader["RestaurantCuisine"].ToString()!,
            reader["RestaurantCity"].ToString()!,
            Convert.ToInt32(reader["RestaurantCapacity"])
        );

        Rider? rider = null;
        if (reader["RiderID"] != DBNull.Value)
        {
            rider = Rider.FromDatabase(
                Convert.ToInt32(reader["RiderID"]),
                reader["RiderFirstName"].ToString()!,
                reader["RiderLastName"].ToString()!,
                reader["RiderVehicleType"].ToString()!,
                reader["RiderStatus"].ToString()!
            );
        }

        DateTime orderDate = Convert.ToDateTime(reader["OrderDate"]);
        string status = reader["OrderStatus"].ToString()!;
        decimal totalAmount = Convert.ToDecimal(reader["TotalAmount"]);

        return (orderId, customer, restaurant, rider, orderDate, status, totalAmount);
    }

    private List<OrderItem> GetOrderItemsByOrderId(int orderId)
    {
        string query = @"
            SELECT oi.OrderItemID, oi.OrderID, oi.ItemID, oi.Quantity,
                   mi.RestaurantID, mi.ItemName, mi.Price
            FROM OrderItem oi
            INNER JOIN MenuItem mi ON oi.ItemID = mi.ItemID
            WHERE oi.OrderID = @orderId";

        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@orderId", orderId);

        using SqlDataReader reader = cmd.ExecuteReader();
        List<OrderItem> items = new();

        while (reader.Read())
        {
            MenuItem menuItem = new MenuItem(
                Convert.ToInt32(reader["ItemID"]),
                Convert.ToInt32(reader["RestaurantID"]),
                reader["ItemName"].ToString()!,
                Convert.ToDecimal(reader["Price"])
            );

            items.Add(new OrderItem(
                Convert.ToInt32(reader["OrderItemID"]),
                Convert.ToInt32(reader["OrderID"]),
                menuItem,
                Convert.ToInt32(reader["Quantity"])
            ));
        }

        return items;
    }

    private Dictionary<int, List<OrderItem>> GetAllOrderItemsGrouped()
    {
        string query = @"
            SELECT oi.OrderItemID, oi.OrderID, oi.ItemID, oi.Quantity,
                   mi.RestaurantID, mi.ItemName, mi.Price
            FROM OrderItem oi
            INNER JOIN MenuItem mi ON oi.ItemID = mi.ItemID";

        using SqlCommand cmd = new SqlCommand(query, con);
        using SqlDataReader reader = cmd.ExecuteReader();

        Dictionary<int, List<OrderItem>> grouped = new();
        while (reader.Read())
        {
            int orderId = Convert.ToInt32(reader["OrderID"]);
            MenuItem menuItem = new MenuItem(
                Convert.ToInt32(reader["ItemID"]),
                Convert.ToInt32(reader["RestaurantID"]),
                reader["ItemName"].ToString()!,
                Convert.ToDecimal(reader["Price"])
            );

            OrderItem item = new OrderItem(
                Convert.ToInt32(reader["OrderItemID"]),
                orderId,
                menuItem,
                Convert.ToInt32(reader["Quantity"])
            );

            if (!grouped.TryGetValue(orderId, out List<OrderItem>? list))
            {
                list = new List<OrderItem>();
                grouped[orderId] = list;
            }
            list.Add(item);
        }

        return grouped;
    }
}
