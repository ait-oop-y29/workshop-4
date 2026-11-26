using Workshop4.Application.Contracts.Shops.Operations;

namespace Workshop4.Application.Contracts.Shops;

public interface IShopService
{
    CreateShop.Response Create(CreateShop.Request request);

    AddShopItem.Response AddItem(AddShopItem.Request request);
}
