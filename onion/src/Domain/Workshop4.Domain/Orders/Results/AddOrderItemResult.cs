namespace Workshop4.Domain.Orders.Results;

public abstract record AddOrderItemResult
{
    private AddOrderItemResult() { }

    public sealed record Success(OrderItem OrderItem) : AddOrderItemResult;

    public sealed record Failure(string Message) : AddOrderItemResult;
}
