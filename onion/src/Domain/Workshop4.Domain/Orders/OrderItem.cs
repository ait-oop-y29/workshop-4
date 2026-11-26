using Workshop4.Domain.Items;
using Workshop4.Domain.ValueObjects;

namespace Workshop4.Domain.Orders;

public sealed class OrderItem
{
    public OrderItem(OrderId orderId, ItemId itemId, Quantity quantity)
    {
        OrderId = orderId;
        ItemId = itemId;
        Quantity = quantity;
    }

    public OrderId OrderId { get; }

    public ItemId ItemId { get; }

    public Quantity Quantity { get; }
}
