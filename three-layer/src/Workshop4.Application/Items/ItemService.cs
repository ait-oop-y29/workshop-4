using Workshop4.Application.Items.Operations;
using Workshop4.Application.Mapping;
using Workshop4.Infrastructure.Persistence;
using Workshop4.Infrastructure.Persistence.Models;
using Workshop4.Infrastructure.Persistence.Queries;

namespace Workshop4.Application.Items;

public sealed class ItemService(PersistenceContext context)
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
