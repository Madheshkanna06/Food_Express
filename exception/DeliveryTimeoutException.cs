namespace FoodExpress.Exceptions;

public class DeliveryTimeoutException : Exception
{
    
    public DeliveryTimeoutException(string message)
        : base(message)
    {
    }
}
