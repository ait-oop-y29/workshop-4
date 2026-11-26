namespace Workshop4.Application.Abstractions.Persistence.Models;

public sealed record OrderCreateModel(long ShopId, OrderStateModel State);
