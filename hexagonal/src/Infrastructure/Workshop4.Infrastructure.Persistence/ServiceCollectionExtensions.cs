using Itmo.Dev.Platform.Persistence.Abstractions.Extensions;
using Itmo.Dev.Platform.Persistence.Postgres.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Workshop4.Application.Abstractions.Persistence;
using Workshop4.Application.Abstractions.Persistence.Repositories;
using Workshop4.Infrastructure.Persistence.Plugins;
using Workshop4.Infrastructure.Persistence.Repositories;

namespace Workshop4.Infrastructure.Persistence;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructurePersistence(this IServiceCollection collection)
    {
        collection.AddPlatformPersistence(persistence => persistence.UsePostgres(postgres => postgres
            .WithConnectionOptions("Infrastructure:Persistence:Postgres")
            .WithMigrationsFrom(typeof(ServiceCollectionExtensions).Assembly)
            .WithDataSourcePlugin<OrderStateDataSourcePlugin>()));

        collection.AddScoped<IItemCategoryRepository, ItemCategoryRepository>();
        collection.AddScoped<IItemRepository, ItemRepository>();
        collection.AddScoped<IShopRepository, ShopRepository>();
        collection.AddScoped<IShopItemRepository, ShopItemRepository>();
        collection.AddScoped<IOrderRepository, OrderRepository>();
        collection.AddScoped<IOrderItemRepository, OrderItemRepository>();
        collection.AddScoped<IPersistenceContext, PersistenceContext>();

        return collection;
    }
}
