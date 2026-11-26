namespace Workshop4.Application.Abstractions.Persistence.Models;

public sealed record OrderModel(long Id, long ShopId, OrderStateModel State);
