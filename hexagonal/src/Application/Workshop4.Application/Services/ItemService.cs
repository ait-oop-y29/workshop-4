using Workshop4.Application.Abstractions.Persistence;
using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Abstractions.Persistence.Queries;
using Workshop4.Application.Contracts.Items;
using Workshop4.Application.Contracts.Items.Operations;
using Workshop4.Application.Mapping;

namespace Workshop4.Application.Services;

internal sealed class ItemService(
    IPersistenceContext context)
    : IItemService
{
    public CreateCategory.Response CreateCategory(CreateCategory.Request request)
    {
        var createModel = new ItemCategoryCreateModel(request.Name);

        ItemCategoryModel itemCategory = context.ItemCategories.Add(createModel);

        return new CreateCategory.Response(itemCategory.MapToDto());
    }

    public CreateItem.Response CreateItem(CreateItem.Request request)
    {
        ItemCategoryModel? category = context.ItemCategories
            .Query(ItemCategoryQuery.Build(builder => builder.WithId(request.CategoryId)))
            .SingleOrDefault();

        if (category is null)
            return new CreateItem.Response.Failure("Category not found");

        if (request.Price <= 0)
            throw new ArgumentException("Price must be positive");

        var createModel = new ItemCreateModel(
            request.Name,
            category.Id,
            request.Price);

        ItemModel item = context.Items.Add(createModel);

        return new CreateItem.Response.Success(item.MapToDto(category));
    }
}
