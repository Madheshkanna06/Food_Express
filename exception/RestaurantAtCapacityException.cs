namespace FoodExpress.Exceptions;

public class RestaurantAtCapacityException : Exception
{
   

    public RestaurantAtCapacityException(string message)
        : base(message)
    {
    }

    
}
