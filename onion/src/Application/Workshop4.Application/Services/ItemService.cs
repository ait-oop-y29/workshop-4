using Workshop4.Application.Abstractions.Persistence;
using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Contracts.Items;
using Workshop4.Application.Contracts.Items.Operations;
using Workshop4.Application.Mapping;
using Workshop4.Application.Specifications;
using Workshop4.Domain.Items;
using Workshop4.Domain.ValueObjects;

namespace Workshop4.Application.Services;

internal sealed class ItemService(
    IPersistenceContext context)
    : IItemService
{
    public CreateCategory.Response CreateCategory(CreateCategory.Request request)
    {
        var createModel = new ItemCategoryCreateModel(request.Name);

        ItemCategory itemCategory = context.ItemCategories
            .Add(createModel)
            .MapToDomain();

        return new CreateCategory.Response(itemCategory.MapToDto());
    }

    public CreateItem.Response CreateItem(CreateItem.Request request)
    {
        ItemCategory? category = context.ItemCategories.FindById(request.CategoryId);

        if (category is null)
            return new CreateItem.Response.Failure("Category not found");

        var price = new Price(request.Price);

        var createModel = new ItemCreateModel(
            request.Name,
            category.Id.Value,
            price.Value);

        Item item = context.Items
            .Add(createModel)
            .MapToDomain();

        return new CreateItem.Response.Success(item.MapToDto(category));
    }
}
