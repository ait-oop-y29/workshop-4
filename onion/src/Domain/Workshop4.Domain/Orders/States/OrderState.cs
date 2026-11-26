namespace Workshop4.Domain.Orders.States;

public enum OrderState
{
    Pending = 1,
    Processing,
    Completed,
    Cancelled,
}
