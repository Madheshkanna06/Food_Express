using FoodExpress.Exceptions;
using FoodExpress.Model;

public interface IDeliveryMonitorService
{
    void CheckTimeouts(IEnumerable<Order> orders, int maxDeliveryMinutes, DateTime? now = null);
}

internal class DeliveryMonitorService : IDeliveryMonitorService
{
    public void CheckTimeouts(IEnumerable<Order> orders, int maxDeliveryMinutes, DateTime? now = null)
    {
        ArgumentNullException.ThrowIfNull(orders);
        if (maxDeliveryMinutes <= 0)
            throw new ArgumentException("Max delivery window must be positive.", nameof(maxDeliveryMinutes));

        DateTime currentTime = now ?? DateTime.Now;

        foreach (Order order in orders)
        {
            if (order.Status.Equals("DELIVERED", StringComparison.OrdinalIgnoreCase))
                continue;

            double elapsedMinutes = (currentTime - order.OrderDate).TotalMinutes;
            if (elapsedMinutes > maxDeliveryMinutes)
            {
                throw new DeliveryTimeoutException(
                    $"Order #{order.OrderID} exceeded the {maxDeliveryMinutes}-minute delivery window ({elapsedMinutes:F0} mins elapsed).");
            }
        }
    }
}
