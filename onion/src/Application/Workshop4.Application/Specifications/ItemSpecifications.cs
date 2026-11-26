using Workshop4.Application.Abstractions.Persistence.Queries;
using Workshop4.Application.Abstractions.Persistence.Repositories;
using Workshop4.Application.Mapping;
using Workshop4.Domain.Items;

namespace Workshop4.Application.Specifications;

public static class ItemSpecifications
{
    extension(IItemRepository repository)
    {
        public Item? FindById(long itemId)
        {
            return repository
                .Query(ItemQuery.Build(builder => builder.WithId(itemId)))
                .Select(model => model.MapToDomain())
                .SingleOrDefault();
        }
    }
}
