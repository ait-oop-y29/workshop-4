namespace Workshop4.Application.Abstractions.Persistence.Models;

public sealed record OrderItemModel(long Id, long OrderId, long ItemId, int Quantity);
