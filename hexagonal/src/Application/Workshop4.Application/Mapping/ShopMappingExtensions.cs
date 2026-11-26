using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Contracts.Shops.Models;

namespace Workshop4.Application.Mapping;

public static class ShopMappingExtensions
{
    public static ShopDto MapToDto(this ShopModel shop)
        => new(shop.Id, shop.Name);
}
