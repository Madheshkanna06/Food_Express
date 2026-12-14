using FoodExpress.Model;
using FoodExpress.Dao;

internal class RestaurantService : IRestaurantService
{
    private readonly IRestaurantDao dao;

    public RestaurantService()
    {
        dao = new RestaurantDao();
    }

    public RestaurantService(IRestaurantDao restaurantDao)
    {
        dao = restaurantDao ?? throw new ArgumentNullException(nameof(restaurantDao));
    }

    public Restaurant? GetRestaurantById(int restaurantId)
    {
        Restaurant? restaurant = dao.GetRestaurantById(restaurantId);
        if (restaurant is null)
        {
            throw new NullReferenceException("Restaurant is Not Found");
        }
        return restaurant;
    }

    public List<Restaurant> GetAllRestaurants()
    {
        List<Restaurant> restaurants = dao.GetAllRestaurants();
        if (restaurants is null)
        {
            throw new NullReferenceException("No Restaurant in the DB");
        }
        return restaurants;
    }

    public void AddRestaurant(Restaurant restaurantData)
    {
        if (dao.AddRestaurant(restaurantData))
        {
            Console.WriteLine("Restaurant Added Successfully");
        }
        else
        {
            Console.WriteLine("Internal Error");
        }
    }

    public void UpdateRestaurant(Restaurant restaurantData)
    {
        if (dao.UpdateRestaurant(restaurantData))
        {
            Console.WriteLine("Restaurant Updated Successfully");
        }
        else
        {
            Console.WriteLine("Internal Error");
        }
    }

    public void DeleteRestaurant(int restaurantId)
    {
        if (dao.DeleteRestaurant(restaurantId))
        {
            Console.WriteLine("Restaurant Deleted Successfully");
        }
        else
        {
            Console.WriteLine("Internal Error");
        }
    }

    public bool IsAtCapacity(Restaurant restaurant)
    {
        ArgumentNullException.ThrowIfNull(restaurant);
        return restaurant.IsAtCapacity();
    }

    public void AcceptOrder(Restaurant restaurant, Order order)
    {
        ArgumentNullException.ThrowIfNull(restaurant);
        ArgumentNullException.ThrowIfNull(order);
        restaurant.AcceptOrder(order);
    }
}
