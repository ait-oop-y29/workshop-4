namespace Workshop4.Application.Abstractions.Persistence.Models;

public readonly record struct OrderItemModel(long Id, long OrderId, long ItemId, int Quantity);
