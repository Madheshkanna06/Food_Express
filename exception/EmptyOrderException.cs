namespace FoodExpress.Exceptions;

public class EmptyOrderException : Exception
{


    public EmptyOrderException(string message)
        : base(message)
    {
    }

}
