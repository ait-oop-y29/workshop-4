namespace Workshop4.Domain.Items;

public sealed class ItemCategory
{
    public ItemCategory(ItemCategoryId id, string name)
    {
        Id = id;
        Name = name;
    }

    public ItemCategoryId Id { get; }

    public string Name { get; }
}
