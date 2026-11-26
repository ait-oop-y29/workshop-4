using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Workshop4.Application.Contracts.Items;
using Workshop4.Application.Contracts.Items.Models;
using Workshop4.Application.Contracts.Items.Operations;
using Workshop4.Presentation.Http.Models;

namespace Workshop4.Presentation.Http.Controllers;

[ApiController]
[Route("/api/item")]
public sealed class ItemController : ControllerBase
{
    private readonly IItemService _itemService;

    public ItemController(IItemService itemService)
    {
        _itemService = itemService;
    }

    [HttpPost("category")]
    public ActionResult<ItemCategoryDto> CreateItemCategory(string name)
    {
        var request = new CreateCategory.Request(name);
        CreateCategory.Response response = _itemService.CreateCategory(request);

        return Ok(response.ItemCategory);
    }

    [HttpPost]
    public ActionResult<ItemDto> CreateItem([FromBody] CreateItemRequest httpRequest)
    {
        var request = new CreateItem.Request(
            httpRequest.Name,
            httpRequest.CategoryId,
            httpRequest.Price);

        CreateItem.Response response = _itemService.CreateItem(request);

        return response switch
        {
            CreateItem.Response.Success success => Ok(success.Item),
            CreateItem.Response.Failure failure => BadRequest(failure.Message),
            _ => throw new UnreachableException(),
        };
    }
}
