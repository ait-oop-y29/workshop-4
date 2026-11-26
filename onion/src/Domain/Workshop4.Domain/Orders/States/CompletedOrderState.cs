namespace Workshop4.Domain.Orders.States;

public sealed class CompletedOrderState : IOrderState
{
    public OrderState State => OrderState.Completed;

    public bool CanAddItem() => false;

    public bool CanStartProcessing() => false;

    public bool CanComplete() => false;

    public bool CanCancel() => false;
}
