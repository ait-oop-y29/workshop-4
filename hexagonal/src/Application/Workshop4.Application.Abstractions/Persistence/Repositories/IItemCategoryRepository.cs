using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Abstractions.Persistence.Queries;

namespace Workshop4.Application.Abstractions.Persistence.Repositories;

public interface IItemCategoryRepository
{
    ItemCategoryModel Add(ItemCategoryCreateModel itemCategory);

    IEnumerable<ItemCategoryModel> Query(ItemCategoryQuery query);
}
