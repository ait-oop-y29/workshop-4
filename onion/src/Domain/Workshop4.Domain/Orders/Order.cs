using Workshop4.Domain.Items;
using Workshop4.Domain.Orders.Results;
using Workshop4.Domain.Orders.States;
using Workshop4.Domain.Shops;
using Workshop4.Domain.ValueObjects;

namespace Workshop4.Domain.Orders;

public sealed class Order
{
    public Order(OrderId id, ShopId shopId, IOrderState state)
    {
        Id = id;
        ShopId = shopId;
        State = state;
    }

    public OrderId Id { get; }

    public ShopId ShopId { get; }

    public IOrderState State { get; private set; }

    public AddOrderItemResult AddItem(ItemId itemId, Quantity quantity)
    {
        if (State.CanAddItem() is false)
            return new AddOrderItemResult.Failure($"Cannot add item in {State.State} state");

        return new AddOrderItemResult.Success(new OrderItem(
            Id,
            itemId,
            quantity));
    }

    public StartOrderProcessingResult StartProcessing()
    {
        if (State.CanStartProcessing() is false)
            return new StartOrderProcessingResult.Failure($"Cannot start processing in {State.State} state");

        State = new ProcessingOrderState();
        return new StartOrderProcessingResult.Success();
    }

    public CompleteOrderResult Complete()
    {
        if (State.CanComplete() is false)
            return new CompleteOrderResult.Failure($"Cannot complete in {State.State} state");

        State = new CompletedOrderState();
        return new CompleteOrderResult.Success();
    }

    public CancelOrderResult Cancel()
    {
        if (State.CanCancel() is false)
            return new CancelOrderResult.Failure($"Cannot cancel in {State.State} state");

        State = new CancelledOrderState();
        return new CancelOrderResult.Success();
    }
}
