using Workshop4.Application.Items.Models;
using Workshop4.Infrastructure.Persistence.Models;

namespace Workshop4.Application.Mapping;

public static class ItemCategoryMappingExtensions
{
    public static ItemCategoryDto MapToDto(this ItemCategoryModel itemCategory)
        => new(itemCategory.Id, itemCategory.Name);
}
