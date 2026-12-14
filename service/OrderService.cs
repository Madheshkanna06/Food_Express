using FoodExpress.Dao;
using FoodExpress.Exceptions;
using FoodExpress.Model;

internal class OrderService : IOrderService
{
    private readonly IOrderDao dao;

    public OrderService()
    {
        dao = new OrderDao();
    }

    public OrderService(IOrderDao orderDao)
    {
        dao = orderDao ?? throw new ArgumentNullException(nameof(orderDao));
    }

    public Order? GetOrderById(int orderId)
    {
        Order? order = dao.GetOrderById(orderId);
        if (order is null)
        {
            throw new OrderNotFoundException($"Order with ID {orderId} was not found.");
        }
        return order;
    }

    public List<Order> GetAllOrders()
    {
        List<Order> orders = dao.GetAllOrders();
        if (orders is null)
        {
            throw new NullReferenceException("No Order in the DB");
        }
        return orders;
    }

    public void AddOrder(Order orderData)
    {
        ValidateOrder(orderData);

        if (dao.AddOrder(orderData))
        {
            Console.WriteLine("Order Added Successfully");
        }
        else
        {
            Console.WriteLine("Internal Error");
        }
    }

    public void PlaceOrder(Order orderData)
    {
        ValidateOrder(orderData);

        orderData.Restaurant.AcceptOrder(orderData);
        orderData.Customer.PlaceOrder(orderData);

        if (dao.AddOrder(orderData))
        {
            Console.WriteLine("Order Placed Successfully");
        }
        else
        {
            Console.WriteLine("Internal Error");
        }
    }

    public void CheckoutOrder(Order orderData, IPaymentService paymentService, decimal paymentAmount, bool simulatePaymentFailure = false)
    {
        ValidateOrder(orderData);

        try
        {
            paymentService.Charge(orderData, paymentAmount, simulatePaymentFailure);
            orderData.UpdateStatus("Placed");
            PlaceOrder(orderData);
        }
        catch (PaymentDeclinedException ex)
        {
            orderData.UpdateStatus("PendingPayment");
            Console.WriteLine($"Payment declined: {ex.Message} Order held in '{orderData.Status}' state.");
        }
    }

    public void UpdateOrder(Order orderData)
    {
        if (dao.UpdateOrder(orderData))
        {
            Console.WriteLine("Order Updated Successfully");
        }
        else
        {
            Console.WriteLine("Internal Error");
        }
    }

    public void DeleteOrder(int orderId)
    {
        if (dao.DeleteOrder(orderId))
        {
            Console.WriteLine("Order Deleted Successfully");
        }
        else
        {
            Console.WriteLine("Internal Error");
        }
    }

    public decimal CalculateTotal(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        return order.CalculateTotal();
    }

    public decimal CalculateTotal(int orderId)
    {
        Order order = GetOrderById(orderId)!;
        return order.CalculateTotal();
    }

    public void AssignRider(Order order, Rider rider)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(rider);
        order.AssignRider(rider);
        dao.UpdateOrder(order);
    }

    public void MarkDelivered(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);
        order.MarkDelivered();
        dao.UpdateOrder(order);
    }

    private static void ValidateOrder(Order orderData)
    {
        if (orderData is null)
        {
            throw new ArgumentNullException(nameof(orderData));
        }

        if (orderData.Items is null || orderData.Items.Count == 0)
        {
            throw new EmptyOrderException("Order must contain at least one item.");
        }

        if (orderData.Items.Any(item => item.MenuItem.RestaurantID != orderData.Restaurant.RestaurantID))
        {
            throw new InvalidMenuItemException(
                $"Order references a menu item that does not belong to restaurant '{orderData.Restaurant.Name}'.");
        }
    }
}
