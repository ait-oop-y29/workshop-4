namespace Workshop4.Application.Abstractions.Persistence.Models;

public readonly record struct ItemModel(long Id, string Name, long CategoryId, decimal Price);
