namespace FoodExpress.Dao;
using FoodExpress.Model;
using FoodExpress.Util;
using Microsoft.Data.SqlClient;

public class ReportDao : IReportDao
{
    private SqlConnection con = DBConnection.GetConnection();

    public List<TopSellingItemReport> GetTopSellingItems(int topN)
    {
        if (topN <= 0)
        {
            return new List<TopSellingItemReport>();
        }

        string query = @"
            SELECT TOP (@topN)
                   mi.ItemID, mi.RestaurantID, mi.ItemName, mi.Price,
                   SUM(oi.Quantity) AS TotalQuantity
            FROM OrderItem oi
            INNER JOIN MenuItem mi ON oi.ItemID = mi.ItemID
            GROUP BY mi.ItemID, mi.RestaurantID, mi.ItemName, mi.Price
            ORDER BY TotalQuantity DESC, mi.ItemName ASC;";

        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@topN", topN);

        using SqlDataReader reader = cmd.ExecuteReader();
        List<TopSellingItemReport> results = new();

        while (reader.Read())
        {
            MenuItem item = new MenuItem(
                Convert.ToInt32(reader["ItemID"]),
                Convert.ToInt32(reader["RestaurantID"]),
                reader["ItemName"].ToString()!,
                Convert.ToDecimal(reader["Price"])
            );

            results.Add(new TopSellingItemReport(
                item,
                Convert.ToInt32(reader["TotalQuantity"])
            ));
        }

        return results;
    }

    public List<BusiestRestaurantReport> GetBusiestRestaurants(int topN)
    {
        if (topN <= 0)
        {
            return new List<BusiestRestaurantReport>();
        }

        string query = @"
            SELECT TOP (@topN)
                   r.RestaurantID, r.Name, r.Cuisine, r.City, r.CapacityPerHour,
                   COUNT(o.OrderID) AS OrderCount
            FROM [Order] o
            INNER JOIN Restaurant r ON o.RestaurantID = r.RestaurantID
            GROUP BY r.RestaurantID, r.Name, r.Cuisine, r.City, r.CapacityPerHour
            ORDER BY OrderCount DESC, r.Name ASC;";

        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@topN", topN);

        using SqlDataReader reader = cmd.ExecuteReader();
        List<BusiestRestaurantReport> results = new();

        while (reader.Read())
        {
            Restaurant restaurant = new Restaurant(
                Convert.ToInt32(reader["RestaurantID"]),
                reader["Name"].ToString()!,
                reader["Cuisine"].ToString()!,
                reader["City"].ToString()!,
                Convert.ToInt32(reader["CapacityPerHour"])
            );

            results.Add(new BusiestRestaurantReport(
                restaurant,
                Convert.ToInt32(reader["OrderCount"])
            ));
        }

        return results;
    }

    public List<AverageDeliveryTimeReport> GetAverageDeliveryTimeByRestaurant()
    {
        string query = @"
            SELECT r.RestaurantID, r.Name, r.Cuisine, r.City, r.CapacityPerHour,
                   COUNT(o.OrderID) AS DeliveredCount,
                   AVG(CAST(CASE
                       WHEN DATEDIFF(MINUTE, o.OrderDate, GETDATE()) < 0 THEN 0
                       ELSE DATEDIFF(MINUTE, o.OrderDate, GETDATE())
                   END AS FLOAT)) AS AverageMinutes
            FROM [Order] o
            INNER JOIN Restaurant r ON o.RestaurantID = r.RestaurantID
            WHERE UPPER(o.Status) = 'DELIVERED'
            GROUP BY r.RestaurantID, r.Name, r.Cuisine, r.City, r.CapacityPerHour
            ORDER BY AverageMinutes ASC;";

        using SqlCommand cmd = new SqlCommand(query, con);
        using SqlDataReader reader = cmd.ExecuteReader();

        List<AverageDeliveryTimeReport> results = new();
        while (reader.Read())
        {
            Restaurant restaurant = new Restaurant(
                Convert.ToInt32(reader["RestaurantID"]),
                reader["Name"].ToString()!,
                reader["Cuisine"].ToString()!,
                reader["City"].ToString()!,
                Convert.ToInt32(reader["CapacityPerHour"])
            );

            results.Add(new AverageDeliveryTimeReport(
                restaurant,
                Convert.ToDouble(reader["AverageMinutes"]),
                Convert.ToInt32(reader["DeliveredCount"])
            ));
        }

        return results;
    }

    public List<Rider> GetIdleRiders(int thresholdMinutes = 0)
    {
        string query = thresholdMinutes > 0
            ? @"
                SELECT r.RiderID, r.FirstName, r.LastName, r.VehicleType, r.Status
                FROM Rider r
                WHERE UPPER(r.Status) = 'AVAILABLE'
                  AND NOT EXISTS (
                      SELECT 1 FROM [Order] o
                      WHERE o.RiderID = r.RiderID
                        AND (UPPER(o.Status) NOT IN ('DELIVERED', 'CANCELLED')
                             OR DATEDIFF(MINUTE, o.OrderDate, GETDATE()) < @thresholdMinutes)
                  );"
            : @"
                SELECT r.RiderID, r.FirstName, r.LastName, r.VehicleType, r.Status
                FROM Rider r
                WHERE UPPER(r.Status) = 'AVAILABLE'
                  AND NOT EXISTS (
                      SELECT 1 FROM [Order] o
                      WHERE o.RiderID = r.RiderID
                        AND UPPER(o.Status) NOT IN ('DELIVERED', 'CANCELLED')
                  );";

        using SqlCommand cmd = new SqlCommand(query, con);
        if (thresholdMinutes > 0)
        {
            cmd.Parameters.AddWithValue("@thresholdMinutes", thresholdMinutes);
        }

        using SqlDataReader reader = cmd.ExecuteReader();
        List<Rider> riders = new();

        while (reader.Read())
        {
            riders.Add(Rider.FromDatabase(
                Convert.ToInt32(reader["RiderID"]),
                reader["FirstName"].ToString()!,
                reader["LastName"].ToString()!,
                reader["VehicleType"].ToString()!,
                reader["Status"].ToString()!
            ));
        }

        return riders;
    }

    public List<RestaurantRevenueReport> GetRevenueByRestaurant()
    {
        string query = @"
            SELECT r.RestaurantID, r.Name, r.Cuisine, r.City, r.CapacityPerHour,
                   SUM(o.TotalAmount) AS TotalRevenue
            FROM [Order] o
            INNER JOIN Restaurant r ON o.RestaurantID = r.RestaurantID
            GROUP BY r.RestaurantID, r.Name, r.Cuisine, r.City, r.CapacityPerHour
            ORDER BY TotalRevenue DESC, r.Name ASC;";

        using SqlCommand cmd = new SqlCommand(query, con);
        using SqlDataReader reader = cmd.ExecuteReader();

        List<RestaurantRevenueReport> results = new();
        while (reader.Read())
        {
            Restaurant restaurant = new Restaurant(
                Convert.ToInt32(reader["RestaurantID"]),
                reader["Name"].ToString()!,
                reader["Cuisine"].ToString()!,
                reader["City"].ToString()!,
                Convert.ToInt32(reader["CapacityPerHour"])
            );

            results.Add(new RestaurantRevenueReport(
                restaurant,
                Convert.ToDecimal(reader["TotalRevenue"])
            ));
        }

        return results;
    }

    public List<FrequentCustomerReport> GetFrequentCustomers(int minOrders)
    {
        string query = @"
            SELECT c.CustomerID, c.FirstName, c.LastName, c.Phone, c.Address,
                   COUNT(o.OrderID) AS OrderCount
            FROM [Order] o
            INNER JOIN Customer c ON o.CustomerID = c.CustomerID
            GROUP BY c.CustomerID, c.FirstName, c.LastName, c.Phone, c.Address
            HAVING COUNT(o.OrderID) > @minOrders
            ORDER BY OrderCount DESC, c.FirstName ASC, c.LastName ASC;";

        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@minOrders", minOrders);

        using SqlDataReader reader = cmd.ExecuteReader();
        List<FrequentCustomerReport> results = new();

        while (reader.Read())
        {
            Customer customer = new Customer(
                reader["FirstName"].ToString()!,
                reader["LastName"].ToString()!,
                reader["Phone"].ToString()!,
                Convert.ToInt32(reader["CustomerID"]),
                reader["Address"].ToString()!
            );

            results.Add(new FrequentCustomerReport(
                customer,
                Convert.ToInt32(reader["OrderCount"])
            ));
        }

        return results;
    }
}
