namespace Workshop4.Domain.Shops;

public sealed class Shop
{
    public Shop(ShopId id, string name)
    {
        Id = id;
        Name = name;
    }

    public ShopId Id { get; }

    public string Name { get; }
}
