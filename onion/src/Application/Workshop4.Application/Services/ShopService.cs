using Workshop4.Application.Abstractions.Persistence;
using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Contracts.Shops;
using Workshop4.Application.Contracts.Shops.Models;
using Workshop4.Application.Contracts.Shops.Operations;
using Workshop4.Application.Mapping;
using Workshop4.Application.Specifications;
using Workshop4.Domain.Items;
using Workshop4.Domain.Shops;
using Workshop4.Domain.ValueObjects;

namespace Workshop4.Application.Services;

internal sealed class ShopService(
    IPersistenceContext context)
    : IShopService
{
    public CreateShop.Response Create(CreateShop.Request request)
    {
        var createModel = new ShopCreateModel(request.Name);

        Shop shop = context.Shops
            .Add(createModel)
            .MapToDomain();

        return new CreateShop.Response(shop.MapToDto());
    }

    public AddShopItem.Response AddItem(AddShopItem.Request request)
    {
        var shopId = new ShopId(request.ShopId);
        var itemId = new ItemId(request.ItemId);

        Shop? shop = context.Shops.FindById(shopId.Value);

        if (shop is null)
            return new AddShopItem.Response.Failure("Shop not found");

        Item? item = context.Items.FindById(itemId.Value);

        if (item is null)
            return new AddShopItem.Response.Failure("Item not found");

        ItemCategory itemCategory = context.ItemCategories.GetById(item.CategoryId.Value);

        var shopItem = new ShopItem(
            shopId,
            itemId,
            new Quantity(request.Quantity));

        context.ShopItems.Add(shopItem.MapToModel());

        var dto = new ShopItemDto(
            shop.MapToDto(),
            item.MapToDto(itemCategory),
            shopItem.Quantity.Value);

        return new AddShopItem.Response.Success(dto);
    }
}
