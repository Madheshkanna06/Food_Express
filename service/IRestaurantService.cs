using FoodExpress.Model;


public interface IRestaurantService
{
    Restaurant? GetRestaurantById(int restaurantId);

    List<Restaurant> GetAllRestaurants();

    void AddRestaurant(Restaurant restaurantData);

    void UpdateRestaurant(Restaurant restaurantData);

    void DeleteRestaurant(int restaurantId);

    bool IsAtCapacity(Restaurant restaurant);

    void AcceptOrder(Restaurant restaurant, Order order);
}