using Workshop4.Application.Contracts.Items.Operations;

namespace Workshop4.Application.Contracts.Items;

public interface IItemService
{
    CreateCategory.Response CreateCategory(CreateCategory.Request request);

    CreateItem.Response CreateItem(CreateItem.Request request);
}
