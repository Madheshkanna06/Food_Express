

using System.Net;

namespace FoodExpress.Model
{
    public class Customer : Person
    {
        public int CustomerID { get; set; }
        public string Address { get; set; }

        public List<Order> OrderHistory { get;set; }

        
        public Customer(
            string firstName,
            string lastName,
            string phone,
            string address)
            : base(firstName, lastName, phone)
        {
            Address = address;
            OrderHistory = new List<Order>();
        }


        public Customer(
            string firstName,
            string lastName,
            string phone,
            int customerID,
            string address)
            : base(firstName, lastName, phone)
        {
            CustomerID = customerID;
            Address = address;
            OrderHistory = new List<Order>();
        }

        public override string GetRole()
        {
            return "Customer";
        }

        public void PlaceOrder(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            if (order.Customer != this)
                throw new InvalidOperationException(
                    "This order belongs to another customer.");

            if (OrderHistory.Contains(order))
                throw new InvalidOperationException(
                    "Order already exists in history.");

            OrderHistory.Add(order);
        }

        public override string ToString()
        {
            return $"Customer #{CustomerID}: {GetFullName()} | Phone: {Phone} | Address: {Address}";
        }
    }
}
