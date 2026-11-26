using Workshop4.Domain.ValueObjects;

namespace Workshop4.Domain.Items;

public sealed class Item
{
    public Item(ItemId id, string name, ItemCategoryId categoryId, Price price)
    {
        Id = id;
        Name = name;
        CategoryId = categoryId;
        Price = price;
    }

    public ItemId Id { get; }

    public string Name { get; }

    public ItemCategoryId CategoryId { get; }

    public Price Price { get; }
}
