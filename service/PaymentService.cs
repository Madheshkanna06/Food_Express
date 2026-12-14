using FoodExpress.Exceptions;
using FoodExpress.Model;

public interface IPaymentService
{
    void Charge(Order order, decimal paymentAmount, bool simulateFailure = false);
}

internal class PaymentService : IPaymentService
{
    public void Charge(Order order, decimal paymentAmount, bool simulateFailure = false)
    {
        ArgumentNullException.ThrowIfNull(order);

        if (simulateFailure)
        {
            throw new PaymentDeclinedException("Payment was declined by the payment gateway.");
        }

        decimal total = order.CalculateTotal();
        if (paymentAmount < total)
        {
            throw new PaymentDeclinedException(
                $"Insufficient payment amount ({paymentAmount:F2}) for order total ({total:F2}).");
        }
    }
}
