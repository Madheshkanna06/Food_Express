namespace FoodExpress.Exceptions;

public class InvalidMenuItemException : Exception
{
    

    public InvalidMenuItemException(string message)
        : base(message)
    {
    }

    
}
