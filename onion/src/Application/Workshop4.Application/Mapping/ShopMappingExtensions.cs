using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Contracts.Shops.Models;
using Workshop4.Domain.Shops;

namespace Workshop4.Application.Mapping;

public static class ShopMappingExtensions
{
    public static ShopDto MapToDto(this Shop shop)
        => new ShopDto(shop.Id.Value, shop.Name);

    public static Shop MapToDomain(this ShopModel shop)
        => new Shop(new ShopId(shop.Id), shop.Name);

    public static ShopItemModel MapToModel(this ShopItem shopItem)
        => new ShopItemModel(
            shopItem.ShopId.Value,
            shopItem.ItemId.Value,
            shopItem.Quantity.Value);
}
