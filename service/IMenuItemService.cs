using FoodExpress.Model;

public interface IMenuItemService
{
    MenuItem? GetMenuItemById(int menuItemId);

    List<MenuItem> GetAllMenuItems();

    void AddMenuItem(MenuItem menuItemData);

    void UpdateMenuItem(MenuItem menuItemData);

    void DeleteMenuItem(int menuItemId);

    void UpdatePrice(int menuItemId, decimal newPrice);

    void UpdatePrice(MenuItem menuItem, decimal newPrice);
}
