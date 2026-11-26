using Workshop4.Application.Abstractions.Persistence.Repositories;

namespace Workshop4.Application.Abstractions.Persistence;

public interface IPersistenceContext
{
    IItemCategoryRepository ItemCategories { get; }

    IItemRepository Items { get; }

    IShopRepository Shops { get; }

    IShopItemRepository ShopItems { get; }

    IOrderRepository Orders { get; }

    IOrderItemRepository OrderItems { get; }
}
