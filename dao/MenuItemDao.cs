namespace FoodExpress.Dao;
using FoodExpress.Model;
using FoodExpress.Util;
using Microsoft.Data.SqlClient;

public class MenuItemDao : IMenuItemDao
{
    private SqlConnection con = DBConnection.GetConnection();

    public MenuItem? GetMenuItemById(int menuItemId)
    {
        string query = "SELECT ItemID, RestaurantID, ItemName, Price FROM MenuItem WHERE ItemID = @id";

        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@id", menuItemId);

        using SqlDataReader reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            return new MenuItem(
                Convert.ToInt32(reader["ItemID"]),
                Convert.ToInt32(reader["RestaurantID"]),
                reader["ItemName"].ToString()!,
                Convert.ToDecimal(reader["Price"])
            );
        }

        return null;
    }

    public List<MenuItem> GetAllMenuItems()
    {
        string query = "SELECT ItemID, RestaurantID, ItemName, Price FROM MenuItem";

        using SqlCommand cmd = new SqlCommand(query, con);
        using SqlDataReader reader = cmd.ExecuteReader();

        List<MenuItem> menuItems = new();
        while (reader.Read())
        {
            MenuItem menuItem = new MenuItem(
                Convert.ToInt32(reader["ItemID"]),
                Convert.ToInt32(reader["RestaurantID"]),
                reader["ItemName"].ToString()!,
                Convert.ToDecimal(reader["Price"])
            );
            menuItems.Add(menuItem);
        }

        return menuItems;
    }

    public bool AddMenuItem(MenuItem menuItemData)
    {
        string query = "INSERT INTO MenuItem (RestaurantID, ItemName, Price) VALUES (@restaurantId, @itemName, @price)";

        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@restaurantId", menuItemData.RestaurantID);
        cmd.Parameters.AddWithValue("@itemName", menuItemData.Name);
        cmd.Parameters.AddWithValue("@price", menuItemData.Price);

        int rows = cmd.ExecuteNonQuery();

        return rows == 1;
    }

    public bool UpdateMenuItem(MenuItem menuItemData)
    {
        string query = "UPDATE MenuItem SET RestaurantID = @restaurantId, ItemName = @itemName, Price = @price WHERE ItemID = @id;";

        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@restaurantId", menuItemData.RestaurantID);
        cmd.Parameters.AddWithValue("@itemName", menuItemData.Name);
        cmd.Parameters.AddWithValue("@price", menuItemData.Price);
        cmd.Parameters.AddWithValue("@id", menuItemData.MenuItemID);

        int rows = cmd.ExecuteNonQuery();

        return rows == 1;
    }

    public bool DeleteMenuItem(int menuItemId)
    {
        string query = "DELETE FROM MenuItem WHERE ItemID = @id;";

        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@id", menuItemId);

        int rows = cmd.ExecuteNonQuery();

        return rows == 1;
    }
}
