using Workshop4.Application.Contracts.Orders.Models;

namespace Workshop4.Application.Contracts.Orders.Operations;

public static class AddOrderItem
{
    public readonly record struct Request(long OrderId, long ItemId, int Quantity);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(OrderItemDto OrderItem) : Response;

        public sealed record Failure(string Message) : Response;
    }
}
