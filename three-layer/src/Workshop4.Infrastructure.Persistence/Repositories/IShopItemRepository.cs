using Workshop4.Infrastructure.Persistence.Models;
using Workshop4.Infrastructure.Persistence.Queries;

namespace Workshop4.Infrastructure.Persistence.Repositories;

public interface IShopItemRepository
{
    void Add(ShopItemModel shopItem);

    IEnumerable<ShopItemModel> Query(ShopItemQuery query);
}
