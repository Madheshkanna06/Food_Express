using FoodExpress.Model;

public interface IOrderService
{
    Order? GetOrderById(int orderId);

    List<Order> GetAllOrders();

    void AddOrder(Order orderData);

    void PlaceOrder(Order orderData);

    void CheckoutOrder(Order orderData, IPaymentService paymentService, decimal paymentAmount, bool simulatePaymentFailure = false);

    void UpdateOrder(Order orderData);

    void DeleteOrder(int orderId);

    decimal CalculateTotal(Order order);

    decimal CalculateTotal(int orderId);

    void AssignRider(Order order, Rider rider);

    void MarkDelivered(Order order);
}
