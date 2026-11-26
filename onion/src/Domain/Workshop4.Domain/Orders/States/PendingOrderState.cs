namespace Workshop4.Domain.Orders.States;

public sealed class PendingOrderState : IOrderState
{
    public OrderState State => OrderState.Pending;

    public bool CanAddItem() => true;

    public bool CanStartProcessing() => true;

    public bool CanComplete() => false;

    public bool CanCancel() => true;
}
