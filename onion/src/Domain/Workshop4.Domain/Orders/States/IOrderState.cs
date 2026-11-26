namespace Workshop4.Domain.Orders.States;

public interface IOrderState
{
    OrderState State { get; }

    bool CanAddItem();

    bool CanStartProcessing();

    bool CanComplete();

    bool CanCancel();
}
