namespace Workshop4.Infrastructure.Persistence.Models;

public sealed record OrderItemCreateModel(long OrderId, long ItemId, int Quantity);
