namespace Workshop4.Infrastructure.Persistence.Models;

public sealed record OrderCreateModel(long ShopId, OrderStateModel State);
