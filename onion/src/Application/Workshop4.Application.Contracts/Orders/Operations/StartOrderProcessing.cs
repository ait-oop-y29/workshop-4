using Workshop4.Application.Contracts.Orders.Models;

namespace Workshop4.Application.Contracts.Orders.Operations;

public static class StartOrderProcessing
{
    public readonly record struct Request(long OrderId);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(OrderDto Order) : Response;

        public sealed record Failure(string Message) : Response;
    }
}
