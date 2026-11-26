namespace Workshop4.Domain.Orders.Results;

public abstract record CompleteOrderResult
{
    private CompleteOrderResult() { }

    public sealed record Success : CompleteOrderResult;

    public sealed record Failure(string Message) : CompleteOrderResult;
}
