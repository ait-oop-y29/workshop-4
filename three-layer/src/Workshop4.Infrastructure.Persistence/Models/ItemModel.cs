namespace Workshop4.Infrastructure.Persistence.Models;

public sealed record ItemModel(long Id, string Name, long CategoryId, decimal Price);
