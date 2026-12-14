namespace FoodExpress.Dao;
using FoodExpress.Model;
using FoodExpress.Util;
using Microsoft.Data.SqlClient;

public class RestaurantDao : IRestaurantDao
{
    private SqlConnection con = DBConnection.GetConnection();

    public Restaurant? GetRestaurantById(int restaurantId)
    {
        string query = "SELECT RestaurantID, Name, Cuisine, City, CapacityPerHour FROM Restaurant WHERE RestaurantID = @id";

        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@id", restaurantId);

        using SqlDataReader reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            return new Restaurant(
                Convert.ToInt32(reader["RestaurantID"]),
                reader["Name"].ToString()!,
                reader["Cuisine"].ToString()!,
                reader["City"].ToString()!,
                Convert.ToInt32(reader["CapacityPerHour"])
            );
        }

        return null;
    }

    public List<Restaurant> GetAllRestaurants()
    {
        string query = "SELECT RestaurantID, Name, Cuisine, City, CapacityPerHour FROM Restaurant";

        using SqlCommand cmd = new SqlCommand(query, con);
        using SqlDataReader reader = cmd.ExecuteReader();

        List<Restaurant> restaurants = new();
        while (reader.Read())
        {
            Restaurant restaurant = new Restaurant(
                Convert.ToInt32(reader["RestaurantID"]),
                reader["Name"].ToString()!,
                reader["Cuisine"].ToString()!,
                reader["City"].ToString()!,
                Convert.ToInt32(reader["CapacityPerHour"])
            );
            restaurants.Add(restaurant);
        }

        return restaurants;
    }

    public bool AddRestaurant(Restaurant restaurantData)
    {
        string query = "INSERT INTO Restaurant (Name, Cuisine, City, CapacityPerHour) VALUES (@name, @cuisine, @city, @capacityPerHour)";

        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@name", restaurantData.Name);
        cmd.Parameters.AddWithValue("@cuisine", restaurantData.Cuisine);
        cmd.Parameters.AddWithValue("@city", restaurantData.City);
        cmd.Parameters.AddWithValue("@capacityPerHour", restaurantData.CapacityPerHour);

        int rows = cmd.ExecuteNonQuery();

        return rows == 1;
    }

    public bool UpdateRestaurant(Restaurant restaurantData)
    {
        string query = "UPDATE Restaurant SET Name = @name, Cuisine = @cuisine, City = @city, CapacityPerHour = @capacityPerHour WHERE RestaurantID = @id;";

        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@name", restaurantData.Name);
        cmd.Parameters.AddWithValue("@cuisine", restaurantData.Cuisine);
        cmd.Parameters.AddWithValue("@city", restaurantData.City);
        cmd.Parameters.AddWithValue("@capacityPerHour", restaurantData.CapacityPerHour);
        cmd.Parameters.AddWithValue("@id", restaurantData.RestaurantID);

        int rows = cmd.ExecuteNonQuery();

        return rows == 1;
    }

    public bool DeleteRestaurant(int restaurantId)
    {
        string query = "DELETE FROM Restaurant WHERE RestaurantID = @id;";

        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@id", restaurantId);

        int rows = cmd.ExecuteNonQuery();

        return rows == 1;
    }
}
