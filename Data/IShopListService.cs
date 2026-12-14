using AndritchiAnaLab7.Models;

namespace AndritchiAnaLab7.Data;

public interface IShopListService
{
    Task<List<ShopList>> GetShopListsAsync();
    Task<List<ShopList>> SearchShopListsAsync(string text);
    Task<bool> SaveShopListAsync(ShopList slist);   // false = 409 duplicate description
    Task DeleteShopListAsync(ShopList slist);
}