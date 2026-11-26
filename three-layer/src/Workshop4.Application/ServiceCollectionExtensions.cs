using Microsoft.Extensions.DependencyInjection;
using Workshop4.Application.Items;
using Workshop4.Application.Orders;
using Workshop4.Application.Shops;

namespace Workshop4.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection collection)
    {
        collection.AddScoped<ItemService>();
        collection.AddScoped<OrderService>();
        collection.AddScoped<ShopService>();

        return collection;
    }
}
