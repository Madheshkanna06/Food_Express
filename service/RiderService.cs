using FoodExpress.Model;
using FoodExpress.Dao;

internal class RiderService : IRiderService
{
    private readonly IRiderDao dao;

    public RiderService()
    {
        dao = new RiderDao();
    }

    public RiderService(IRiderDao riderDao)
    {
        dao = riderDao ?? throw new ArgumentNullException(nameof(riderDao));
    }

    public Rider? GetRiderById(int riderId)
    {
        Rider? rider = dao.GetRiderById(riderId);
        if (rider is null)
        {
            throw new NullReferenceException("Rider is Not Found");
        }
        return rider;
    }

    public List<Rider> GetAllRiders()
    {
        List<Rider> riders = dao.GetAllRiders();
        if (riders is null)
        {
            throw new NullReferenceException("No Rider in the DB");
        }
        return riders;
    }

    public void AddRider(Rider riderData)
    {
        if (dao.AddRider(riderData))
        {
            Console.WriteLine("Rider Added Successfully");
        }
        else
        {
            Console.WriteLine("Internal Error");
        }
    }

    public void UpdateRider(Rider riderData)
    {
        if (dao.UpdateRider(riderData))
        {
            Console.WriteLine("Rider Updated Successfully");
        }
        else
        {
            Console.WriteLine("Internal Error");
        }
    }

    public void DeleteRider(int riderId)
    {
        if (dao.DeleteRider(riderId))
        {
            Console.WriteLine("Rider Deleted Successfully");
        }
        else
        {
            Console.WriteLine("Internal Error");
        }
    }

    public string GetRiderFullName(int riderId)
    {
        Rider rider = GetRiderById(riderId)!;
        return rider.GetFullName();
    }

    public void AcceptOrder(Rider rider, Order order)
    {
        ArgumentNullException.ThrowIfNull(rider);
        ArgumentNullException.ThrowIfNull(order);
        rider.AcceptOrder(order);
        dao.UpdateRider(rider);
    }

    public void CompleteDelivery(Rider rider)
    {
        ArgumentNullException.ThrowIfNull(rider);
        rider.CompleteDelivery();
        dao.UpdateRider(rider);
    }
}
