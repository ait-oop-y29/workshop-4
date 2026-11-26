namespace Workshop4.Application.Abstractions.Persistence.Models;

public sealed record ItemCreateModel(string Name, long CategoryId, decimal Price);
