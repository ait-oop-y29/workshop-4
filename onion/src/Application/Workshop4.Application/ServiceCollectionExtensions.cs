using Microsoft.Extensions.DependencyInjection;
using Workshop4.Application.Contracts.Items;
using Workshop4.Application.Contracts.Orders;
using Workshop4.Application.Contracts.Shops;
using Workshop4.Application.Services;

namespace Workshop4.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection collection)
    {
        collection.AddScoped<IItemService, ItemService>();
        collection.AddScoped<IOrderService, OrderService>();
        collection.AddScoped<IShopService, ShopService>();

        return collection;
    }
}
