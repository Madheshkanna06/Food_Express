namespace FoodExpress.Dao;
using FoodExpress.Model;

public interface IRiderDao
{
    Rider? GetRiderById(int riderId);

    List<Rider> GetAllRiders();

    bool AddRider(Rider riderData);

    bool UpdateRider(Rider riderData);

    bool DeleteRider(int riderId);
}
