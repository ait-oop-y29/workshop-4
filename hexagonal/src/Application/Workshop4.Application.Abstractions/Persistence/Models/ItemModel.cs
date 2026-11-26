namespace Workshop4.Application.Abstractions.Persistence.Models;

public sealed record ItemModel(long Id, string Name, long CategoryId, decimal Price);
