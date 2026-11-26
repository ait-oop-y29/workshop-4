namespace Workshop4.Application.Abstractions.Persistence.Models;

public readonly record struct ShopItemModel(long ShopId, long ItemId, int Quantity);
