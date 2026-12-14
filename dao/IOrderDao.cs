namespace FoodExpress.Dao;
using FoodExpress.Model;

public interface IOrderDao
{
    Order? GetOrderById(int orderId);

    List<Order> GetAllOrders();

    bool AddOrder(Order orderData);

    bool UpdateOrder(Order orderData);

    bool DeleteOrder(int orderId);
}
