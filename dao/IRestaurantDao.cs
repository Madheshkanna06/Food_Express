namespace FoodExpress.Dao;
using FoodExpress.Model;

public interface IRestaurantDao
{
    Restaurant? GetRestaurantById(int restaurantId);

    List<Restaurant> GetAllRestaurants();

    bool AddRestaurant(Restaurant restaurantData);

    bool UpdateRestaurant(Restaurant restaurantData);

    bool DeleteRestaurant(int restaurantId);
}