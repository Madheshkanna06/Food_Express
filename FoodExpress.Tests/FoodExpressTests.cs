using FoodExpress.Dao;
using FoodExpress.Exceptions;
using FoodExpress.Model;

namespace FoodExpress.Tests;

[TestFixture]
public class FoodExpressTests
{
    private class FakeOrderDao : IOrderDao
    {
        private readonly List<Order> orders = new();

        public Order? GetOrderById(int orderId) =>
            orders.FirstOrDefault(o => o.OrderID == orderId);

        public List<Order> GetAllOrders() => new(orders);

        public bool AddOrder(Order orderData)
        {
            orders.Add(orderData);
            return true;
        }

        public bool UpdateOrder(Order orderData) => true;

        public bool DeleteOrder(int orderId) =>
            orders.RemoveAll(o => o.OrderID == orderId) > 0;
    }

    private class FakeReportDao : IReportDao
    {
        public List<TopSellingItemReport> GetTopSellingItems(int topN) => new();
        public List<BusiestRestaurantReport> GetBusiestRestaurants(int topN) => new();
        public List<AverageDeliveryTimeReport> GetAverageDeliveryTimeByRestaurant() => new();
        public List<Rider> GetIdleRiders(int thresholdMinutes = 0) => new();
        public List<RestaurantRevenueReport> GetRevenueByRestaurant() => new();
        public List<FrequentCustomerReport> GetFrequentCustomers(int minOrders) => new();
    }

    private static Customer MakeCustomer(int id = 1) =>
        new("Alice", "Smith", "555-0100", id, "123 Main St");

    private static Restaurant MakeRestaurant(int id = 1, int capacity = 5) =>
        new(id, $"Restaurant {id}", "Italian", "Metro", capacity);

    private static MenuItem MakeMenuItem(int itemId = 1, int restaurantId = 1, decimal price = 10m) =>
        new(itemId, restaurantId, $"Item {itemId}", price);

    private static Order MakeOrder(int orderId, Customer customer, Restaurant restaurant, MenuItem item, int qty = 1) =>
        new(orderId, customer, restaurant, new List<OrderItem> { new(1, orderId, item, qty) });

    
    [TestCase(101, 1, 1)]
    [TestCase(102, 2, 1)]
    [TestCase(103, 3, 2)]
    [TestCase(104, 4, 2)]
    [TestCase(105, 5, 3)]
    [TestCase(106, 6, 3)]
    [TestCase(107, 7, 4)]
    [TestCase(108, 8, 4)]
    [TestCase(109, 9, 5)]
    [TestCase(110, 10, 5)]
    [TestCase(111, 11, 6)]
    [TestCase(112, 12, 6)]
    [TestCase(113, 13, 7)]
    [TestCase(114, 14, 7)]
    [TestCase(115, 15, 8)]
    [TestCase(116, 16, 8)]
    [TestCase(117, 17, 9)]
    [TestCase(118, 18, 9)]
    [TestCase(119, 19, 10)]
    [TestCase(120, 20, 10)]
    public void TC01_PlaceOrderWithZeroItems_ThrowsEmptyOrderException(int orderId, int customerId, int restaurantId)
    {
        Customer customer = MakeCustomer(customerId);
        Restaurant restaurant = MakeRestaurant(restaurantId);

        Assert.Throws<EmptyOrderException>(() =>
            new Order(orderId, customer, restaurant, new List<OrderItem>()));
    }

    // TC02: Place an order when restaurant queue reached hourly capacity -> RestaurantAtCapacityException
    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    [TestCase(4)]
    [TestCase(5)]
    [TestCase(6)]
    [TestCase(7)]
    [TestCase(8)]
    [TestCase(9)]
    [TestCase(10)]
    [TestCase(11)]
    [TestCase(12)]
    [TestCase(13)]
    [TestCase(14)]
    [TestCase(15)]
    [TestCase(16)]
    [TestCase(17)]
    [TestCase(18)]
    [TestCase(19)]
    [TestCase(20)]
    public void TC02_RestaurantAtCapacity_ThrowsRestaurantAtCapacityException(int capacity)
    {
        OrderService orderService = new(new FakeOrderDao());
        Customer customer = MakeCustomer();
        Restaurant restaurant = MakeRestaurant(1, capacity);
        MenuItem item = MakeMenuItem(1, restaurant.RestaurantID);

        for (int i = 1; i <= capacity; i++)
        {
            orderService.PlaceOrder(MakeOrder(200 + i, customer, restaurant, item));
        }

        Order overflowOrder = MakeOrder(999, customer, restaurant, item);
        Assert.Throws<RestaurantAtCapacityException>(() => orderService.PlaceOrder(overflowOrder));
    }

    // TC03: Assign an order to a rider who is already BUSY -> RiderUnavailableException
    [TestCase(1, "Bike")]
    [TestCase(2, "Scooter")]
    [TestCase(3, "Car")]
    [TestCase(4, "Bike")]
    [TestCase(5, "Scooter")]
    [TestCase(6, "Car")]
    [TestCase(7, "Bike")]
    [TestCase(8, "Scooter")]
    [TestCase(9, "Car")]
    [TestCase(10, "Bike")]
    [TestCase(11, "Scooter")]
    [TestCase(12, "Car")]
    [TestCase(13, "Bike")]
    [TestCase(14, "Scooter")]
    [TestCase(15, "Car")]
    [TestCase(16, "Bike")]
    [TestCase(17, "Scooter")]
    [TestCase(18, "Car")]
    [TestCase(19, "Bike")]
    [TestCase(20, "Scooter")]
    public void TC03_AssignOrderToBusyRider_ThrowsRiderUnavailableException(int riderId, string vehicleType)
    {
        OrderService orderService = new(new FakeOrderDao());
        Customer customer = MakeCustomer();
        Restaurant restaurant = MakeRestaurant();
        MenuItem item = MakeMenuItem(1, restaurant.RestaurantID);

        Order activeOrder = MakeOrder(301, customer, restaurant, item);
        Order nextOrder = MakeOrder(302, customer, restaurant, item);
        Rider busyRider = new("Sam", "Courier", "555-0300", riderId, vehicleType, "BUSY", activeOrder);

        Assert.Throws<RiderUnavailableException>(() => orderService.AssignRider(nextOrder, busyRider));
    }

    // TC04: Order a menu item that belongs to a different restaurant -> InvalidMenuItemException
    [TestCase(1, 2, 1)]
    [TestCase(1, 3, 2)]
    [TestCase(2, 1, 1)]
    [TestCase(2, 4, 3)]
    [TestCase(3, 1, 1)]
    [TestCase(3, 5, 2)]
    [TestCase(4, 2, 1)]
    [TestCase(4, 6, 4)]
    [TestCase(5, 1, 2)]
    [TestCase(5, 7, 1)]
    [TestCase(6, 3, 2)]
    [TestCase(6, 8, 1)]
    [TestCase(7, 4, 3)]
    [TestCase(7, 9, 1)]
    [TestCase(8, 5, 2)]
    [TestCase(8, 10, 1)]
    [TestCase(9, 6, 2)]
    [TestCase(9, 11, 3)]
    [TestCase(10, 7, 1)]
    [TestCase(10, 12, 2)]
    public void TC04_MenuItemFromDifferentRestaurant_ThrowsInvalidMenuItemException(
        int orderRestaurantId, int itemRestaurantId, int quantity)
    {
        Customer customer = MakeCustomer();
        Restaurant restaurant = MakeRestaurant(orderRestaurantId);
        MenuItem foreignItem = MakeMenuItem(50, itemRestaurantId);

        Assert.Throws<InvalidMenuItemException>(() =>
            MakeOrder(400 + orderRestaurantId, customer, restaurant, foreignItem, quantity));
    }

    // TC05: Check out when the payment fails -> PaymentDeclinedException & order is not confirmed
    [TestCase(501, 20.0, true)]
    [TestCase(502, 10.0, true)]
    [TestCase(503, 0.0, false)]
    [TestCase(504, 5.0, false)]
    [TestCase(505, 9.99, false)]
    [TestCase(506, 15.0, true)]
    [TestCase(507, 1.0, false)]
    [TestCase(508, 2.5, false)]
    [TestCase(509, 25.0, true)]
    [TestCase(510, 7.5, false)]
    [TestCase(511, 30.0, true)]
    [TestCase(512, 8.0, false)]
    [TestCase(513, 50.0, true)]
    [TestCase(514, 4.0, false)]
    [TestCase(515, 100.0, true)]
    [TestCase(516, 6.0, false)]
    [TestCase(517, 12.0, true)]
    [TestCase(518, 3.0, false)]
    [TestCase(519, 40.0, true)]
    [TestCase(520, 9.0, false)]
    public void TC05_PaymentFailure_ThrowsPaymentDeclinedAndOrderNotConfirmed(
        int orderId, decimal paymentAmount, bool simulateFailure)
    {
        FakeOrderDao dao = new();
        OrderService orderService = new(dao);
        PaymentService paymentService = new();

        Customer customer = MakeCustomer();
        Restaurant restaurant = MakeRestaurant();
        MenuItem item = MakeMenuItem(1, restaurant.RestaurantID, price: 10m);
        Order order = MakeOrder(orderId, customer, restaurant, item, qty: 1);

        Assert.Throws<PaymentDeclinedException>(() =>
            paymentService.Charge(order, paymentAmount, simulateFailure));

        orderService.CheckoutOrder(order, paymentService, paymentAmount, simulateFailure);

        Assert.That(order.Status, Is.EqualTo("PendingPayment"));
        Assert.That(dao.GetOrderById(orderId), Is.Null);
    }

    // TC06: Order stays undelivered past maximum delivery window -> DeliveryTimeoutException
    [TestCase(601, 30, 31)]
    [TestCase(602, 30, 45)]
    [TestCase(603, 30, 60)]
    [TestCase(604, 20, 21)]
    [TestCase(605, 20, 35)]
    [TestCase(606, 15, 16)]
    [TestCase(607, 15, 25)]
    [TestCase(608, 45, 46)]
    [TestCase(609, 45, 90)]
    [TestCase(610, 60, 61)]
    [TestCase(611, 60, 120)]
    [TestCase(612, 10, 11)]
    [TestCase(613, 10, 20)]
    [TestCase(614, 25, 26)]
    [TestCase(615, 25, 50)]
    [TestCase(616, 40, 41)]
    [TestCase(617, 40, 80)]
    [TestCase(618, 50, 55)]
    [TestCase(619, 35, 40)]
    [TestCase(620, 5, 10)]
    public void TC06_OrderPastDeliveryWindow_ThrowsDeliveryTimeoutException(
        int orderId, int maxWindowMinutes, int elapsedMinutes)
    {
        DeliveryMonitorService monitor = new();
        Customer customer = MakeCustomer();
        Restaurant restaurant = MakeRestaurant();
        MenuItem item = MakeMenuItem(1, restaurant.RestaurantID);
        Order order = MakeOrder(orderId, customer, restaurant, item);

        DateTime checkTime = order.OrderDate.AddMinutes(elapsedMinutes);

        Assert.Throws<DeliveryTimeoutException>(() =>
            monitor.CheckTimeouts(new[] { order }, maxWindowMinutes, checkTime));
    }

    // TC07: Look up an order ID that does not exist -> OrderNotFoundException with correct message
    [TestCase(701)]
    [TestCase(702)]
    [TestCase(703)]
    [TestCase(704)]
    [TestCase(705)]
    [TestCase(706)]
    [TestCase(707)]
    [TestCase(708)]
    [TestCase(709)]
    [TestCase(710)]
    [TestCase(711)]
    [TestCase(712)]
    [TestCase(713)]
    [TestCase(714)]
    [TestCase(715)]
    [TestCase(716)]
    [TestCase(717)]
    [TestCase(718)]
    [TestCase(719)]
    [TestCase(720)]
    public void TC07_LookupMissingOrderId_ThrowsOrderNotFoundExceptionWithMessage(int missingOrderId)
    {
        OrderService orderService = new(new FakeOrderDao());

        OrderNotFoundException? ex = Assert.Throws<OrderNotFoundException>(() =>
            orderService.GetOrderById(missingOrderId));

        Assert.That(ex, Is.Not.Null);
        Assert.That(ex!.Message, Is.EqualTo($"Order with ID {missingOrderId} was not found."));
    }

    // TC08: Call GetIdleRiders and GetFrequentCustomers with normal data and an empty list
    [TestCase(0, 1)]
    [TestCase(10, 1)]
    [TestCase(30, 2)]
    public void TC08_GetIdleRidersAndFrequentCustomers_NormalAndEmptyInput(int thresholdMinutes, int minOrders)
    {
        ReportService reportService = new(new FakeReportDao());

        Customer c1 = new("Alice", "Smith", "555-0101", 1, "123 Main St");
        Customer c2 = new("Bob", "Jones", "555-0102", 2, "456 Oak Ave");
        Customer c3 = new("Cara", "Lee", "555-0103", 3, "789 Pine Rd");

        Restaurant restaurant = MakeRestaurant(1);
        MenuItem item = MakeMenuItem(1, restaurant.RestaurantID, price: 15m);

        Order activeOrder = MakeOrder(801, c1, restaurant, item);
        Rider idleRider = new("Sam", "Available", "555-0201", 1, "Bike", "AVAILABLE");
        Rider busyRider = new("Max", "Busy", "555-0202", 2, "Scooter", "BUSY", activeOrder);
        Rider offlineRider = new("Leo", "Offline", "555-0203", 3, "Car", "Offline");

        DateTime checkTime = idleRider.StatusUpdatedAt.AddMinutes(Math.Max(thresholdMinutes, 1));
        List<Rider> riders = new() { idleRider, busyRider, offlineRider };

        List<Rider> qualifyingRiders = reportService.GetIdleRiders(riders, thresholdMinutes, checkTime);
        Assert.That(qualifyingRiders, Has.Count.EqualTo(1));
        Assert.That(qualifyingRiders[0].RiderID, Is.EqualTo(idleRider.RiderID));

        if (thresholdMinutes > 0)
        {
            List<Rider> tooRecentRiders = reportService.GetIdleRiders(
                riders, thresholdMinutes, idleRider.StatusUpdatedAt.AddMinutes(thresholdMinutes - 1));
            Assert.That(tooRecentRiders, Is.Empty);
        }

        Assert.That(reportService.GetIdleRiders(new List<Rider>(), thresholdMinutes, checkTime), Is.Empty);

        List<Order> orders = new()
        {
            MakeOrder(810, c1, restaurant, item),
            MakeOrder(811, c1, restaurant, item),
            MakeOrder(812, c1, restaurant, item),
            MakeOrder(813, c2, restaurant, item),
            MakeOrder(814, c2, restaurant, item),
            MakeOrder(815, c3, restaurant, item)
        };

        List<FrequentCustomerReport> frequentCustomers = reportService.GetFrequentCustomers(orders, minOrders);
        if (minOrders == 1)
        {
            Assert.That(frequentCustomers, Has.Count.EqualTo(2));
            Assert.That(frequentCustomers[0].Customer.CustomerID, Is.EqualTo(c1.CustomerID));
            Assert.That(frequentCustomers[0].OrderCount, Is.EqualTo(3));
            Assert.That(frequentCustomers[1].Customer.CustomerID, Is.EqualTo(c2.CustomerID));
            Assert.That(frequentCustomers[1].OrderCount, Is.EqualTo(2));
        }
        else
        {
            Assert.That(frequentCustomers, Has.Count.EqualTo(1));
            Assert.That(frequentCustomers[0].Customer.CustomerID, Is.EqualTo(c1.CustomerID));
            Assert.That(frequentCustomers[0].OrderCount, Is.EqualTo(3));
        }

        Assert.That(reportService.GetFrequentCustomers(new List<Order>(), minOrders), Is.Empty);
    }

    // TC09: Call GetTopSellingItems, GetRevenueByRestaurant and GetAverageDeliveryTimeByRestaurant,
    // including a restaurant with no delivered orders -> Correct ranking and totals; no divide-by-zero error.
    [TestCase(2)]
    [TestCase(3)]
    public void TC09_Analytics_TopSellingRevenueAndAverageDeliveryTime_IncludingZeroDeliveredOrders(int topN)
    {
        ReportService reportService = new(new FakeReportDao());

        Customer customer = MakeCustomer(1);
        Restaurant r1 = MakeRestaurant(1, capacity: 10);
        Restaurant r2 = MakeRestaurant(2, capacity: 10);
        Restaurant r3NoDeliveries = MakeRestaurant(3, capacity: 10);

        MenuItem burger = MakeMenuItem(1, r1.RestaurantID, price: 10m);
        MenuItem pizza = MakeMenuItem(2, r2.RestaurantID, price: 20m);
        MenuItem salad = MakeMenuItem(3, r3NoDeliveries.RestaurantID, price: 8m);

        Rider rider1 = new("Sam", "Courier", "555-0301", 1, "Bike", "AVAILABLE");
        Rider rider2 = new("Mia", "Courier", "555-0302", 2, "Scooter", "AVAILABLE");

        Order o1 = MakeOrder(901, customer, r1, burger, qty: 3); // 30
        o1.AssignRider(rider1);
        rider1.CompleteDelivery();

        Order o2 = MakeOrder(902, customer, r1, burger, qty: 2); // 20 (r1 total = 50, burger qty = 5)
        o2.AssignRider(rider1);
        rider1.CompleteDelivery();

        Order o3 = MakeOrder(903, customer, r2, pizza, qty: 4); // 80 (r2 total = 80, pizza qty = 4)
        o3.AssignRider(rider2);
        rider2.CompleteDelivery();

        // Restaurant 3 has an order that is NOT delivered
        Order o4Pending = MakeOrder(904, customer, r3NoDeliveries, salad, qty: 1); // 8 (r3 total = 8, salad qty = 1)

        List<Order> orders = new() { o1, o2, o3, o4Pending };

        List<TopSellingItemReport> topItems = reportService.GetTopSellingItems(orders, topN);
        Assert.That(topItems, Has.Count.EqualTo(Math.Min(topN, 3)));
        Assert.That(topItems[0].Item.MenuItemID, Is.EqualTo(burger.MenuItemID));
        Assert.That(topItems[0].TotalQuantity, Is.EqualTo(5));
        Assert.That(topItems[1].Item.MenuItemID, Is.EqualTo(pizza.MenuItemID));
        Assert.That(topItems[1].TotalQuantity, Is.EqualTo(4));
        if (topN >= 3)
        {
            Assert.That(topItems[2].Item.MenuItemID, Is.EqualTo(salad.MenuItemID));
            Assert.That(topItems[2].TotalQuantity, Is.EqualTo(1));
        }

        List<RestaurantRevenueReport> revenues = reportService.GetRevenueByRestaurant(orders);
        Assert.That(revenues, Has.Count.EqualTo(3));
        Assert.That(revenues[0].Restaurant.RestaurantID, Is.EqualTo(r2.RestaurantID));
        Assert.That(revenues[0].TotalRevenue, Is.EqualTo(80m));
        Assert.That(revenues[1].Restaurant.RestaurantID, Is.EqualTo(r1.RestaurantID));
        Assert.That(revenues[1].TotalRevenue, Is.EqualTo(50m));
        Assert.That(revenues[2].Restaurant.RestaurantID, Is.EqualTo(r3NoDeliveries.RestaurantID));
        Assert.That(revenues[2].TotalRevenue, Is.EqualTo(8m));

        List<AverageDeliveryTimeReport> avgDeliveryTimes = reportService.GetAverageDeliveryTimeByRestaurant(orders);
        Assert.That(avgDeliveryTimes, Has.Count.EqualTo(3));

        AverageDeliveryTimeReport r1Report = avgDeliveryTimes.Single(r => r.Restaurant.RestaurantID == r1.RestaurantID);
        AverageDeliveryTimeReport r2Report = avgDeliveryTimes.Single(r => r.Restaurant.RestaurantID == r2.RestaurantID);
        AverageDeliveryTimeReport r3Report = avgDeliveryTimes.Single(r => r.Restaurant.RestaurantID == r3NoDeliveries.RestaurantID);

        Assert.That(r1Report.DeliveredCount, Is.EqualTo(2));
        Assert.That(r1Report.AverageMinutes, Is.GreaterThanOrEqualTo(0.0));
        Assert.That(r2Report.DeliveredCount, Is.EqualTo(1));
        Assert.That(r2Report.AverageMinutes, Is.GreaterThanOrEqualTo(0.0));
        Assert.That(r3Report.DeliveredCount, Is.EqualTo(0));
        Assert.That(r3Report.AverageMinutes, Is.EqualTo(0.0));
    }
}
