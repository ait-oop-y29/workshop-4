namespace Workshop4.Infrastructure.Persistence.Models;

public sealed record ItemCreateModel(string Name, long CategoryId, decimal Price);
