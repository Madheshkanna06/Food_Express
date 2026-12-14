namespace FoodExpress.Model
{
    public record TopSellingItemReport(MenuItem Item, int TotalQuantity);

    public record BusiestRestaurantReport(Restaurant Restaurant, int OrderCount);

    public record AverageDeliveryTimeReport(Restaurant Restaurant, double AverageMinutes, int DeliveredCount);

    public record RestaurantRevenueReport(Restaurant Restaurant, decimal TotalRevenue);

    public record FrequentCustomerReport(Customer Customer, int OrderCount);
}
