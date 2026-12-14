

namespace FoodExpress.Model
{
    public class MenuItem
    {
        public int MenuItemID { get; set; }
        public int RestaurantID { get; set; }
        public string Name { get; set; }
        public decimal Price { get; private set; }

        public MenuItem(int menuItemID, string name, decimal price)
            : this(menuItemID, 0, name, price)
        {
        }

        public MenuItem(int menuItemID, int restaurantID, string name, decimal price)
        {
            if (price < 0)
                throw new ArgumentException(
                    "Price cannot be negative.");

            MenuItemID = menuItemID;
            RestaurantID = restaurantID;
            Name = name;
            Price = price;
        }

        public void UpdatePrice(decimal newPrice)
        {
            if (newPrice < 0)
                throw new ArgumentException(
                    "Price cannot be negative.");

            Price = newPrice;
        }

        public override string ToString()
        {
            return $"MenuItem #{MenuItemID} (Restaurant #{RestaurantID}): {Name} | Price: {Price:F2}";
        }
    }
}
