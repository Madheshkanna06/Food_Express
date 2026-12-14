using FoodExpress.Model;

public interface IDomainService
{
    string GetFullName(Person person);

    void CustomerPlaceOrder(Customer customer, Order order);

    void RiderAcceptOrder(Rider rider, Order order);

    void RiderCompleteDelivery(Rider rider);

    void RestaurantAcceptOrder(Restaurant restaurant, Order order);

    bool IsRestaurantAtCapacity(Restaurant restaurant);

    void UpdateMenuItemPrice(MenuItem menuItem, decimal newPrice);

    decimal CalculateOrderTotal(Order order);

    void AssignRiderToOrder(Order order, Rider rider);

    void MarkOrderDelivered(Order order);

    decimal CalculateOrderItemSubtotal(OrderItem orderItem);
}
