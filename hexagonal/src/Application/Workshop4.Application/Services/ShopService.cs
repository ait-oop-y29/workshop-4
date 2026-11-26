using Workshop4.Application.Abstractions.Persistence;
using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Abstractions.Persistence.Queries;
using Workshop4.Application.Contracts.Items.Models;
using Workshop4.Application.Contracts.Shops;
using Workshop4.Application.Contracts.Shops.Models;
using Workshop4.Application.Contracts.Shops.Operations;
using Workshop4.Application.Mapping;

namespace Workshop4.Application.Services;

internal sealed class ShopService(
    IPersistenceContext context)
    : IShopService
{
    public CreateShop.Response Create(CreateShop.Request request)
    {
        var createModel = new ShopCreateModel(request.Name);

        ShopModel shop = context.Shops.Add(createModel);

        return new CreateShop.Response(shop.MapToDto());
    }

    public AddShopItem.Response AddItem(AddShopItem.Request request)
    {
        ShopModel? shop = context.Shops
            .Query(ShopQuery.Build(builder => builder.WithId(request.ShopId)))
            .SingleOrDefault();

        if (shop is null)
            return new AddShopItem.Response.Failure("Shop not found");

        ItemModel? item = context.Items
            .Query(ItemQuery.Build(builder => builder.WithId(request.ItemId)))
            .SingleOrDefault();

        if (item is null)
            return new AddShopItem.Response.Failure("Item not found");

        ItemCategoryModel itemCategory = context.ItemCategories
            .Query(ItemCategoryQuery.Build(builder => builder.WithId(item.CategoryId)))
            .Single();

        ItemDto itemDto = item.MapToDto(itemCategory);

        if (request.Quantity <= 0)
            throw new ArgumentException("Quantity must be positive");

        var shopItem = new ShopItemModel(
            request.ShopId,
            request.ItemId,
            request.Quantity);

        context.ShopItems.Add(shopItem);

        var dto = new ShopItemDto(
            shop.MapToDto(),
            itemDto,
            shopItem.Quantity);

        return new AddShopItem.Response.Success(dto);
    }
}
