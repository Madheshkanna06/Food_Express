

using FoodExpress.Exceptions;

namespace FoodExpress.Model
{
    public class Restaurant
    {
        public int RestaurantID { get; set; }
        public string Name { get; set; }
        public string Cuisine { get; set; }
        public string City { get; set; }

        public List<MenuItem> Menu { get; private set; }

        public int CapacityPerHour { get; private set; }
        public int CurrentQueueSize { get; private set; }

        public Restaurant(
            string name,
            string cuisine,
            string city,
            int capacityPerHour)
            : this(0, name, cuisine, city, capacityPerHour)
        {
        }

        public Restaurant(
            int restaurantID,
            string name,
            string cuisine,
            string city,
            int capacityPerHour)
        {
            if (capacityPerHour <= 0)
                throw new ArgumentException(
                    "Capacity must be greater than zero.");

            RestaurantID = restaurantID;
            Name = name;
            Cuisine = cuisine;
            City = city;
            CapacityPerHour = capacityPerHour;

            CurrentQueueSize = 0;
            Menu = new List<MenuItem>();
        }

        public bool IsAtCapacity()
        {
            return CurrentQueueSize >= CapacityPerHour;
        }

        public void AcceptOrder(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            if (order.Restaurant != this)
                throw new InvalidOperationException(
                    "Order belongs to another restaurant.");

            if (IsAtCapacity())
                throw new RestaurantAtCapacityException(
                    $"Restaurant '{Name}' has reached its capacity of {CapacityPerHour} orders/hour.");

            order.MarkAcceptedByRestaurant();
            CurrentQueueSize++;
        }

        internal void CompleteOrder()
        {
            if (CurrentQueueSize > 0)
                CurrentQueueSize--;
        }

        public override string ToString()
        {
            return $"Restaurant #{RestaurantID}: {Name} ({Cuisine}) | City: {City} | Capacity/hr: {CapacityPerHour}";
        }
    }
}
