namespace Workshop4.Application.Abstractions.Persistence.Models;

public sealed record OrderItemCreateModel(long OrderId, long ItemId, int Quantity);
