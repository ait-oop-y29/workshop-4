using Workshop4.Application.Abstractions.Persistence.Models;
using Workshop4.Application.Contracts.Items.Models;

namespace Workshop4.Application.Mapping;

public static class ItemCategoryMappingExtensions
{
    public static ItemCategoryDto MapToDto(this ItemCategoryModel itemCategory)
        => new(itemCategory.Id, itemCategory.Name);
}
