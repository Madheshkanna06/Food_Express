namespace FoodExpress.Dao;
using FoodExpress.Model;

public interface IMenuItemDao
{
    MenuItem? GetMenuItemById(int menuItemId);

    List<MenuItem> GetAllMenuItems();

    bool AddMenuItem(MenuItem menuItemData);

    bool UpdateMenuItem(MenuItem menuItemData);

    bool DeleteMenuItem(int menuItemId);
}
