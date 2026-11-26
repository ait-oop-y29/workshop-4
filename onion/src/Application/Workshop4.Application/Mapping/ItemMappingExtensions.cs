using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Contracts.Items.Models;
using Workshop4.Domain.Items;
using Workshop4.Domain.ValueObjects;

namespace Workshop4.Application.Mapping;

public static class ItemMappingExtensions
{
    public static ItemDto MapToDto(this Item item, ItemCategory itemCategory)
        => new ItemDto(
            item.Id.Value,
            item.Name,
            itemCategory.MapToDto(),
            item.Price.Value);

    public static Item MapToDomain(this ItemModel item)
        => new Item(
            new ItemId(item.Id),
            item.Name,
            new ItemCategoryId(item.CategoryId),
            new Price(item.Price));
}
