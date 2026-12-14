
using FoodExpress.Dao;
using FoodExpress.Exceptions;
using FoodExpress.Model;
using Microsoft.Data.SqlClient;

namespace FoodExpress;

internal class MainModules
{
    private readonly ICustomerService customerService = new CustomerService();
    private readonly IRestaurantService restaurantService = new RestaurantService();
    private readonly IRiderService riderService = new RiderService();
    private readonly IMenuItemService menuItemService = new MenuItemService();
    private readonly IOrderService orderService = new OrderService();
    private readonly IOrderItemService orderItemService = new OrderItemService();
    private readonly IDomainService domainService;
    private readonly IReportService reportService = new ReportService();
    private readonly IPaymentService paymentService = new PaymentService();
    private readonly IDeliveryMonitorService deliveryMonitorService = new DeliveryMonitorService();
    private readonly FoodExpressFlow appFlow;

    public MainModules()
    {
        domainService = new DomainService(
            customerService,
            restaurantService,
            menuItemService,
            riderService,
            orderService,
            orderItemService);

        appFlow = new FoodExpressFlow(
            customerService,
            restaurantService,
            menuItemService,
            riderService,
            orderService,
            domainService,
            paymentService,
            deliveryMonitorService);
    }
    public void Start()
    {
        while (true)
        {
            Console.WriteLine("\n========== FOOD EXPRESS ==========");
            Console.WriteLine("1. Place New Order");
            Console.WriteLine("2. Track & Advance Existing Order");
            Console.WriteLine("3. Check Delivery Timeouts ");
            Console.WriteLine("4. Reports");
            Console.WriteLine("5. Admin Menu");
            Console.WriteLine("0. Exit");

            Console.Write("\nEnter your choice: ");
            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input! Please enter a number.");
                continue;
            }

            try
            {
                switch (choice)
                {
                    case 1:
                        appFlow.RunNewOrderFlow();
                        break;

                    case 2:
                        appFlow.RunContinueOrderFlow();
                        break;

                    case 3:
                        appFlow.RunDeliveryMonitorFlow();
                        break;

                    case 4:
                        ReportsMenu();
                        break;

                    case 5:
                        ManagementMenu();
                        break;

                    case 0:
                        Console.WriteLine("Thank you for using FoodExpress!");
                        return;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
            catch (EmptyOrderException ex)
            {
                Console.WriteLine($"Empty order error: {ex.Message}");
            }
            catch (RestaurantAtCapacityException ex)
            {
                Console.WriteLine($"Restaurant capacity notice: {ex.Message}");
            }
            catch (RiderUnavailableException ex)
            {
                Console.WriteLine($"Rider unavailable: {ex.Message}");
            }
            catch (InvalidMenuItemException ex)
            {
                Console.WriteLine($"Invalid menu item: {ex.Message}");
            }
            catch (OrderNotFoundException ex)
            {
                Console.WriteLine($"Order not found: {ex.Message}");
            }
            catch (PaymentDeclinedException ex)
            {
                Console.WriteLine($"Payment declined: {ex.Message}");
            }
            catch (DeliveryTimeoutException ex)
            {
                Console.WriteLine($"Delivery timeout escalated: {ex.Message}");
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Database error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    private void ManagementMenu()
    {
        while (true)
        {
            Console.WriteLine("\n--- Management / Admin Menu ---");
            Console.WriteLine("1. Customer Operations");
            Console.WriteLine("2. Restaurant Operations");
            Console.WriteLine("3. Menu Item Operations");
            Console.WriteLine("4. Rider Operations");
            Console.WriteLine("5. Order Operations");
            Console.WriteLine("6. Order Item Operations");
            Console.WriteLine("7. Domain Operations");
            Console.WriteLine("0. Back to Main Flow");

            Console.Write("\nEnter your choice: ");
            if (!int.TryParse(Console.ReadLine(), out int choice))
            {
                Console.WriteLine("Invalid input! Please enter a number.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    CustomerMenu();
                    break;
                case 2:
                    RestaurantMenu();
                    break;
                case 3:
                    MenuItemMenu();
                    break;
                case 4:
                    RiderMenu();
                    break;
                case 5:
                    OrderMenu();
                    break;
                case 6:
                    OrderItemMenu();
                    break;
                case 7:
                    DomainOperationsMenu();
                    break;
                case 0:
                    return;
                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }


    private void CustomerMenu()
    {
        Console.WriteLine("\n--- Customer Management ---");
        Console.WriteLine("1. Get Customer By ID");
        Console.WriteLine("2. Get All Customers");
        Console.WriteLine("3. Add Customer");
        Console.WriteLine("4. Update Customer");
        Console.WriteLine("5. Delete Customer");
        Console.WriteLine("6. Get Customer Full Name");

        Console.WriteLine("Enter your choice:");
        int choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
            {
                Console.WriteLine("Enter Customer ID:");
                int id = Convert.ToInt32(Console.ReadLine());

                Customer? customer = customerService.GetCustomerById(id);

                Console.WriteLine(customer != null
                    ? customer
                    : "Customer not found!");

                break;
            }

            case 2:
                foreach (Customer c in customerService.GetAllCustomers())
                    Console.WriteLine(c);
                break;

            case 3:
            {
                Console.WriteLine("Enter Customer First Name:");
                string firstName = Console.ReadLine()!;

                Console.WriteLine("Enter Customer Last Name:");
                string lastName = Console.ReadLine()!;

                Console.WriteLine("Enter Customer Phone:");
                string phone = Console.ReadLine()!;

                Console.WriteLine("Enter Customer Address:");
                string address = Console.ReadLine()!;

                Customer newCustomer =
                    new Customer(firstName, lastName, phone, address);

                customerService.AddCustomer(newCustomer);

                Console.WriteLine("Customer added successfully!");
                break;
            }

            case 4:
            {
                Console.WriteLine("Enter Customer ID to update:");
                int customerID = Convert.ToInt32(Console.ReadLine());

                Customer? existingCustomer =
                    customerService.GetCustomerById(customerID);

                if (existingCustomer == null)
                {
                    Console.WriteLine("Customer not found!");
                    break;
                }

                Console.WriteLine("Enter Customer First Name:");
                string firstName = Console.ReadLine()!;

                Console.WriteLine("Enter Customer Last Name:");
                string lastName = Console.ReadLine()!;

                Console.WriteLine("Enter Customer Phone:");
                string phone = Console.ReadLine()!;

                Console.WriteLine("Enter Customer Address:");
                string address = Console.ReadLine()!;

                Customer updatedCustomer =
                    new Customer(firstName, lastName, phone, customerID, address);

                customerService.UpdateCustomer(updatedCustomer);

                Console.WriteLine("Customer updated successfully!");
                break;
            }

            case 5:
            {
                Console.WriteLine("Enter Customer ID:");
                int deleteId = Convert.ToInt32(Console.ReadLine());

                customerService.DeleteCustomer(deleteId);

                Console.WriteLine("Customer deleted!");
                break;
            }

            case 6:
            {
                Console.WriteLine("Enter Customer ID:");
                int id = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine($"Full Name: {customerService.GetCustomerFullName(id)}");
                break;
            }

            default:
                Console.WriteLine("Invalid choice!");
                break;
        }
    }

    // RESTAURANT MENU

    private void RestaurantMenu()
    {
        Console.WriteLine("\n--- Restaurant Management ---");
        Console.WriteLine("1. Get Restaurant By ID");
        Console.WriteLine("2. Get All Restaurants");
        Console.WriteLine("3. Add Restaurant");
        Console.WriteLine("4. Update Restaurant");
        Console.WriteLine("5. Delete Restaurant");
        Console.WriteLine("6. Check Restaurant Capacity");
        Console.WriteLine("7. Accept Order");

        Console.WriteLine("Enter your choice:");
        int choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
            {
                Console.WriteLine("Enter Restaurant ID:");
                int id = Convert.ToInt32(Console.ReadLine());

                Restaurant? restaurant =
                    restaurantService.GetRestaurantById(id);

                Console.WriteLine(restaurant != null
                    ? restaurant
                    : "Restaurant not found!");

                break;
            }

            case 2:
                foreach (Restaurant r in restaurantService.GetAllRestaurants())
                    Console.WriteLine(r);
                break;

            case 3:
            {
                Console.WriteLine("Enter Restaurant Name:");
                string name = Console.ReadLine()!;

                Console.WriteLine("Enter Cuisine:");
                string cuisine = Console.ReadLine()!;

                Console.WriteLine("Enter City:");
                string city = Console.ReadLine()!;

                Console.WriteLine("Enter Capacity Per Hour:");
                int capacity = Convert.ToInt32(Console.ReadLine());

                Restaurant restaurant =
                    new Restaurant(name, cuisine, city, capacity);

                restaurantService.AddRestaurant(restaurant);

                Console.WriteLine("Restaurant added successfully!");
                break;
            }

            case 4:
            {
                Console.WriteLine("Enter Restaurant ID to update:");
                int id = Convert.ToInt32(Console.ReadLine());

                if (restaurantService.GetRestaurantById(id) == null)
                {
                    Console.WriteLine("Restaurant not found!");
                    break;
                }

                Console.WriteLine("Enter Restaurant Name:");
                string name = Console.ReadLine()!;

                Console.WriteLine("Enter Cuisine:");
                string cuisine = Console.ReadLine()!;

                Console.WriteLine("Enter City:");
                string city = Console.ReadLine()!;

                Console.WriteLine("Enter Capacity Per Hour:");
                int capacity = Convert.ToInt32(Console.ReadLine());

                Restaurant updated =
                    new Restaurant(id, name, cuisine, city, capacity);

                restaurantService.UpdateRestaurant(updated);

                Console.WriteLine("Restaurant updated successfully!");
                break;
            }

            case 5:
            {
                Console.WriteLine("Enter Restaurant ID:");
                int deleteId = Convert.ToInt32(Console.ReadLine());

                restaurantService.DeleteRestaurant(deleteId);

                Console.WriteLine("Restaurant deleted!");
                break;
            }

            case 6:
            {
                Console.WriteLine("Enter Restaurant ID:");
                int id = Convert.ToInt32(Console.ReadLine());
                Restaurant? restaurant = restaurantService.GetRestaurantById(id);
                if (restaurant == null)
                {
                    Console.WriteLine("Restaurant not found!");
                    break;
                }
                Console.WriteLine($"At Capacity: {restaurantService.IsAtCapacity(restaurant)} ({restaurant.CurrentQueueSize}/{restaurant.CapacityPerHour})");
                break;
            }

            case 7:
            {
                Console.WriteLine("Enter Restaurant ID:");
                int restaurantId = Convert.ToInt32(Console.ReadLine());
                Restaurant? restaurant = restaurantService.GetRestaurantById(restaurantId);
                if (restaurant == null)
                {
                    Console.WriteLine("Restaurant not found!");
                    break;
                }

                Console.WriteLine("Enter Order ID:");
                int orderId = Convert.ToInt32(Console.ReadLine());
                Order? order = orderService.GetOrderById(orderId);
                if (order == null)
                {
                    Console.WriteLine("Order not found!");
                    break;
                }

                restaurantService.AcceptOrder(restaurant, order);
                Console.WriteLine($"Order #{order.OrderID} accepted by {restaurant.Name}.");
                break;
            }

            default:
                Console.WriteLine("Invalid choice!");
                break;
        }
    }

    // RIDER MENU

    private void RiderMenu()
    {
        Console.WriteLine("\n--- Rider Management ---");
        Console.WriteLine("1. Get Rider By ID");
        Console.WriteLine("2. Get All Riders");
        Console.WriteLine("3. Add Rider");
        Console.WriteLine("4. Update Rider");
        Console.WriteLine("5. Delete Rider");
        Console.WriteLine("6. Get Rider Full Name");
        Console.WriteLine("7. Accept Order");
        Console.WriteLine("8. Complete Delivery");

        Console.WriteLine("Enter your choice:");
        int choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
            {
                Console.WriteLine("Enter Rider ID:");
                int id = Convert.ToInt32(Console.ReadLine());

                Rider? rider = riderService.GetRiderById(id);

                Console.WriteLine(rider != null
                    ? rider
                    : "Rider not found!");

                break;
            }

            case 2:
                foreach (Rider r in riderService.GetAllRiders())
                    Console.WriteLine(r);
                break;

            case 3:
            {
                Console.WriteLine("Enter First Name:");
                string firstName = Console.ReadLine()!;

                Console.WriteLine("Enter Last Name:");
                string lastName = Console.ReadLine()!;

                Console.WriteLine("Enter Vehicle Type:");
                string vehicleType = Console.ReadLine()!;

                Console.WriteLine("Enter Status (AVAILABLE / BUSY / Offline):");
                string status = Console.ReadLine()!;

                Rider rider =
                    new Rider(firstName, lastName, "N/A", 0, vehicleType, status);

                riderService.AddRider(rider);

                Console.WriteLine("Rider added successfully!");
                break;
            }

            case 4:
            {
                Console.WriteLine("Enter Rider ID to update:");
                int id = Convert.ToInt32(Console.ReadLine());

                if (riderService.GetRiderById(id) == null)
                {
                    Console.WriteLine("Rider not found!");
                    break;
                }

                Console.WriteLine("Enter First Name:");
                string firstName = Console.ReadLine()!;

                Console.WriteLine("Enter Last Name:");
                string lastName = Console.ReadLine()!;

                Console.WriteLine("Enter Vehicle Type:");
                string vehicleType = Console.ReadLine()!;

                Console.WriteLine("Enter Status (AVAILABLE / BUSY / Offline):");
                string status = Console.ReadLine()!;

                Rider updated =
                    Rider.FromDatabase(id, firstName, lastName, vehicleType, status);

                riderService.UpdateRider(updated);

                Console.WriteLine("Rider updated successfully!");
                break;
            }

            case 5:
            {
                Console.WriteLine("Enter Rider ID:");
                int deleteId = Convert.ToInt32(Console.ReadLine());

                riderService.DeleteRider(deleteId);

                Console.WriteLine("Rider deleted!");
                break;
            }

            case 6:
            {
                Console.WriteLine("Enter Rider ID:");
                int id = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine($"Full Name: {riderService.GetRiderFullName(id)}");
                break;
            }

            case 7:
            {
                Console.WriteLine("Enter Rider ID:");
                int riderId = Convert.ToInt32(Console.ReadLine());
                Rider? rider = riderService.GetRiderById(riderId);
                if (rider == null)
                {
                    Console.WriteLine("Rider not found!");
                    break;
                }

                Console.WriteLine("Enter Order ID:");
                int orderId = Convert.ToInt32(Console.ReadLine());
                Order? order = orderService.GetOrderById(orderId);
                if (order == null)
                {
                    Console.WriteLine("Order not found!");
                    break;
                }

                riderService.AcceptOrder(rider, order);
                orderService.UpdateOrder(order);
                Console.WriteLine($"Rider {rider.GetFullName()} accepted Order #{order.OrderID}.");
                break;
            }

            case 8:
            {
                Console.WriteLine("Enter Rider ID:");
                int riderId = Convert.ToInt32(Console.ReadLine());
                Rider? rider = riderService.GetRiderById(riderId);
                if (rider == null)
                {
                    Console.WriteLine("Rider not found!");
                    break;
                }

                Order? currentOrder = rider.CurrentOrder;
                riderService.CompleteDelivery(rider);
                if (currentOrder != null)
                {
                    orderService.UpdateOrder(currentOrder);
                }
                Console.WriteLine($"Rider {rider.GetFullName()} completed delivery.");
                break;
            }

            default:
                Console.WriteLine("Invalid choice!");
                break;
        }
    }

    // MENU ITEM MENU

    private void MenuItemMenu()
    {
        Console.WriteLine("\n--- Menu Item Management ---");
        Console.WriteLine("1. Get Menu Item By ID");
        Console.WriteLine("2. Get All Menu Items");
        Console.WriteLine("3. Add Menu Item");
        Console.WriteLine("4. Update Menu Item");
        Console.WriteLine("5. Delete Menu Item");
        Console.WriteLine("6. Update Menu Item Price");

        Console.WriteLine("Enter your choice:");
        int choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
            {
                Console.WriteLine("Enter Item ID:");
                int id = Convert.ToInt32(Console.ReadLine());

                MenuItem? item = menuItemService.GetMenuItemById(id);

                Console.WriteLine(item != null
                    ? item
                    : "Menu item not found!");

                break;
            }

            case 2:
                foreach (MenuItem m in menuItemService.GetAllMenuItems())
                    Console.WriteLine(m);
                break;

            case 3:
            {
                Console.WriteLine("Enter Restaurant ID:");
                int restaurantId = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Enter Item Name:");
                string name = Console.ReadLine()!;

                Console.WriteLine("Enter Price:");
                decimal price = Convert.ToDecimal(Console.ReadLine());

                MenuItem item =
                    new MenuItem(0, restaurantId, name, price);

                menuItemService.AddMenuItem(item);

                Console.WriteLine("Menu item added successfully!");
                break;
            }

            case 4:
            {
                Console.WriteLine("Enter Item ID to update:");
                int id = Convert.ToInt32(Console.ReadLine());

                if (menuItemService.GetMenuItemById(id) == null)
                {
                    Console.WriteLine("Menu item not found!");
                    break;
                }

                Console.WriteLine("Enter Restaurant ID:");
                int restaurantId = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Enter Item Name:");
                string name = Console.ReadLine()!;

                Console.WriteLine("Enter Price:");
                decimal price = Convert.ToDecimal(Console.ReadLine());

                MenuItem updated =
                    new MenuItem(id, restaurantId, name, price);

                menuItemService.UpdateMenuItem(updated);

                Console.WriteLine("Menu item updated successfully!");
                break;
            }

            case 5:
            {
                Console.WriteLine("Enter Item ID:");
                int deleteId = Convert.ToInt32(Console.ReadLine());

                menuItemService.DeleteMenuItem(deleteId);

                Console.WriteLine("Menu item deleted!");
                break;
            }

            case 6:
            {
                Console.WriteLine("Enter Item ID:");
                int id = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Enter New Price:");
                decimal newPrice = Convert.ToDecimal(Console.ReadLine());

                menuItemService.UpdatePrice(id, newPrice);
                break;
            }

            default:
                Console.WriteLine("Invalid choice!");
                break;
        }
    }

    // ORDER MENU

    private void OrderMenu()
    {
        Console.WriteLine("\n--- Order Management ---");
        Console.WriteLine("1. Get Order By ID");
        Console.WriteLine("2. Get All Orders");
        Console.WriteLine("3. Add Order");
        Console.WriteLine("4. Update Order");
        Console.WriteLine("5. Delete Order");
        Console.WriteLine("6. Place Order");
        Console.WriteLine("7. Calculate Order Total");
        Console.WriteLine("8. Assign Rider to Order");
        Console.WriteLine("9. Mark Order Delivered");

        Console.WriteLine("Enter your choice:");
        int choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
            {
                Console.WriteLine("Enter Order ID:");
                int id = Convert.ToInt32(Console.ReadLine());

                Order? order = orderService.GetOrderById(id);

                Console.WriteLine(order != null
                    ? order
                    : "Order not found!");

                break;
            }

            case 2:
                foreach (Order o in orderService.GetAllOrders())
                    Console.WriteLine(o);
                break;

            case 3:
            {
                Console.WriteLine("Enter Customer ID:");
                int customerId = Convert.ToInt32(Console.ReadLine());

                Customer? customer =
                    customerService.GetCustomerById(customerId);

                if (customer == null)
                {
                    Console.WriteLine("Customer not found!");
                    break;
                }

                Console.WriteLine("Enter Restaurant ID:");
                int restaurantId = Convert.ToInt32(Console.ReadLine());

                Restaurant? restaurant =
                    restaurantService.GetRestaurantById(restaurantId);

                if (restaurant == null)
                {
                    Console.WriteLine("Restaurant not found!");
                    break;
                }

                Console.WriteLine("Enter Menu Item ID:");
                int itemId = Convert.ToInt32(Console.ReadLine());

                MenuItem? menuItem =
                    menuItemService.GetMenuItemById(itemId);

                if (menuItem == null)
                {
                    Console.WriteLine("Menu item not found!");
                    break;
                }

                Console.WriteLine("Enter Quantity:");
                int quantity = Convert.ToInt32(Console.ReadLine());

                List<OrderItem> items = new List<OrderItem>
                {
                    new OrderItem(0, menuItem, quantity)
                };

                Order newOrder =
                    new Order(0, customer, restaurant, items);

                orderService.AddOrder(newOrder);

                Console.WriteLine("Order added successfully!");
                break;
            }

            case 4:
            {
                Console.WriteLine("Enter Order ID to update:");
                int id = Convert.ToInt32(Console.ReadLine());

                Order? existing = orderService.GetOrderById(id);

                if (existing == null)
                {
                    Console.WriteLine("Order not found!");
                    break;
                }

                Console.WriteLine("Enter New Status (Placed / Preparing / Delivered / PendingPayment):");
                string status = Console.ReadLine()!;

                existing.UpdateStatus(status);

                Console.WriteLine("Enter Rider ID (0 to leave unassigned):");
                int riderId = Convert.ToInt32(Console.ReadLine());

                if (riderId > 0)
                {
                    Rider? rider = riderService.GetRiderById(riderId);

                    if (rider == null)
                    {
                        Console.WriteLine("Rider not found!");
                        break;
                    }

                    existing.SetRider(rider);
                }
                else
                {
                    existing.SetRider(null);
                }

                orderService.UpdateOrder(existing);

                Console.WriteLine("Order updated successfully!");
                break;
            }

            case 5:
            {
                Console.WriteLine("Enter Order ID:");
                int deleteId = Convert.ToInt32(Console.ReadLine());

                orderService.DeleteOrder(deleteId);

                Console.WriteLine("Order deleted!");
                break;
            }

            case 6:
            {
                Console.WriteLine("Enter Customer ID:");
                int customerId = Convert.ToInt32(Console.ReadLine());
                Customer? customer = customerService.GetCustomerById(customerId);
                if (customer == null)
                {
                    Console.WriteLine("Customer not found!");
                    break;
                }

                Console.WriteLine("Enter Restaurant ID:");
                int restaurantId = Convert.ToInt32(Console.ReadLine());
                Restaurant? restaurant = restaurantService.GetRestaurantById(restaurantId);
                if (restaurant == null)
                {
                    Console.WriteLine("Restaurant not found!");
                    break;
                }

                Console.WriteLine("Enter Menu Item ID:");
                int itemId = Convert.ToInt32(Console.ReadLine());
                MenuItem? menuItem = menuItemService.GetMenuItemById(itemId);
                if (menuItem == null)
                {
                    Console.WriteLine("Menu item not found!");
                    break;
                }

                Console.WriteLine("Enter Quantity:");
                int quantity = Convert.ToInt32(Console.ReadLine());

                List<OrderItem> items = new List<OrderItem>
                {
                    new OrderItem(0, menuItem, quantity)
                };

                Order newOrder = new Order(0, customer, restaurant, items);
                orderService.PlaceOrder(newOrder);
                break;
            }

            case 7:
            {
                Console.WriteLine("Enter Order ID:");
                int id = Convert.ToInt32(Console.ReadLine());
                decimal total = orderService.CalculateTotal(id);
                Console.WriteLine($"Order #{id} Total: {total:F2}");
                break;
            }

            case 8:
            {
                Console.WriteLine("Enter Order ID:");
                int orderId = Convert.ToInt32(Console.ReadLine());
                Order? order = orderService.GetOrderById(orderId);
                if (order == null)
                {
                    Console.WriteLine("Order not found!");
                    break;
                }

                Console.WriteLine("Enter Rider ID:");
                int riderId = Convert.ToInt32(Console.ReadLine());
                Rider? rider = riderService.GetRiderById(riderId);
                if (rider == null)
                {
                    Console.WriteLine("Rider not found!");
                    break;
                }

                orderService.AssignRider(order, rider);
                riderService.UpdateRider(rider);
                Console.WriteLine($"Rider {rider.GetFullName()} assigned to Order #{order.OrderID}.");
                break;
            }

            case 9:
            {
                Console.WriteLine("Enter Order ID:");
                int orderId = Convert.ToInt32(Console.ReadLine());
                Order? order = orderService.GetOrderById(orderId);
                if (order == null)
                {
                    Console.WriteLine("Order not found!");
                    break;
                }

                orderService.MarkDelivered(order);
                Console.WriteLine($"Order #{order.OrderID} marked as DELIVERED.");
                break;
            }

            default:
                Console.WriteLine("Invalid choice!");
                break;
        }
    }

    // ORDER ITEM MENU

    private void OrderItemMenu()
    {
        Console.WriteLine("\n--- Order Item Management ---");
        Console.WriteLine("1. Get Order Item By ID");
        Console.WriteLine("2. Get All Order Items");
        Console.WriteLine("3. Add Order Item");
        Console.WriteLine("4. Update Order Item");
        Console.WriteLine("5. Delete Order Item");
        Console.WriteLine("6. Calculate Order Item Subtotal");

        Console.WriteLine("Enter your choice:");
        int choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
            {
                Console.WriteLine("Enter Order Item ID:");
                int id = Convert.ToInt32(Console.ReadLine());

                OrderItem? item =
                    orderItemService.GetOrderItemById(id);

                Console.WriteLine(item != null
                    ? item
                    : "Order item not found!");

                break;
            }

            case 2:
                foreach (OrderItem oi in orderItemService.GetAllOrderItems())
                    Console.WriteLine(oi);
                break;

            case 3:
            {
                Console.WriteLine("Enter Order ID:");
                int orderId = Convert.ToInt32(Console.ReadLine());

                Order? order = orderService.GetOrderById(orderId);

                if (order == null)
                {
                    Console.WriteLine("Order not found!");
                    break;
                }

                Console.WriteLine("Enter Menu Item ID:");
                int itemId = Convert.ToInt32(Console.ReadLine());

                MenuItem? menuItem =
                    menuItemService.GetMenuItemById(itemId);

                if (menuItem == null)
                {
                    Console.WriteLine("Menu item not found!");
                    break;
                }

                Console.WriteLine("Enter Quantity:");
                int quantity = Convert.ToInt32(Console.ReadLine());

                OrderItem newOrderItem =
                    new OrderItem(0, orderId, menuItem, quantity);

                orderItemService.AddOrderItem(newOrderItem);

                Console.WriteLine("Order item added successfully!");
                break;
            }

            case 4:
            {
                Console.WriteLine("Enter Order Item ID to update:");
                int id = Convert.ToInt32(Console.ReadLine());

                OrderItem? existing =
                    orderItemService.GetOrderItemById(id);

                if (existing == null)
                {
                    Console.WriteLine("Order item not found!");
                    break;
                }

                Console.WriteLine("Enter Menu Item ID:");
                int itemId = Convert.ToInt32(Console.ReadLine());

                MenuItem? menuItem =
                    menuItemService.GetMenuItemById(itemId);

                if (menuItem == null)
                {
                    Console.WriteLine("Menu item not found!");
                    break;
                }

                Console.WriteLine("Enter Quantity:");
                int quantity = Convert.ToInt32(Console.ReadLine());

                OrderItem updated =
                    new OrderItem(id, existing.OrderID, menuItem, quantity);

                orderItemService.UpdateOrderItem(updated);

                Console.WriteLine("Order item updated successfully!");
                break;
            }

            case 5:
            {
                Console.WriteLine("Enter Order Item ID:");
                int deleteId = Convert.ToInt32(Console.ReadLine());

                orderItemService.DeleteOrderItem(deleteId);

                Console.WriteLine("Order item deleted!");
                break;
            }

            case 6:
            {
                Console.WriteLine("Enter Order Item ID:");
                int id = Convert.ToInt32(Console.ReadLine());
                decimal subtotal = orderItemService.Subtotal(id);
                Console.WriteLine($"OrderItem #{id} Subtotal: {subtotal:F2}");
                break;
            }

            default:
                Console.WriteLine("Invalid choice!");
                break;
        }
    }


    

    private void DomainOperationsMenu()
    {
        Console.WriteLine("\n--- Domain Operations (Section 4.1) ---");
        Console.WriteLine("1. Person: Get Full Name (Customer / Rider)");
        Console.WriteLine("2. Customer: Place Order");
        Console.WriteLine("3. Rider: Accept Order");
        Console.WriteLine("4. Rider: Complete Delivery");
        Console.WriteLine("5. Restaurant: Accept Order");
        Console.WriteLine("6. Restaurant: Check Capacity (IsAtCapacity)");
        Console.WriteLine("7. MenuItem: Update Price");
        Console.WriteLine("8. Order: Calculate Total");
        Console.WriteLine("9. Order: Assign Rider");
        Console.WriteLine("10. Order: Mark Delivered");
        Console.WriteLine("11. OrderItem: Calculate Subtotal");

        Console.WriteLine("Enter your choice:");
        int choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
            {
                Console.WriteLine("Select Person Type (1. Customer, 2. Rider):");
                int type = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter ID:");
                int id = Convert.ToInt32(Console.ReadLine());

                Person? person = type == 1
                    ? customerService.GetCustomerById(id)
                    : riderService.GetRiderById(id);

                if (person == null)
                {
                    Console.WriteLine("Person not found!");
                    break;
                }

                Console.WriteLine($"Full Name ({person.GetRole()}): {domainService.GetFullName(person)}");
                break;
            }

            case 2:
            {
                Console.WriteLine("Enter Customer ID:");
                int customerId = Convert.ToInt32(Console.ReadLine());
                Customer? customer = customerService.GetCustomerById(customerId);
                if (customer == null)
                {
                    Console.WriteLine("Customer not found!");
                    break;
                }

                Console.WriteLine("Enter Restaurant ID:");
                int restaurantId = Convert.ToInt32(Console.ReadLine());
                Restaurant? restaurant = restaurantService.GetRestaurantById(restaurantId);
                if (restaurant == null)
                {
                    Console.WriteLine("Restaurant not found!");
                    break;
                }

                Console.WriteLine("Enter Menu Item ID:");
                int itemId = Convert.ToInt32(Console.ReadLine());
                MenuItem? menuItem = menuItemService.GetMenuItemById(itemId);
                if (menuItem == null)
                {
                    Console.WriteLine("Menu item not found!");
                    break;
                }

                Console.WriteLine("Enter Quantity:");
                int quantity = Convert.ToInt32(Console.ReadLine());

                Order order = new Order(0, customer, restaurant, new List<OrderItem> { new OrderItem(0, menuItem, quantity) });
                domainService.CustomerPlaceOrder(customer, order);
                Console.WriteLine($"Order placed in {customer.GetFullName()}'s history. Total: {domainService.CalculateOrderTotal(order):F2}");
                break;
            }

            case 3:
            {
                Console.WriteLine("Enter Rider ID:");
                int riderId = Convert.ToInt32(Console.ReadLine());
                Rider? rider = riderService.GetRiderById(riderId);
                if (rider == null)
                {
                    Console.WriteLine("Rider not found!");
                    break;
                }

                Console.WriteLine("Enter Order ID:");
                int orderId = Convert.ToInt32(Console.ReadLine());
                Order? order = orderService.GetOrderById(orderId);
                if (order == null)
                {
                    Console.WriteLine("Order not found!");
                    break;
                }

                domainService.RiderAcceptOrder(rider, order);
                orderService.UpdateOrder(order);
                Console.WriteLine($"Rider {rider.GetFullName()} accepted Order #{order.OrderID}.");
                break;
            }

            case 4:
            {
                Console.WriteLine("Enter Rider ID:");
                int riderId = Convert.ToInt32(Console.ReadLine());
                Rider? rider = riderService.GetRiderById(riderId);
                if (rider == null)
                {
                    Console.WriteLine("Rider not found!");
                    break;
                }

                Order? currentOrder = rider.CurrentOrder;
                domainService.RiderCompleteDelivery(rider);
                if (currentOrder != null)
                {
                    orderService.UpdateOrder(currentOrder);
                }
                Console.WriteLine($"Rider {rider.GetFullName()} completed delivery.");
                break;
            }

            case 5:
            {
                Console.WriteLine("Enter Restaurant ID:");
                int restaurantId = Convert.ToInt32(Console.ReadLine());
                Restaurant? restaurant = restaurantService.GetRestaurantById(restaurantId);
                if (restaurant == null)
                {
                    Console.WriteLine("Restaurant not found!");
                    break;
                }

                Console.WriteLine("Enter Order ID:");
                int orderId = Convert.ToInt32(Console.ReadLine());
                Order? order = orderService.GetOrderById(orderId);
                if (order == null)
                {
                    Console.WriteLine("Order not found!");
                    break;
                }

                domainService.RestaurantAcceptOrder(restaurant, order);
                Console.WriteLine($"Restaurant {restaurant.Name} accepted Order #{order.OrderID}.");
                break;
            }

            case 6:
            {
                Console.WriteLine("Enter Restaurant ID:");
                int restaurantId = Convert.ToInt32(Console.ReadLine());
                Restaurant? restaurant = restaurantService.GetRestaurantById(restaurantId);
                if (restaurant == null)
                {
                    Console.WriteLine("Restaurant not found!");
                    break;
                }

                Console.WriteLine($"At Capacity: {domainService.IsRestaurantAtCapacity(restaurant)} ({restaurant.CurrentQueueSize}/{restaurant.CapacityPerHour})");
                break;
            }

            case 7:
            {
                Console.WriteLine("Enter Menu Item ID:");
                int itemId = Convert.ToInt32(Console.ReadLine());
                MenuItem? menuItem = menuItemService.GetMenuItemById(itemId);
                if (menuItem == null)
                {
                    Console.WriteLine("Menu item not found!");
                    break;
                }

                Console.WriteLine("Enter New Price:");
                decimal newPrice = Convert.ToDecimal(Console.ReadLine());

                domainService.UpdateMenuItemPrice(menuItem, newPrice);
                break;
            }

            case 8:
            {
                Console.WriteLine("Enter Order ID:");
                int orderId = Convert.ToInt32(Console.ReadLine());
                Order? order = orderService.GetOrderById(orderId);
                if (order == null)
                {
                    Console.WriteLine("Order not found!");
                    break;
                }

                Console.WriteLine($"Order #{order.OrderID} Total: {domainService.CalculateOrderTotal(order):F2}");
                break;
            }

            case 9:
            {
                Console.WriteLine("Enter Order ID:");
                int orderId = Convert.ToInt32(Console.ReadLine());
                Order? order = orderService.GetOrderById(orderId);
                if (order == null)
                {
                    Console.WriteLine("Order not found!");
                    break;
                }

                Console.WriteLine("Enter Rider ID:");
                int riderId = Convert.ToInt32(Console.ReadLine());
                Rider? rider = riderService.GetRiderById(riderId);
                if (rider == null)
                {
                    Console.WriteLine("Rider not found!");
                    break;
                }

                domainService.AssignRiderToOrder(order, rider);
                riderService.UpdateRider(rider);
                Console.WriteLine($"Rider {rider.GetFullName()} assigned to Order #{order.OrderID}.");
                break;
            }

            case 10:
            {
                Console.WriteLine("Enter Order ID:");
                int orderId = Convert.ToInt32(Console.ReadLine());
                Order? order = orderService.GetOrderById(orderId);
                if (order == null)
                {
                    Console.WriteLine("Order not found!");
                    break;
                }

                domainService.MarkOrderDelivered(order);
                Console.WriteLine($"Order #{order.OrderID} marked as DELIVERED.");
                break;
            }

            case 11:
            {
                Console.WriteLine("Enter Order Item ID:");
                int orderItemId = Convert.ToInt32(Console.ReadLine());
                OrderItem? orderItem = orderItemService.GetOrderItemById(orderItemId);
                if (orderItem == null)
                {
                    Console.WriteLine("Order item not found!");
                    break;
                }

                Console.WriteLine($"OrderItem #{orderItem.OrderItemID} Subtotal: {domainService.CalculateOrderItemSubtotal(orderItem):F2}");
                break;
            }

            default:
                Console.WriteLine("Invalid choice!");
                break;
        }
    }

   

    private void ReportsMenu()
    {
        Console.WriteLine("\n--- Reports ---");
        Console.WriteLine("1. Top Selling Items");
        Console.WriteLine("2. Busiest Restaurants");
        Console.WriteLine("3. Average Delivery Time by Restaurant");
        Console.WriteLine("4. Idle Riders");
        Console.WriteLine("5. Revenue by Restaurant");
        Console.WriteLine("6. Frequent Customers");
        Console.WriteLine("7. Run All Reports");

        Console.WriteLine("Enter your choice:");
        int choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            case 1:
                Console.WriteLine("Enter Top N:");
                PrintTopSellingItems(Convert.ToInt32(Console.ReadLine()));
                break;

            case 2:
                Console.WriteLine("Enter Top N:");
                PrintBusiestRestaurants(Convert.ToInt32(Console.ReadLine()));
                break;

            case 3:
                PrintAverageDeliveryTimeByRestaurant();
                break;

            case 4:
                Console.WriteLine("Enter Idle Threshold in Minutes (0 for all AVAILABLE riders):");
                PrintIdleRiders(Convert.ToInt32(Console.ReadLine()));
                break;

            case 5:
                PrintRevenueByRestaurant();
                break;

            case 6:
                Console.WriteLine("Enter Minimum Order Count:");
                PrintFrequentCustomers(Convert.ToInt32(Console.ReadLine()));
                break;

            case 7:
                PrintTopSellingItems(5);
                PrintBusiestRestaurants(5);
                PrintAverageDeliveryTimeByRestaurant();
                PrintIdleRiders(0);
                PrintRevenueByRestaurant();
                PrintFrequentCustomers(1);
                break;

            default:
                Console.WriteLine("Invalid choice!");
                break;
        }
    }

    private void PrintTopSellingItems(int topN)
    {
        List<TopSellingItemReport> results = reportService.GetTopSellingItems(topN);

        Console.WriteLine($"\n[Top {topN} Selling Items]");
        if (results.Count == 0)
        {
            Console.WriteLine("No order items found.");
            return;
        }

        foreach (TopSellingItemReport r in results)
        {
            Console.WriteLine($"{r.Item.Name} (Item #{r.Item.MenuItemID}) -> Qty Sold: {r.TotalQuantity}");
        }
    }

    private void PrintBusiestRestaurants(int topN)
    {
        List<BusiestRestaurantReport> results = reportService.GetBusiestRestaurants(topN);

        Console.WriteLine($"\n[Top {topN} Busiest Restaurants]");
        if (results.Count == 0)
        {
            Console.WriteLine("No orders found.");
            return;
        }

        foreach (BusiestRestaurantReport r in results)
        {
            Console.WriteLine($"{r.Restaurant.Name} (#{r.Restaurant.RestaurantID}) -> Orders: {r.OrderCount}");
        }
    }

    private void PrintAverageDeliveryTimeByRestaurant()
    {
        List<AverageDeliveryTimeReport> results = reportService.GetAverageDeliveryTimeByRestaurant();

        Console.WriteLine("\n[Average Delivery Time by Restaurant]");
        if (results.Count == 0)
        {
            Console.WriteLine("No delivered orders found.");
            return;
        }

        foreach (AverageDeliveryTimeReport r in results)
        {
            Console.WriteLine($"{r.Restaurant.Name} (#{r.Restaurant.RestaurantID}) -> Avg: {r.AverageMinutes:F2} mins ({r.DeliveredCount} delivered)");
        }
    }

    private void PrintIdleRiders(int thresholdMinutes)
    {
        int minutes = Math.Max(0, thresholdMinutes);
        List<Rider> results = reportService.GetIdleRiders(minutes);

        Console.WriteLine($"\n[Idle Riders (>= {minutes} mins)]");
        if (results.Count == 0)
        {
            Console.WriteLine("No idle riders found.");
            return;
        }

        foreach (Rider r in results)
        {
            Console.WriteLine(r);
        }
    }

    private void PrintRevenueByRestaurant()
    {
        List<RestaurantRevenueReport> results = reportService.GetRevenueByRestaurant();

        Console.WriteLine("\n[Revenue by Restaurant]");
        if (results.Count == 0)
        {
            Console.WriteLine("No orders found.");
            return;
        }

        foreach (RestaurantRevenueReport r in results)
        {
            Console.WriteLine($"{r.Restaurant.Name} (#{r.Restaurant.RestaurantID}) -> Revenue: {r.TotalRevenue:F2}");
        }
    }

    private void PrintFrequentCustomers(int minOrders)
    {
        List<FrequentCustomerReport> results = reportService.GetFrequentCustomers(minOrders);

        Console.WriteLine($"\n[Frequent Customers (> {minOrders} orders)]");
        if (results.Count == 0)
        {
            Console.WriteLine("No frequent customers found.");
            return;
        }

        foreach (FrequentCustomerReport r in results)
        {
            Console.WriteLine($"{r.Customer.GetFullName()} (#{r.Customer.CustomerID}) -> Orders: {r.OrderCount}");
        }
    }
}
