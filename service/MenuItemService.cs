using FoodExpress.Model;
using FoodExpress.Dao;

internal class MenuItemService : IMenuItemService
{
    private readonly IMenuItemDao dao;

    public MenuItemService()
    {
        dao = new MenuItemDao();
    }

    public MenuItemService(IMenuItemDao menuItemDao)
    {
        dao = menuItemDao ?? throw new ArgumentNullException(nameof(menuItemDao));
    }

    public MenuItem? GetMenuItemById(int menuItemId)
    {
        MenuItem? menuItem = dao.GetMenuItemById(menuItemId);
        if (menuItem is null)
        {
            throw new NullReferenceException("MenuItem is Not Found");
        }
        return menuItem;
    }

    public List<MenuItem> GetAllMenuItems()
    {
        List<MenuItem> menuItems = dao.GetAllMenuItems();
        if (menuItems is null)
        {
            throw new NullReferenceException("No MenuItem in the DB");
        }
        return menuItems;
    }

    public void AddMenuItem(MenuItem menuItemData)
    {
        if (dao.AddMenuItem(menuItemData))
        {
            Console.WriteLine("MenuItem Added Successfully");
        }
        else
        {
            Console.WriteLine("Internal Error");
        }
    }

    public void UpdateMenuItem(MenuItem menuItemData)
    {
        if (dao.UpdateMenuItem(menuItemData))
        {
            Console.WriteLine("MenuItem Updated Successfully");
        }
        else
        {
            Console.WriteLine("Internal Error");
        }
    }

    public void DeleteMenuItem(int menuItemId)
    {
        if (dao.DeleteMenuItem(menuItemId))
        {
            Console.WriteLine("MenuItem Deleted Successfully");
        }
        else
        {
            Console.WriteLine("Internal Error");
        }
    }

    public void UpdatePrice(int menuItemId, decimal newPrice)
    {
        MenuItem menuItem = GetMenuItemById(menuItemId)!;
        UpdatePrice(menuItem, newPrice);
    }

    public void UpdatePrice(MenuItem menuItem, decimal newPrice)
    {
        ArgumentNullException.ThrowIfNull(menuItem);
        menuItem.UpdatePrice(newPrice);
        UpdateMenuItem(menuItem);
    }
}
