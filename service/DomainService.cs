using FoodExpress.Model;

internal class DomainService : IDomainService
{
    private readonly ICustomerService customerService;
    private readonly IRestaurantService restaurantService;
    private readonly IMenuItemService menuItemService;
    private readonly IRiderService riderService;
    private readonly IOrderService orderService;
    private readonly IOrderItemService orderItemService;

    public DomainService()
        : this(
            new CustomerService(),
            new RestaurantService(),
            new MenuItemService(),
            new RiderService(),
            new OrderService(),
            new OrderItemService())
    {
    }

    public DomainService(
        ICustomerService customerService,
        IRestaurantService restaurantService,
        IMenuItemService menuItemService,
        IRiderService riderService,
        IOrderService orderService,
        IOrderItemService orderItemService)
    {
        this.customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
        this.restaurantService = restaurantService ?? throw new ArgumentNullException(nameof(restaurantService));
        this.menuItemService = menuItemService ?? throw new ArgumentNullException(nameof(menuItemService));
        this.riderService = riderService ?? throw new ArgumentNullException(nameof(riderService));
        this.orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
        this.orderItemService = orderItemService ?? throw new ArgumentNullException(nameof(orderItemService));
    }

    public string GetFullName(Person person)
    {
        ArgumentNullException.ThrowIfNull(person);
        return person.GetFullName();
    }

    public void CustomerPlaceOrder(Customer customer, Order order)
    {
        customerService.PlaceOrder(customer, order);
    }

    public void RiderAcceptOrder(Rider rider, Order order)
    {
        riderService.AcceptOrder(rider, order);
    }

    public void RiderCompleteDelivery(Rider rider)
    {
        riderService.CompleteDelivery(rider);
    }

    public void RestaurantAcceptOrder(Restaurant restaurant, Order order)
    {
        restaurantService.AcceptOrder(restaurant, order);
    }

    public bool IsRestaurantAtCapacity(Restaurant restaurant)
    {
        return restaurantService.IsAtCapacity(restaurant);
    }

    public void UpdateMenuItemPrice(MenuItem menuItem, decimal newPrice)
    {
        menuItemService.UpdatePrice(menuItem, newPrice);
    }

    public decimal CalculateOrderTotal(Order order)
    {
        return orderService.CalculateTotal(order);
    }

    public void AssignRiderToOrder(Order order, Rider rider)
    {
        orderService.AssignRider(order, rider);
    }

    public void MarkOrderDelivered(Order order)
    {
        orderService.MarkDelivered(order);
    }

    public decimal CalculateOrderItemSubtotal(OrderItem orderItem)
    {
        return orderItemService.Subtotal(orderItem);
    }
}
