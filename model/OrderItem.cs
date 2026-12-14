
namespace FoodExpress.Model
{
    public class OrderItem
    {
        public int OrderItemID { get; set; }
        public int OrderID { get; set; }
        public MenuItem MenuItem { get; private set; }
        public int Quantity { get; private set; }

        public OrderItem(
            int orderItemID,
            MenuItem menuItem,
            int quantity)
            : this(orderItemID, 0, menuItem, quantity)
        {
        }

        public OrderItem(
            int orderItemID,
            int orderID,
            MenuItem menuItem,
            int quantity)
        {
            if (menuItem == null)
                throw new ArgumentNullException(nameof(menuItem));

            if (quantity <= 0)
                throw new ArgumentException(
                    "Quantity must be greater than zero.");

            OrderItemID = orderItemID;
            OrderID = orderID;
            MenuItem = menuItem;
            Quantity = quantity;
        }

        public decimal Subtotal()
        {
            return MenuItem.Price * Quantity;
        }

        public override string ToString()
        {
            return $"OrderItem #{OrderItemID} (Order #{OrderID}): {MenuItem.Name} x{Quantity} = {Subtotal():F2}";
        }
    }
}
