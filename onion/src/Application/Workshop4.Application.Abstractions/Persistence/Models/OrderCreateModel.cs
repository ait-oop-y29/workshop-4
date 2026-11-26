namespace Workshop4.Application.Abstractions.Persistence.Models;

public readonly record struct OrderCreateModel(long ShopId, OrderStateModel State);
