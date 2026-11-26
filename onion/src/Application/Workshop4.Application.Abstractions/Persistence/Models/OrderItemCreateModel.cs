namespace Workshop4.Application.Abstractions.Persistence.Models;

public readonly record struct OrderItemCreateModel(long OrderId, long ItemId, int Quantity);
