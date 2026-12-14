namespace FoodExpress.Exceptions;

public class RiderUnavailableException : Exception
{
    public RiderUnavailableException(string message)
        : base(message)
    {
    }
}
