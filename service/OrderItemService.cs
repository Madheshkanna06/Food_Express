using FoodExpress.Model;
using FoodExpress.Dao;

internal class OrderItemService : IOrderItemService
{
    private readonly IOrderItemDao dao;

    public OrderItemService()
    {
        dao = new OrderItemDao();
    }

    public OrderItemService(IOrderItemDao orderItemDao)
    {
        dao = orderItemDao ?? throw new ArgumentNullException(nameof(orderItemDao));
    }

    public OrderItem? GetOrderItemById(int orderItemId)
    {
        OrderItem? orderItem = dao.GetOrderItemById(orderItemId);
        if (orderItem is null)
        {
            throw new NullReferenceException("OrderItem is Not Found");
        }
        return orderItem;
    }

    public List<OrderItem> GetAllOrderItems()
    {
        List<OrderItem> orderItems = dao.GetAllOrderItems();
        if (orderItems is null)
        {
            throw new NullReferenceException("No OrderItem in the DB");
        }
        return orderItems;
    }

    public void AddOrderItem(OrderItem orderItemData)
    {
        if (dao.AddOrderItem(orderItemData))
        {
            Console.WriteLine("OrderItem Added Successfully");
        }
        else
        {
            Console.WriteLine("Internal Error");
        }
    }

    public void UpdateOrderItem(OrderItem orderItemData)
    {
        if (dao.UpdateOrderItem(orderItemData))
        {
            Console.WriteLine("OrderItem Updated Successfully");
        }
        else
        {
            Console.WriteLine("Internal Error");
        }
    }

    public void DeleteOrderItem(int orderItemId)
    {
        if (dao.DeleteOrderItem(orderItemId))
        {
            Console.WriteLine("OrderItem Deleted Successfully");
        }
        else
        {
            Console.WriteLine("Internal Error");
        }
    }

    public decimal Subtotal(OrderItem orderItem)
    {
        ArgumentNullException.ThrowIfNull(orderItem);
        return orderItem.Subtotal();
    }

    public decimal Subtotal(int orderItemId)
    {
        OrderItem orderItem = GetOrderItemById(orderItemId)!;
        return orderItem.Subtotal();
    }
}
