using Workshop4.Application.Shops.Models;
using Workshop4.Infrastructure.Persistence.Models;

namespace Workshop4.Application.Mapping;

public static class ShopMappingExtensions
{
    public static ShopDto MapToDto(this ShopModel shop)
        => new(shop.Id, shop.Name);
}
