using Workshop4.Infrastructure.Persistence.Models;
using Workshop4.Infrastructure.Persistence.Queries;

namespace Workshop4.Infrastructure.Persistence.Repositories;

public interface IShopRepository
{
    ShopModel Add(ShopCreateModel shop);

    IEnumerable<ShopModel> Query(ShopQuery query);
}
