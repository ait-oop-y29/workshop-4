using Workshop4.Infrastructure.Persistence.Models;
using Workshop4.Infrastructure.Persistence.Queries;

namespace Workshop4.Infrastructure.Persistence.Repositories;

public interface IItemCategoryRepository
{
    ItemCategoryModel Add(ItemCategoryCreateModel itemCategory);

    IEnumerable<ItemCategoryModel> Query(ItemCategoryQuery query);
}
