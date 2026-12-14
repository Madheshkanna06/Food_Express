using FoodExpress.Model;

public interface IOrderItemService
{
    OrderItem? GetOrderItemById(int orderItemId);

    List<OrderItem> GetAllOrderItems();

    void AddOrderItem(OrderItem orderItemData);

    void UpdateOrderItem(OrderItem orderItemData);

    void DeleteOrderItem(int orderItemId);

    decimal Subtotal(OrderItem orderItem);

    decimal Subtotal(int orderItemId);
}
