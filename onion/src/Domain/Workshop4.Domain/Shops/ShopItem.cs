using Workshop4.Domain.Items;
using Workshop4.Domain.ValueObjects;

namespace Workshop4.Domain.Shops;

public sealed class ShopItem
{
    public ShopItem(ShopId shopId, ItemId itemId, Quantity quantity)
    {
        ShopId = shopId;
        ItemId = itemId;
        Quantity = quantity;
    }

    public ShopId ShopId { get; }

    public ItemId ItemId { get; }

    public Quantity Quantity { get; private set; }

    public void Replenish(Quantity quantity)
    {
        Quantity += quantity;
    }
}
