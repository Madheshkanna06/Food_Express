
using FoodExpress.Exceptions;

namespace FoodExpress.Model
{
    public class Rider : Person
    {
        public int RiderID { get; set; }
        public string VehicleType { get; set; }
        public string Status { get; private set; }
        public DateTime StatusUpdatedAt { get; private set; }
        public Order? CurrentOrder { get; private set; }

        public Rider(
            string firstName,
            string lastName,
            string phone,
            int riderID,
            string vehicleType,
            string status,
            Order? currentOrder = null)
            : base(firstName, lastName, phone)
        {
            if (!IsValidStatus(status))
                throw new ArgumentException("Invalid rider status.");

            if (status.Equals("BUSY", StringComparison.OrdinalIgnoreCase) && currentOrder == null)
                throw new ArgumentException(
                    "A busy rider must have a current order.");

            if (status.Equals("AVAILABLE", StringComparison.OrdinalIgnoreCase) && currentOrder != null)
                throw new ArgumentException(
                    "An available rider cannot have a current order.");

            RiderID = riderID;
            VehicleType = vehicleType;
            Status = status;
            StatusUpdatedAt = DateTime.Now;
            CurrentOrder = currentOrder;
        }

        private Rider(
            int riderID,
            string firstName,
            string lastName,
            string vehicleType,
            string status)
            : base(firstName, lastName, "N/A")
        {
            if (!IsValidStatus(status))
                throw new ArgumentException($"Invalid rider status '{status}'.");

            RiderID = riderID;
            VehicleType = vehicleType;
            Status = status;
            StatusUpdatedAt = DateTime.Now;
        }

        internal static Rider FromDatabase(
            int riderID,
            string firstName,
            string lastName,
            string vehicleType,
            string status)
        {
            return new Rider(riderID, firstName, lastName, vehicleType, status);
        }

        private static bool IsValidStatus(string status)
        {
            return status.Equals("AVAILABLE", StringComparison.OrdinalIgnoreCase)
                || status.Equals("BUSY", StringComparison.OrdinalIgnoreCase)
                || status.Equals("Offline", StringComparison.OrdinalIgnoreCase);
        }

        public override string GetRole()
        {
            return "Rider";
        }

        public void AcceptOrder(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            if (Status!="Available" || CurrentOrder != null)
                throw new RiderUnavailableException(
                    $"Rider {GetFullName()} is not available (Status: {Status}).");

            order.AssignRider(this);
        }

       
        internal void SetCurrentOrder(Order order)
        {
            CurrentOrder = order;
            Status = "BUSY";
            StatusUpdatedAt = DateTime.Now;
        }

        public void CompleteDelivery()
        {
            if (CurrentOrder == null || !Status.Equals("BUSY", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException(
                    "Rider has no active delivery.");

            Order completedOrder = CurrentOrder;

            completedOrder.MarkDelivered();

            CurrentOrder = null;
            Status = "AVAILABLE";
            StatusUpdatedAt = DateTime.Now;
        }

        public override string ToString()
        {
            return $"Rider #{RiderID}: {GetFullName()} | Vehicle: {VehicleType} | Status: {Status}";
        }
    }
}
