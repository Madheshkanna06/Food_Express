namespace FoodExpress.Dao;
using FoodExpress.Model;
using FoodExpress.Util;
using Microsoft.Data.SqlClient;

public class OrderItemDao : IOrderItemDao
{
    private SqlConnection con = DBConnection.GetConnection();

    public OrderItem? GetOrderItemById(int orderItemId)
    {
        string query = @"
            SELECT oi.OrderItemID, oi.OrderID, oi.ItemID, oi.Quantity,
                   mi.RestaurantID, mi.ItemName, mi.Price
            FROM OrderItem oi
            INNER JOIN MenuItem mi ON oi.ItemID = mi.ItemID
            WHERE oi.OrderItemID = @id";

        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@id", orderItemId);

        using SqlDataReader reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            MenuItem menuItem = new MenuItem(
                Convert.ToInt32(reader["ItemID"]),
                Convert.ToInt32(reader["RestaurantID"]),
                reader["ItemName"].ToString()!,
                Convert.ToDecimal(reader["Price"])
            );

            return new OrderItem(
                Convert.ToInt32(reader["OrderItemID"]),
                Convert.ToInt32(reader["OrderID"]),
                menuItem,
                Convert.ToInt32(reader["Quantity"])
            );
        }

        return null;
    }

    public List<OrderItem> GetAllOrderItems()
    {
        string query = @"
            SELECT oi.OrderItemID, oi.OrderID, oi.ItemID, oi.Quantity,
                   mi.RestaurantID, mi.ItemName, mi.Price
            FROM OrderItem oi
            INNER JOIN MenuItem mi ON oi.ItemID = mi.ItemID";

        using SqlCommand cmd = new SqlCommand(query, con);
        using SqlDataReader reader = cmd.ExecuteReader();

        List<OrderItem> orderItems = new();
        while (reader.Read())
        {
            MenuItem menuItem = new MenuItem(
                Convert.ToInt32(reader["ItemID"]),
                Convert.ToInt32(reader["RestaurantID"]),
                reader["ItemName"].ToString()!,
                Convert.ToDecimal(reader["Price"])
            );

            OrderItem orderItem = new OrderItem(
                Convert.ToInt32(reader["OrderItemID"]),
                Convert.ToInt32(reader["OrderID"]),
                menuItem,
                Convert.ToInt32(reader["Quantity"])
            );
            orderItems.Add(orderItem);
        }

        return orderItems;
    }

    public bool AddOrderItem(OrderItem orderItemData)
    {
        string query = "INSERT INTO OrderItem (OrderID, ItemID, Quantity) VALUES (@orderId, @itemId, @quantity)";

        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@orderId", orderItemData.OrderID);
        cmd.Parameters.AddWithValue("@itemId", orderItemData.MenuItem.MenuItemID);
        cmd.Parameters.AddWithValue("@quantity", orderItemData.Quantity);

        int rows = cmd.ExecuteNonQuery();

        return rows == 1;
    }

    public bool UpdateOrderItem(OrderItem orderItemData)
    {
        string query = "UPDATE OrderItem SET OrderID = @orderId, ItemID = @itemId, Quantity = @quantity WHERE OrderItemID = @id;";

        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@orderId", orderItemData.OrderID);
        cmd.Parameters.AddWithValue("@itemId", orderItemData.MenuItem.MenuItemID);
        cmd.Parameters.AddWithValue("@quantity", orderItemData.Quantity);
        cmd.Parameters.AddWithValue("@id", orderItemData.OrderItemID);

        int rows = cmd.ExecuteNonQuery();

        return rows == 1;
    }

    public bool DeleteOrderItem(int orderItemId)
    {
        string query = "DELETE FROM OrderItem WHERE OrderItemID = @id;";

        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@id", orderItemId);

        int rows = cmd.ExecuteNonQuery();

        return rows == 1;
    }
}
