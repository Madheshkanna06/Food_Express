using FoodExpress.Exceptions;
using FoodExpress.Model;

namespace FoodExpress;


internal class FoodExpressFlow
{
    private readonly ICustomerService customerService;
    private readonly IRestaurantService restaurantService;
    private readonly IMenuItemService menuItemService;
    private readonly IRiderService riderService;
    private readonly IOrderService orderService;
    private readonly IDomainService domainService;
    private readonly IPaymentService paymentService;
    private readonly IDeliveryMonitorService deliveryMonitorService;

    public FoodExpressFlow(
        ICustomerService customerService,
        IRestaurantService restaurantService,
        IMenuItemService menuItemService,
        IRiderService riderService,
        IOrderService orderService,
        IDomainService domainService,
        IPaymentService paymentService,
        IDeliveryMonitorService deliveryMonitorService)
    {
        this.customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
        this.restaurantService = restaurantService ?? throw new ArgumentNullException(nameof(restaurantService));
        this.menuItemService = menuItemService ?? throw new ArgumentNullException(nameof(menuItemService));
        this.riderService = riderService ?? throw new ArgumentNullException(nameof(riderService));
        this.orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
        this.domainService = domainService ?? throw new ArgumentNullException(nameof(domainService));
        this.paymentService = paymentService ?? throw new ArgumentNullException(nameof(paymentService));
        this.deliveryMonitorService = deliveryMonitorService ?? throw new ArgumentNullException(nameof(deliveryMonitorService));
    }

    public void RunNewOrderFlow()
    {
        Console.WriteLine("\n================ NEW ORDER FLOW ================");

        Customer? customer = SelectOrCreateCustomer();
        if (customer == null)
        {
            Console.WriteLine("Order flow cancelled.");
            return;
        }

        Restaurant? restaurant = SelectRestaurant();
        if (restaurant == null)
        {
            Console.WriteLine("Order flow cancelled.");
            return;
        }

        List<OrderItem> cart = BuildCart(restaurant);
        if (cart.Count == 0)
        {
            Console.WriteLine("Cart is empty. Order flow cancelled.");
            return;
        }

        Order order = new Order(0, customer, restaurant, cart);
        if (!ProcessCheckout(order))
        {
            return;
        }

        Rider? rider = AssignRiderFlow(order);
        if (rider != null)
        {
            CompleteDeliveryFlow(order, rider);
        }
    }

    public void RunContinueOrderFlow()
    {
        Console.WriteLine("\n============= TRACK & ADVANCE ORDER =============");
        List<Order> orders = orderService.GetAllOrders();
        if (orders.Count == 0)
        {
            Console.WriteLine("No orders found.");
            return;
        }

        foreach (Order o in orders)
        {
            Console.WriteLine(o);
        }

        int? orderId = ReadIntOrCancel("\nEnter Order ID to advance (or 0 to go back): ");
        if (orderId == null || orderId == 0)
        {
            return;
        }

        Order? order = orderService.GetOrderById(orderId.Value);
        if (order == null)
        {
            Console.WriteLine("Order not found.");
            return;
        }

        Console.WriteLine($"\nSelected: {order}");
        if (order.Items.Count > 0)
        {
            Console.WriteLine("Items:");
            foreach (OrderItem item in order.Items)
            {
                Console.WriteLine($"  - {item.MenuItem.Name} x{item.Quantity} = {domainService.CalculateOrderItemSubtotal(item):F2}");
            }
        }

        if (order.Status.Equals("DELIVERED", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("This order has already been delivered.");
            return;
        }

        if (order.Status.Equals("PendingPayment", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("\nOrder is awaiting payment.");
            if (!ProcessCheckout(order))
            {
                return;
            }
        }

        Rider? rider = order.Rider;
        if (rider == null)
        {
            rider = AssignRiderFlow(order);
            if (rider == null)
            {
                return;
            }
        }
        else
        {
            // Load full rider details if needed so CompleteDelivery works consistently.
            rider = riderService.GetRiderById(rider.RiderID) ?? rider;
        }

        CompleteDeliveryFlow(order, rider);
    }

    public void RunDeliveryMonitorFlow()
    {
        Console.WriteLine("\n============= DELIVERY SLA MONITOR =============");
        int? windowMinutes = ReadIntOrCancel("Enter max delivery window in minutes (default 45, or 0 to cancel): ", allowEmptyDefault: 45);
        if (windowMinutes == null || windowMinutes == 0)
        {
            return;
        }

        List<Order> orders = orderService.GetAllOrders();
        List<Order> activeOrders = orders
            .Where(o => !o.Status.Equals("DELIVERED", StringComparison.OrdinalIgnoreCase))
            .ToList();

        Console.WriteLine($"Checking {activeOrders.Count} active order(s) against a {windowMinutes}-minute SLA...");

        try
        {
            deliveryMonitorService.CheckTimeouts(activeOrders, windowMinutes.Value);
            Console.WriteLine("All active orders are within the delivery Time.");
        }
        catch (DeliveryTimeoutException ex)
        {
            Console.WriteLine($"SLA BREACH DETECTED: {ex.Message}");
        }
    }

    private Customer? SelectOrCreateCustomer()
    {
        Console.WriteLine("\n--- Step 1: Select Customer ---");
        List<Customer> customers = customerService.GetAllCustomers();
        foreach (Customer c in customers)
        {
            Console.WriteLine(c);
        }
        Console.WriteLine("[-1] Register a new customer");
        Console.WriteLine("[0]  Cancel");

        while (true)
        {
            int? choice = ReadIntOrCancel("Enter Customer ID (-1 for new, 0 to cancel): ");
            if (choice == null || choice == 0)
            {
                return null;
            }

            if (choice == -1)
            {
                return RegisterNewCustomer();
            }

            Customer? selected = customers.FirstOrDefault(c => c.CustomerID == choice.Value);
            if (selected != null)
            {
                Console.WriteLine($"Selected customer: {domainService.GetFullName(selected)}");
                return selected;
            }

            Console.WriteLine("Customer ID not found. Please try again.");
        }
    }

    private Customer? RegisterNewCustomer()
    {
        Console.WriteLine("\n--- Register New Customer ---");
        Console.Write("First Name: ");
        string firstName = Console.ReadLine()?.Trim() ?? string.Empty;
        Console.Write("Last Name: ");
        string lastName = Console.ReadLine()?.Trim() ?? string.Empty;
        Console.Write("Phone: ");
        string phone = Console.ReadLine()?.Trim() ?? string.Empty;
        Console.Write("Address: ");
        string address = Console.ReadLine()?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
        {
            Console.WriteLine("First and last name are required.");
            return null;
        }

        Customer newCustomer = new Customer(firstName, lastName, phone, 0, address);
        customerService.AddCustomer(newCustomer);

        // Reload to obtain database-assigned CustomerID.
        List<Customer> all = customerService.GetAllCustomers();
        return all.LastOrDefault(c =>
            c.FirstName.Equals(firstName, StringComparison.OrdinalIgnoreCase) &&
            c.LastName.Equals(lastName, StringComparison.OrdinalIgnoreCase)) ?? newCustomer;
    }

    private Restaurant? SelectRestaurant()
    {
        Console.WriteLine("\n--- Step 2: Select Restaurant ---");
        List<Restaurant> restaurants = restaurantService.GetAllRestaurants();
        if (restaurants.Count == 0)
        {
            Console.WriteLine("No restaurants available.");
            return null;
        }

        foreach (Restaurant r in restaurants)
        {
            string capacityTag = domainService.IsRestaurantAtCapacity(r) ? "[AT CAPACITY]" : "[OPEN]";
            Console.WriteLine($"{r} {capacityTag}");
        }
        Console.WriteLine("[0] Cancel");

        while (true)
        {
            int? choice = ReadIntOrCancel("Enter Restaurant ID (0 to cancel): ");
            if (choice == null || choice == 0)
            {
                return null;
            }

            Restaurant? selected = restaurants.FirstOrDefault(r => r.RestaurantID == choice.Value);
            if (selected == null)
            {
                Console.WriteLine("Restaurant ID not found. Please try again.");
                continue;
            }

            if (domainService.IsRestaurantAtCapacity(selected))
            {
                Console.WriteLine($"Restaurant '{selected.Name}' is currently at capacity. Please choose another.");
                continue;
            }

            Console.WriteLine($"Selected restaurant: {selected.Name} ({selected.Cuisine})");
            return selected;
        }
    }

    private List<OrderItem> BuildCart(Restaurant restaurant)
    {
        Console.WriteLine($"\n--- Step 3: Build Cart ({restaurant.Name}) ---");
        List<MenuItem> menuItems = menuItemService.GetAllMenuItems()
            .Where(m => m.RestaurantID == restaurant.RestaurantID)
            .ToList();

        if (menuItems.Count == 0)
        {
            Console.WriteLine($"No menu items found for {restaurant.Name}.");
            return new List<OrderItem>();
        }

        foreach (MenuItem item in menuItems)
        {
            Console.WriteLine(item);
        }

        List<OrderItem> cart = new List<OrderItem>();

        while (true)
        {
            int? itemId = ReadIntOrCancel("\nEnter Menu Item ID to add (0 to finish cart): ");
            if (itemId == null || itemId == 0)
            {
                break;
            }

            MenuItem? menuItem = menuItems.FirstOrDefault(m => m.MenuItemID == itemId.Value);
            if (menuItem == null)
            {
                Console.WriteLine("Menu item not found for this restaurant.");
                continue;
            }

            int? quantity = ReadIntOrCancel($"Enter quantity for {menuItem.Name}: ");
            if (quantity == null || quantity <= 0)
            {
                Console.WriteLine("Quantity must be greater than 0.");
                continue;
            }

            OrderItem orderItem = new OrderItem(0, menuItem, quantity.Value);
            cart.Add(orderItem);

            decimal runningTotal = cart.Sum(i => domainService.CalculateOrderItemSubtotal(i));
            Console.WriteLine($"Added {menuItem.Name} x{quantity.Value} | Cart Items: {cart.Count} | Running Total: {runningTotal:F2}");
        }

        return cart;
    }

    private bool ProcessCheckout(Order order)
    {
        decimal total = domainService.CalculateOrderTotal(order);
        Console.WriteLine("\n--- Step 4: Review & Checkout ---");
        Console.WriteLine($"Customer:   {domainService.GetFullName(order.Customer)}");
        Console.WriteLine($"Restaurant: {order.Restaurant.Name}");
        foreach (OrderItem item in order.Items)
        {
            Console.WriteLine($"  - {item.MenuItem.Name} x{item.Quantity} = {domainService.CalculateOrderItemSubtotal(item):F2}");
        }
        Console.WriteLine($"Order Total: {total:F2}");

        while (true)
        {
            Console.Write($"Enter payment amount (press Enter for {total:F2}, or 0 to cancel): ");
            string? input = Console.ReadLine()?.Trim();
            decimal paymentAmount;
            if (string.IsNullOrEmpty(input))
            {
                paymentAmount = total;
            }
            else if (!decimal.TryParse(input, out paymentAmount))
            {
                Console.WriteLine("Invalid amount.");
                continue;
            }

            if (paymentAmount == 0)
            {
                Console.WriteLine("Checkout cancelled.");
                return false;
            }

            if (order.OrderID > 0)
            {
                try
                {
                    paymentService.Charge(order, paymentAmount);
                    order.UpdateStatus("Placed");
                    orderService.UpdateOrder(order);
                    Console.WriteLine($"Order #{order.OrderID} confirmed! Status: {order.Status}");
                    return true;
                }
                catch (PaymentDeclinedException ex)
                {
                    order.UpdateStatus("PendingPayment");
                    Console.WriteLine($"Payment declined: {ex.Message}");
                }
            }
            else
            {
                orderService.CheckoutOrder(order, paymentService, paymentAmount);

                if (!order.Status.Equals("PendingPayment", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine($"Order #{order.OrderID} confirmed! Status: {order.Status}");
                    return true;
                }
            }

            Console.Write("Retry payment? (y/n): ");
            string? retry = Console.ReadLine()?.Trim();
            if (!string.Equals(retry, "y", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
        }
    }

    private Rider? AssignRiderFlow(Order order)
    {
        Console.WriteLine("\n--- Step 5: Assign Rider ---");
        List<Rider> availableRiders = riderService.GetAllRiders()
            .Where(r => r.Status.Equals("AVAILABLE", StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (availableRiders.Count == 0)
        {
            Console.WriteLine("No riders are currently AVAILABLE. Order remains in Placed state.");
            return null;
        }

        foreach (Rider r in availableRiders)
        {
            Console.WriteLine(r);
        }
        Console.WriteLine("[0] Skip rider assignment for now");

        while (true)
        {
            int? riderId = ReadIntOrCancel("Enter Rider ID to assign (0 to skip): ");
            if (riderId == null || riderId == 0)
            {
                Console.WriteLine("Skipped rider assignment.");
                return null;
            }

            Rider? rider = availableRiders.FirstOrDefault(r => r.RiderID == riderId.Value);
            if (rider == null)
            {
                Console.WriteLine("Rider not found in available list.");
                continue;
            }

            domainService.AssignRiderToOrder(order, rider);
            riderService.UpdateRider(rider);
            Console.WriteLine($"Rider {domainService.GetFullName(rider)} assigned to Order #{order.OrderID}.");
            return rider;
        }
    }

    private void CompleteDeliveryFlow(Order order, Rider rider)
    {
        Console.WriteLine("\n--- Step 6: Delivery ---");
        Console.Write("Mark order as DELIVERED now? (y/n): ");
        string? answer = Console.ReadLine()?.Trim();
        if (!string.Equals(answer, "y", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine($"Order #{order.OrderID} is out for delivery with {domainService.GetFullName(rider)}.");
            return;
        }

        // If the rider was loaded from DB without CurrentOrder attached, update order and rider cleanly.
        if (rider.CurrentOrder != null && rider.CurrentOrder.OrderID == order.OrderID)
        {
            domainService.RiderCompleteDelivery(rider);
            orderService.UpdateOrder(order);
        }
        else
        {
            domainService.MarkOrderDelivered(order);
            if (rider.Status.Equals("BUSY", StringComparison.OrdinalIgnoreCase))
            {
                Rider freshRider = new Rider(
                    rider.FirstName,
                    rider.LastName,
                    rider.Phone,
                    rider.RiderID,
                    rider.VehicleType,
                    "AVAILABLE");
                riderService.UpdateRider(freshRider);
            }
        }

        Console.WriteLine("\n=============== DELIVERY RECEIPT ===============");
        Console.WriteLine($"Order ID:   #{order.OrderID}");
        Console.WriteLine($"Customer:   {domainService.GetFullName(order.Customer)}");
        Console.WriteLine($"Restaurant: {order.Restaurant.Name}");
        Console.WriteLine($"Rider:      {domainService.GetFullName(rider)}");
        Console.WriteLine($"Total:      {domainService.CalculateOrderTotal(order):F2}");
        Console.WriteLine($"Status:     {order.Status}");
        Console.WriteLine("================================================");
    }

    private static int? ReadIntOrCancel(string prompt, int? allowEmptyDefault = null)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input) && allowEmptyDefault.HasValue)
            {
                return allowEmptyDefault.Value;
            }

            if (int.TryParse(input, out int value))
            {
                return value;
            }

            Console.WriteLine("Please enter a valid number.");
        }
    }
}
