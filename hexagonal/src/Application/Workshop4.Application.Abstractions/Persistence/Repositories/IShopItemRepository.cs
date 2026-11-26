using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Abstractions.Persistence.Queries;

namespace Workshop4.Application.Abstractions.Persistence.Repositories;

public interface IShopItemRepository
{
    void Add(ShopItemModel shopItem);

    IEnumerable<ShopItemModel> Query(ShopItemQuery query);
}
