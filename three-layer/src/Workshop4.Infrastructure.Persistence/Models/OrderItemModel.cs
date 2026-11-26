namespace Workshop4.Infrastructure.Persistence.Models;

public sealed record OrderItemModel(long Id, long OrderId, long ItemId, int Quantity);
