using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Contracts.Items.Models;
using Workshop4.Domain.Items;

namespace Workshop4.Application.Mapping;

public static class ItemCategoryMappingExtensions
{
    public static ItemCategoryDto MapToDto(this ItemCategory itemCategory)
        => new ItemCategoryDto(itemCategory.Id.Value, itemCategory.Name);

    public static ItemCategory MapToDomain(this ItemCategoryModel itemCategory)
        => new ItemCategory(new ItemCategoryId(itemCategory.Id), itemCategory.Name);
}
