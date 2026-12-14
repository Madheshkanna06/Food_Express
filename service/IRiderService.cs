using FoodExpress.Model;

public interface IRiderService
{
    Rider? GetRiderById(int riderId);

    List<Rider> GetAllRiders();

    void AddRider(Rider riderData);

    void UpdateRider(Rider riderData);

    void DeleteRider(int riderId);

    string GetRiderFullName(int riderId);

    void AcceptOrder(Rider rider, Order order);

    void CompleteDelivery(Rider rider);
}
