using Workshop4.Application.Items.Models;
using Workshop4.Infrastructure.Persistence.Models;

namespace Workshop4.Application.Mapping;

public static class ItemMappingExtensions
{
    public static ItemDto MapToDto(this ItemModel item, ItemCategoryModel itemCategory)
        => new ItemDto(
            item.Id,
            item.Name,
            itemCategory.MapToDto(),
            item.Price);
}
