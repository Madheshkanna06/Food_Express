using FoodExpress.Model;

public interface IReportService
{
    List<TopSellingItemReport> GetTopSellingItems(int topN);

    List<TopSellingItemReport> GetTopSellingItems(IEnumerable<Order> orders, int topN);

    List<BusiestRestaurantReport> GetBusiestRestaurants(int topN);

    List<AverageDeliveryTimeReport> GetAverageDeliveryTimeByRestaurant();

    List<AverageDeliveryTimeReport> GetAverageDeliveryTimeByRestaurant(IEnumerable<Order> orders);

    List<Rider> GetIdleRiders(int thresholdMinutes = 0);

    List<Rider> GetIdleRiders(IEnumerable<Rider> riders, int thresholdMinutes = 0, DateTime? now = null);

    List<RestaurantRevenueReport> GetRevenueByRestaurant();

    List<RestaurantRevenueReport> GetRevenueByRestaurant(IEnumerable<Order> orders);

    List<FrequentCustomerReport> GetFrequentCustomers(int minOrders);

    List<FrequentCustomerReport> GetFrequentCustomers(IEnumerable<Order> orders, int minOrders);
}
