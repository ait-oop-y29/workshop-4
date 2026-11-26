using Workshop4.Application.Abstractions.Persistence.Queries;
using Workshop4.Application.Abstractions.Persistence.Repositories;
using Workshop4.Application.Mapping;
using Workshop4.Domain.Items;

namespace Workshop4.Application.Specifications;

public static class ItemCategorySpecifications
{
    extension(IItemCategoryRepository repository)
    {
        public ItemCategory GetById(long categoryId)
            => repository.FindByIds([categoryId]).Single();

        public ItemCategory? FindById(long categoryId)
            => repository.FindByIds([categoryId]).SingleOrDefault();

        private IEnumerable<ItemCategory> FindByIds(IEnumerable<long> categoryIds)
        {
            return repository
                .Query(ItemCategoryQuery.Build(builder => builder.WithIds(categoryIds)))
                .Select(model => model.MapToDomain());
        }
    }
}
