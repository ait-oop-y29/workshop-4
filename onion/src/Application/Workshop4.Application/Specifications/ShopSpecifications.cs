using Workshop4.Application.Abstractions.Persistence.Queries;
using Workshop4.Application.Abstractions.Persistence.Repositories;
using Workshop4.Application.Mapping;
using Workshop4.Domain.Shops;

namespace Workshop4.Application.Specifications;

public static class ShopSpecifications
{
    extension(IShopRepository repository)
    {
        public Shop? FindById(long shopId)
        {
            return repository
                .Query(ShopQuery.Build(builder => builder.WithId(shopId)))
                .Select(model => model.MapToDomain())
                .SingleOrDefault();
        }
    }
}
