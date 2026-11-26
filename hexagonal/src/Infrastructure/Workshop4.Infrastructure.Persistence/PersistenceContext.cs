using Microsoft.Extensions.DependencyInjection;
using Workshop4.Application.Abstractions.Persistence;
using Workshop4.Application.Abstractions.Persistence.Repositories;

namespace Workshop4.Infrastructure.Persistence;

internal sealed class PersistenceContext(
    IServiceProvider serviceProvider)
    : IPersistenceContext
{
    public IItemCategoryRepository ItemCategories
        => field ??= serviceProvider.GetRequiredService<IItemCategoryRepository>();

    public IItemRepository Items
        => field ??= serviceProvider.GetRequiredService<IItemRepository>();

    public IShopRepository Shops
        => field ??= serviceProvider.GetRequiredService<IShopRepository>();

    public IShopItemRepository ShopItems
        => field ??= serviceProvider.GetRequiredService<IShopItemRepository>();

    public IOrderRepository Orders
        => field ??= serviceProvider.GetRequiredService<IOrderRepository>();

    public IOrderItemRepository OrderItems
        => field ??= serviceProvider.GetRequiredService<IOrderItemRepository>();
}
