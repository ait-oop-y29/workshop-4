using Workshop4.Application.Shops.Models;

namespace Workshop4.Application.Shops.Operations;

public static class CreateShop
{
    public readonly record struct Request(string Name);
    
    public readonly record struct Response(ShopDto Shop);
}
