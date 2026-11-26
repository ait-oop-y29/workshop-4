namespace Workshop4.Infrastructure.Persistence.Models;

public sealed record OrderModel(long Id, long ShopId, OrderStateModel State);
