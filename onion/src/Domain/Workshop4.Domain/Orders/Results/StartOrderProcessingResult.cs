namespace Workshop4.Domain.Orders.Results;

public abstract record StartOrderProcessingResult
{
    private StartOrderProcessingResult() { }

    public sealed record Success : StartOrderProcessingResult;

    public sealed record Failure(string Message) : StartOrderProcessingResult;
}
