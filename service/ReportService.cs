using FoodExpress.Model;
using FoodExpress.Dao;

internal class ReportService : IReportService
{
    private readonly IReportDao dao;

    public ReportService()
    {
        dao = new ReportDao();
    }

    public ReportService(IReportDao reportDao)
    {
        dao = reportDao ?? throw new ArgumentNullException(nameof(reportDao));
    }

    public List<TopSellingItemReport> GetTopSellingItems(int topN)
    {
        List<TopSellingItemReport> results = dao.GetTopSellingItems(topN);
        if (results is null)
        {
            throw new NullReferenceException("No Top Selling Items found in the DB");
        }
        return results;
    }

    public List<TopSellingItemReport> GetTopSellingItems(IEnumerable<Order> orders, int topN)
    {
        ArgumentNullException.ThrowIfNull(orders);
        if (topN <= 0)
        {
            return new List<TopSellingItemReport>();
        }

        return orders
            .SelectMany(o => o.Items)
            .GroupBy(oi => oi.MenuItem.MenuItemID)
            .Select(g => new TopSellingItemReport(
                g.First().MenuItem,
                g.Sum(oi => oi.Quantity)))
            .OrderByDescending(r => r.TotalQuantity)
            .ThenBy(r => r.Item.Name, StringComparer.OrdinalIgnoreCase)
            .Take(topN)
            .ToList();
    }

    public List<BusiestRestaurantReport> GetBusiestRestaurants(int topN)
    {
        List<BusiestRestaurantReport> results = dao.GetBusiestRestaurants(topN);
        if (results is null)
        {
            throw new NullReferenceException("No Busiest Restaurants found in the DB");
        }
        return results;
    }

    public List<AverageDeliveryTimeReport> GetAverageDeliveryTimeByRestaurant()
    {
        List<AverageDeliveryTimeReport> results = dao.GetAverageDeliveryTimeByRestaurant();
        if (results is null)
        {
            throw new NullReferenceException("No Delivery Time data found in the DB");
        }
        return results;
    }

    public List<AverageDeliveryTimeReport> GetAverageDeliveryTimeByRestaurant(IEnumerable<Order> orders)
    {
        ArgumentNullException.ThrowIfNull(orders);

        DateTime fallbackTime = DateTime.Now;

        return orders
            .GroupBy(o => o.Restaurant.RestaurantID)
            .Select(g =>
            {
                Restaurant restaurant = g.First().Restaurant;
                List<Order> delivered = g
                    .Where(o => o.Status.Equals("DELIVERED", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                int deliveredCount = delivered.Count;
                double averageMinutes = deliveredCount == 0
                    ? 0.0
                    : delivered.Average(o => Math.Max(0.0, ((o.DeliveredAt ?? fallbackTime) - o.OrderDate).TotalMinutes));

                return new AverageDeliveryTimeReport(restaurant, averageMinutes, deliveredCount);
            })
            .OrderBy(r => r.DeliveredCount == 0)
            .ThenBy(r => r.AverageMinutes)
            .ThenBy(r => r.Restaurant.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public List<Rider> GetIdleRiders(int thresholdMinutes = 0)
    {
        List<Rider> riders = dao.GetIdleRiders(thresholdMinutes);
        if (riders is null)
        {
            throw new NullReferenceException("No Idle Riders found in the DB");
        }
        return riders;
    }

    public List<Rider> GetIdleRiders(IEnumerable<Rider> riders, int thresholdMinutes = 0, DateTime? now = null)
    {
        ArgumentNullException.ThrowIfNull(riders);

        DateTime currentTime = now ?? DateTime.Now;

        return riders
            .Where(r => r.Status.Equals("AVAILABLE", StringComparison.OrdinalIgnoreCase)
                        && r.CurrentOrder is null
                        && (thresholdMinutes <= 0 || (currentTime - r.StatusUpdatedAt).TotalMinutes >= thresholdMinutes))
            .ToList();
    }

    public List<RestaurantRevenueReport> GetRevenueByRestaurant()
    {
        List<RestaurantRevenueReport> results = dao.GetRevenueByRestaurant();
        if (results is null)
        {
            throw new NullReferenceException("No Revenue data found in the DB");
        }
        return results;
    }

    public List<RestaurantRevenueReport> GetRevenueByRestaurant(IEnumerable<Order> orders)
    {
        ArgumentNullException.ThrowIfNull(orders);

        return orders
            .GroupBy(o => o.Restaurant.RestaurantID)
            .Select(g => new RestaurantRevenueReport(
                g.First().Restaurant,
                g.Sum(o => o.CalculateTotal())))
            .OrderByDescending(r => r.TotalRevenue)
            .ThenBy(r => r.Restaurant.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public List<FrequentCustomerReport> GetFrequentCustomers(int minOrders)
    {
        List<FrequentCustomerReport> results = dao.GetFrequentCustomers(minOrders);
        if (results is null)
        {
            throw new NullReferenceException("No Frequent Customers found in the DB");
        }
        return results;
    }

    public List<FrequentCustomerReport> GetFrequentCustomers(IEnumerable<Order> orders, int minOrders)
    {
        ArgumentNullException.ThrowIfNull(orders);

        return orders
            .GroupBy(o => o.Customer.CustomerID)
            .Select(g => new FrequentCustomerReport(
                g.First().Customer,
                g.Count()))
            .Where(r => r.OrderCount > minOrders)
            .OrderByDescending(r => r.OrderCount)
            .ThenBy(r => r.Customer.FirstName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(r => r.Customer.LastName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
