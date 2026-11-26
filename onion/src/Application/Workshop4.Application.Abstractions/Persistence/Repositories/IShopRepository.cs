using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Abstractions.Persistence.Queries;

namespace Workshop4.Application.Abstractions.Persistence.Repositories;

public interface IShopRepository
{
    ShopModel Add(ShopCreateModel shop);

    IEnumerable<ShopModel> Query(ShopQuery query);
}
