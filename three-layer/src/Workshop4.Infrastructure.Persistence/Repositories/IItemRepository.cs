using Workshop4.Infrastructure.Persistence.Models;
using Workshop4.Infrastructure.Persistence.Queries;

namespace Workshop4.Infrastructure.Persistence.Repositories;

public interface IItemRepository
{
    ItemModel Add(ItemCreateModel item);

    IEnumerable<ItemModel> Query(ItemQuery query);
}
