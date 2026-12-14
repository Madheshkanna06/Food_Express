

using FoodExpress.Exceptions;

namespace FoodExpress.Model
{
    public class Order
    {
        public int OrderID { get; set; }
        public Customer Customer { get; private set; }
        public Restaurant Restaurant { get; private set; }
        public List<OrderItem> Items { get; private set; }
        public Rider? Rider { get; private set; }
        public DateTime OrderDate { get; private set; }
        public DateTime? DeliveredAt { get; private set; }
        public string Status { get; private set; }

        private readonly decimal? _persistedTotal;
        private bool _acceptedByRestaurant;

        public Order(
            int orderID,
            Customer customer,
            Restaurant restaurant,
            List<OrderItem> items)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            if (restaurant == null)
                throw new ArgumentNullException(nameof(restaurant));

            if (items == null || items.Count == 0)
                throw new EmptyOrderException(
                    "Order must contain at least one item.");

            if (items.Any(item => item == null))
                throw new ArgumentException(
                    "Order cannot contain null items.");

            if (items.Any(item => item.MenuItem.RestaurantID != 0 && item.MenuItem.RestaurantID != restaurant.RestaurantID))
                throw new InvalidMenuItemException(
                    $"All menu items must belong to restaurant '{restaurant.Name}'.");

            OrderID = orderID;
            Customer = customer;
            Restaurant = restaurant;
            Items = new List<OrderItem>(items);
            OrderDate = DateTime.Now;
            Status = "PENDING";
        }

        private Order(
            int orderID,
            Customer customer,
            Restaurant restaurant,
            List<OrderItem> items,
            Rider? rider,
            DateTime orderDate,
            string status,
            decimal totalAmount)
        {
            OrderID = orderID;
            Customer = customer ?? throw new ArgumentNullException(nameof(customer));
            Restaurant = restaurant ?? throw new ArgumentNullException(nameof(restaurant));
            Items = items ?? new List<OrderItem>();
            Rider = rider;
            OrderDate = orderDate;
            Status = string.IsNullOrWhiteSpace(status) ? "Placed" : status;
            _persistedTotal = totalAmount;
        }

        internal static Order FromDatabase(
            int orderID,
            Customer customer,
            Restaurant restaurant,
            List<OrderItem> items,
            Rider? rider,
            DateTime orderDate,
            string status,
            decimal totalAmount)
        {
            return new Order(orderID, customer, restaurant, items, rider, orderDate, status, totalAmount);
        }

        public decimal CalculateTotal()
        {
            if (Items.Count > 0)
                return Items.Sum(item => item.Subtotal());

            return _persistedTotal ?? 0m;
        }

        public void UpdateStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status))
                throw new ArgumentException("Status cannot be blank.");

            Status = status;
        }


        public void SetRider(Rider? rider)
        {
            Rider = rider;
        }

        public void AssignRider(Rider rider)
        {
            if (rider == null)
                throw new ArgumentNullException(nameof(rider));

            if (!Status.Equals("PENDING", StringComparison.OrdinalIgnoreCase) &&
                !Status.Equals("Placed", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    "Rider can only be assigned to a pending or placed order.");

            if (Rider != null)
                throw new InvalidOperationException(
                    "Order already has a rider.");

            if (!rider.Status.Equals("AVAILABLE", StringComparison.OrdinalIgnoreCase) ||
                rider.CurrentOrder != null)
                throw new RiderUnavailableException(
                    $"Rider {rider.GetFullName()} is not available (Status: {rider.Status}).");

            Rider = rider;
            rider.SetCurrentOrder(this);
        }

        internal void MarkAcceptedByRestaurant()
        {
            if (_acceptedByRestaurant)
                throw new InvalidOperationException(
                    "Order has already been accepted.");

            if (!Status.Equals("PENDING", StringComparison.OrdinalIgnoreCase) &&
                !Status.Equals("Placed", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    "Order is not pending.");

            _acceptedByRestaurant = true;
        }

        public void MarkDelivered()
        {
            if (Rider == null)
                throw new InvalidOperationException(
                    "No rider assigned.");

            if (!Status.Equals("PENDING", StringComparison.OrdinalIgnoreCase) &&
                !Status.Equals("Placed", StringComparison.OrdinalIgnoreCase) &&
                !Status.Equals("Preparing", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    "Order cannot be delivered in its current status.");

            Status = "DELIVERED";
            DeliveredAt = DateTime.Now;

            if (_acceptedByRestaurant)
            {
                Restaurant.CompleteOrder();
                _acceptedByRestaurant = false;
            }
        }

        public override string ToString()
        {
            string riderText = Rider != null ? Rider.GetFullName() : "Unassigned";
            return $"Order #{OrderID}: Customer={Customer.GetFullName()} | Restaurant={Restaurant.Name} | Rider={riderText} | Status={Status} | Date={OrderDate:yyyy-MM-dd HH:mm} | Items={Items.Count} | Total={CalculateTotal():F2}";
        }
    }
}
