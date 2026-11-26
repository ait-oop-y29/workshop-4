using Workshop4.Application.Contracts.Shops.Models;

namespace Workshop4.Application.Contracts.Shops.Operations;

public static class AddShopItem
{
    public readonly record struct Request(long ShopId, long ItemId, int Quantity);

    public abstract record Response
    {
        private Response() { }

        public sealed record Success(ShopItemDto ShopItem) : Response;

        public sealed record Failure(string Message) : Response;
    }
}
