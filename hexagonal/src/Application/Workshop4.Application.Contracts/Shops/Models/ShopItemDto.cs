using Workshop4.Application.Contracts.Items.Models;

namespace Workshop4.Application.Contracts.Shops.Models;

public sealed record ShopItemDto(ShopDto Shop, ItemDto Item, int Quantity);
