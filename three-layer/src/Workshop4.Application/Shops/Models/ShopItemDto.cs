using Workshop4.Application.Items.Models;

namespace Workshop4.Application.Shops.Models;

public sealed record ShopItemDto(ShopDto Shop, ItemDto Item, int Quantity);
