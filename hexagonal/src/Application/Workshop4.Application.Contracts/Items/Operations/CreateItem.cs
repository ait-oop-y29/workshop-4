using Workshop4.Application.Contracts.Items.Models;

namespace Workshop4.Application.Contracts.Items.Operations;

public static class CreateItem
{
    public readonly record struct Request(string Name, long CategoryId, decimal Price);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(ItemDto Item) : Response;

        public sealed record Failure(string Message) : Response;
    }
}
