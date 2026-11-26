namespace Workshop4.Domain.Orders.Results;

public abstract record CancelOrderResult
{
    private CancelOrderResult() { }

    public sealed record Success : CancelOrderResult;

    public sealed record Failure(string Message) : CancelOrderResult;
}
