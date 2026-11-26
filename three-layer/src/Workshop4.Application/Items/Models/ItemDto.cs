namespace Workshop4.Application.Items.Models;

public sealed record ItemDto(long Id, string Name, ItemCategoryDto Category, decimal Price);
