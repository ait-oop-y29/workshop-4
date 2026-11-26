namespace Workshop4.Domain.Orders.States;

public sealed class ProcessingOrderState : IOrderState
{
    public OrderState State => OrderState.Processing;

    public bool CanAddItem() => false;

    public bool CanStartProcessing() => false;

    public bool CanComplete() => true;

    public bool CanCancel() => true;
}
