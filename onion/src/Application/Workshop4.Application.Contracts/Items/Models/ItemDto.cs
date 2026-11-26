namespace Workshop4.Application.Contracts.Items.Models;

public sealed record ItemDto(long Id, string Name, ItemCategoryDto Category, decimal Price);
