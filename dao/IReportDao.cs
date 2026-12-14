namespace FoodExpress.Dao;
using FoodExpress.Model;

public interface IReportDao
{
    List<TopSellingItemReport> GetTopSellingItems(int topN);

    List<BusiestRestaurantReport> GetBusiestRestaurants(int topN);

    List<AverageDeliveryTimeReport> GetAverageDeliveryTimeByRestaurant();

    List<Rider> GetIdleRiders(int thresholdMinutes = 0);

    List<RestaurantRevenueReport> GetRevenueByRestaurant();

    List<FrequentCustomerReport> GetFrequentCustomers(int minOrders);
}
