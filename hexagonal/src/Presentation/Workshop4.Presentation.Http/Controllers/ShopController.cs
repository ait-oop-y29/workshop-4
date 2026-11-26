using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Workshop4.Application.Contracts.Shops;
using Workshop4.Application.Contracts.Shops.Models;
using Workshop4.Application.Contracts.Shops.Operations;
using Workshop4.Presentation.Http.Models;

namespace Workshop4.Presentation.Http.Controllers;

[ApiController]
[Route("/api/shop")]
public sealed class ShopController(
    IShopService shopService)
    : ControllerBase
{
    [HttpPost]
    public ActionResult<ShopDto> CreateShop([FromQuery] string name)
    {
        var request = new CreateShop.Request(name);
        CreateShop.Response response = shopService.Create(request);

        return Ok(response.Shop);
    }

    [HttpPost("{shopId:long}/item")]
    public ActionResult<ShopItemDto> AddItem(
        [FromRoute, Range(1, long.MaxValue)] long shopId,
        [FromBody] AddItemRequest httpRequest)
    {
        var request = new AddShopItem.Request(
            shopId,
            httpRequest.ItemId,
            httpRequest.Quantity);

        AddShopItem.Response response = shopService.AddItem(request);

        return response switch
        {
            AddShopItem.Response.Success success => Ok(success.ShopItem),
            AddShopItem.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }
}
