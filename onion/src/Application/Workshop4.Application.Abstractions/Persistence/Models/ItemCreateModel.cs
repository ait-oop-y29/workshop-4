namespace Workshop4.Application.Abstractions.Persistence.Models;

public readonly record struct ItemCreateModel(string Name, long CategoryId, decimal Price);
