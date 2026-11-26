using Workshop4.Application.Items.Models;

namespace Workshop4.Application.Items.Operations;

public static class CreateCategory
{
    public readonly record struct Request(string Name);

    public readonly record struct Response(ItemCategoryDto ItemCategory);
}
