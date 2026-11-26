namespace Workshop4.Domain.Orders.States;

public sealed class CancelledOrderState : IOrderState
{
    public OrderState State => OrderState.Cancelled;

    public bool CanAddItem() => false;

    public bool CanStartProcessing() => false;

    public bool CanComplete() => false;

    public bool CanCancel() => false;
}
