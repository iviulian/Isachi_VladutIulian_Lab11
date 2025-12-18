using System.Threading.Tasks;
using Isachi_VladutIulian_Lab11.Models;

namespace Isachi_VladutIulian_Lab11.Data
{
    public interface IRestService
    {
        Task<List<ShopList>> RefreshDataAsync();
        Task SaveShopListAsync(ShopList item, bool isNewItem);
        Task DeleteShopListAsync(int id);
    }
}