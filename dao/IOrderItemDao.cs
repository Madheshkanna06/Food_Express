namespace FoodExpress.Dao;
using FoodExpress.Model;

public interface IOrderItemDao
{
    OrderItem? GetOrderItemById(int orderItemId);

    List<OrderItem> GetAllOrderItems();

    bool AddOrderItem(OrderItem orderItemData);

    bool UpdateOrderItem(OrderItem orderItemData);

    bool DeleteOrderItem(int orderItemId);
}
