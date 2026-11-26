namespace Workshop4.Dto;

public sealed record ItemDto(long Id, string Name, ItemCategoryDto Category, decimal Price);
