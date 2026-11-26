using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Abstractions.Persistence.Queries;

namespace Workshop4.Application.Abstractions.Persistence.Repositories;

public interface IItemRepository
{
    ItemModel Add(ItemCreateModel item);

    IEnumerable<ItemModel> Query(ItemQuery query);
}
