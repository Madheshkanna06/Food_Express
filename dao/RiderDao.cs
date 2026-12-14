namespace FoodExpress.Dao;
using FoodExpress.Model;
using FoodExpress.Util;
using Microsoft.Data.SqlClient;

public class RiderDao : IRiderDao
{
    private SqlConnection con = DBConnection.GetConnection();

    public Rider? GetRiderById(int riderId)
    {
        string query = "SELECT RiderID, FirstName, LastName, VehicleType, Status FROM Rider WHERE RiderID = @id";

        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@id", riderId);

        using SqlDataReader reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            return Rider.FromDatabase(
                Convert.ToInt32(reader["RiderID"]),
                reader["FirstName"].ToString()!,
                reader["LastName"].ToString()!,
                reader["VehicleType"].ToString()!,
                reader["Status"].ToString()!
            );
        }

        return null;
    }

    public List<Rider> GetAllRiders()
    {
        string query = "SELECT RiderID, FirstName, LastName, VehicleType, Status FROM Rider";

        using SqlCommand cmd = new SqlCommand(query, con);
        using SqlDataReader reader = cmd.ExecuteReader();

        List<Rider> riders = new();
        while (reader.Read())
        {
            Rider rider = Rider.FromDatabase(
                Convert.ToInt32(reader["RiderID"]),
                reader["FirstName"].ToString()!,
                reader["LastName"].ToString()!,
                reader["VehicleType"].ToString()!,
                reader["Status"].ToString()!
            );
            riders.Add(rider);
        }

        return riders;
    }

    public bool AddRider(Rider riderData)
    {
        string query = "INSERT INTO Rider (FirstName, LastName, VehicleType, Status) VALUES (@firstName, @lastName, @vehicleType, @status)";

        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@firstName", riderData.FirstName);
        cmd.Parameters.AddWithValue("@lastName", riderData.LastName);
        cmd.Parameters.AddWithValue("@vehicleType", riderData.VehicleType);
        cmd.Parameters.AddWithValue("@status", riderData.Status);

        int rows = cmd.ExecuteNonQuery();

        return rows == 1;
    }

    public bool UpdateRider(Rider riderData)
    {
        string query = "UPDATE Rider SET FirstName = @firstName, LastName = @lastName, VehicleType = @vehicleType, Status = @status WHERE RiderID = @id;";

        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@firstName", riderData.FirstName);
        cmd.Parameters.AddWithValue("@lastName", riderData.LastName);
        cmd.Parameters.AddWithValue("@vehicleType", riderData.VehicleType);
        cmd.Parameters.AddWithValue("@status", riderData.Status);
        cmd.Parameters.AddWithValue("@id", riderData.RiderID);

        int rows = cmd.ExecuteNonQuery();

        return rows == 1;
    }

    public bool DeleteRider(int riderId)
    {
        string query = "DELETE FROM Rider WHERE RiderID = @id;";

        using SqlCommand cmd = new SqlCommand(query, con);
        cmd.Parameters.AddWithValue("@id", riderId);

        int rows = cmd.ExecuteNonQuery();

        return rows == 1;
    }
}
